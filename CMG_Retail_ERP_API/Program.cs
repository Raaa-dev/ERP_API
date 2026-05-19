using System.Text;
using CMG_Retail_ERP_API.Extensions;
using CMG_Retail_ERP_Service.Configurations;
using CMG_Retail_ERP_Service.Exceptions.Telegram;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Hubs;
using CMG_Retail_ERP_Service.Middlewares;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.FileLocation.Dto;
using CMG_Retail_ERP_Service.Repositories.Security;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Email;
using CMG_Retail_ERP_Service.Services.Jobs;
using CMG_Retail_ERP_Service.Services.Redis;
using CMG_Retail_ERP_Service.Services.UserTelegram;
using CMG_Retail_ERP_Service.Services.Workers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        shared: true)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();

builder.Services.AddHttpClient(); // Keep this one

// Increase request size limit
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 200 * 1024 * 1024; // 200 MB
});

// Add controllers
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // 🚨 OVERRIDE THE DEFAULT MODEL VALIDATION RESPONSE 🚨
        options.InvalidModelStateResponseFactory = context =>
        {
            // 1. Get the first validation error message
            // We iterate through all errors and pick the very first one reported.
            var firstError = context.ModelState
                .Values
                .SelectMany(v => v.Errors)
                .FirstOrDefault()?.ErrorMessage;

            // 2. Determine the final message (use a fallback if no specific error is found)
            var message = firstError ?? "One or more validation errors occurred.";

            // 3. Construct your desired custom response object
            var customResponse = new
            {
                message = message,
                errors = (object)null // Force errors to be null or exclude entirely
            };

            // 4. Return a BadRequest (400) result with your custom JSON object
            return new BadRequestObjectResult(customResponse);
        };
    });

// Add your app-specific services (repositories, current user service, etc.)
builder.Services.AddServices(builder.Configuration);

// Register Telegram notifier
builder.Services.AddHttpClient<IErrorNotifier, TelegramErrorNotifier>();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false; // true in production
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "https://uat-truckq.khmerbeverages.com",    // your issuer
            //ValidIssuer = "aosot-erp.retai.com",    // your issuer

            ValidAudience = "API",        // your audience
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("f62f757ba8114bbaa2f3d90c27a7696e"))
        };

        // ⭐️ SignalR JWT Token Handler ⭐️
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];

                // Check if the request is for the SignalR Hub path (e.g., /hubs/notifications)
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                {
                    // Set the token from the query string
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };

    });


builder.Services.AddAuthorization();

// Register IHttpContextAccessor and CurrentUserService to access user info from JWT
builder.Services.AddHttpContextAccessor(); // Keep this one
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// Register your JWT utility service if needed
builder.Services.AddScoped<JwtService>();

// Configure your EF Core DbContext
builder.Services.AddDbContext<CustomRetailErpContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});


builder.Services.AddScoped<RetailErpContext>(provider =>
    provider.GetRequiredService<CustomRetailErpContext>());


// Add HttpClient and AutoMapper
// builder.Services.AddHttpClient(); <-- Duplicate, removed from here
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());


// 🚀 START REDIS INTEGRATION (MOVED TO BE WITH OTHER SERVICES) 🚀
// 1. Retrieve the connection string from configuration (e.g., from appsettings.json)
var redisConnectionString = builder.Configuration
    .GetSection("RedisCache:ConnectionString").Value;

if (string.IsNullOrEmpty(redisConnectionString))
{
    // Important: Handle cases where Redis is optional or throw an error if it's mandatory
    throw new InvalidOperationException("Redis Connection String is not configured in the 'RedisCache:ConnectionString' section.");
}


// 2. Register IConnectionMultiplexer as a Singleton for a thread-safe connection
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(redisConnectionString));



// 3. ⭐️ Register your custom Redis Caching Service ⭐️
builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();

// 🏁 END REDIS INTEGRATION 🏁

////////// Register Redis Worker Start //////////////
builder.Services.Configure<WorkerSettings>(
    builder.Configuration.GetSection("WorkerSettings"));


builder.Services.AddHostedService<CostChangeWorker>();

////////// Register Redis Worker End //////////////


// 🚨 START CACHE WARM-UP / FLUSH LOGIC 🚨
// -----------------------------------------------------------
var clearCacheOnStartup = builder.Configuration.GetValue<bool>("AppSettings:ClearRedisCacheOnStartup");

if (clearCacheOnStartup)
{
    try
    {
        // 1. Establish the connection synchronously and wait for the result
        // This is safe to do in Program.cs before app.Run()
        var connection = ConnectionMultiplexer.Connect(redisConnectionString);
        var db = connection.GetDatabase();

        // 2. Execute FLUSHDB command asynchronously and WAIT for it to complete
        // The .GetAwaiter().GetResult() forces synchronous execution and waits for completion.
        db.ExecuteAsync("FLUSHALL").GetAwaiter().GetResult();

        Console.WriteLine("---------------------------------------------");
        Console.WriteLine("!!! REDIS CACHE CLEARED SUCCESSFULLY (FLUSHDB) !!!");
        Console.WriteLine("---------------------------------------------");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"WARNING: Failed to flush Redis cache on startup. Error: {ex.Message}");
    }
}
// -----------------------------------------------------------
// 🚨 END CACHE WARM-UP / FLUSH LOGIC 🚨


// ⭐ ADD SIGNALR HERE ⭐
builder.Services.AddSignalR().AddStackExchangeRedis(redisConnectionString);


// Configure CORS policy to allow all origins (adjust as needed)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.SetIsOriginAllowed(_ => true)
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
    });
});

// Bind identity settings from configuration
builder.Services.Configure<IdentitySettings>(builder.Configuration.GetSection("IdentitySettings"));


builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

builder.Services.Configure<AppSettingTelegram>(builder.Configuration.GetSection("Telegram"));

// Register TelegramService as a singleton (or scoped if you prefer)
builder.Services.AddHttpClient<ITelegramService, TelegramService>();



/////////Email configuration Start/////////////
var enableEmail = bool.Parse(builder.Configuration["EmailSettings:Enable"]);

if (enableEmail == true)
{
    builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));
    builder.Services.AddScoped<IEmailService, EmailService>();
    builder.Services.AddSingleton<IEmailQueueService, EmailQueueService>();
    builder.Services.AddHostedService<EmailWorker>();
}


/////////Email configuration End/////////////







// Add Swagger with JWT authentication support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "CMG Retail ERP API", Version = "v1" });
    // ... (Swagger Security Definitions)
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});


/////////////////////////FOR PRODUCTION///////////////////////

//var imageFolderPath = "/var/www/CICD/TruckQueSystem/TqsApi/Uploads/Files/Images";
//if (!Directory.Exists(imageFolderPath))
//{
//    Directory.CreateDirectory(imageFolderPath);
//}


// builder.Services.AddHttpClient(); <-- Duplicate, removed
// builder.Services.AddHttpContextAccessor(); <-- Duplicate, removed

/////Register security for protect ddos attach and batch login
builder.Services.Configure<ApiSecuritySettings>(
    builder.Configuration.GetSection("ApiSecurity"));


////Register for User Telegram////
var enableUserTelegram = bool.Parse(builder.Configuration["UserTelegram:Enable"]);
if (enableUserTelegram)
{
    builder.Services.AddSingleton<UserTelegramService>();
    builder.Services.AddHostedService<TelegramHostedService>();

    builder.Services.AddHostedService<TelegramWorker>();

}
// ✅ Register the Telegram queue service
builder.Services.AddSingleton<ITelegramQueueService<RedisTelegramJob>, TelegramQueueService>();

//Add pos sync service
builder.AttachPOSSyncService();

var app = builder.Build(); // Correct position: After all services are added

app.UseMiddleware<ApiSecurityMiddleware>();


//////////Register Telegram Bot
using (var scope = app.Services.CreateScope())
{
    var httpClientFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();
    var httpClient = httpClientFactory.CreateClient();

    var httpContextAccessor = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
    // ❌ CRITICAL FIX: Changed builder.Configuration to app.Configuration
    var errorLogEndpoint = app.Configuration["Telegram:ErrorLogEndpoint"];

    BaseResponseHelper.Configure(httpClient, errorLogEndpoint, httpContextAccessor);
}

////Ask for Login User Telegram////
var userTelegram = bool.Parse(app.Configuration["UserTelegram:Enable"]);
if (userTelegram == true)
{
    using (var scope = app.Services.CreateScope())
    {
        var telegramService = scope.ServiceProvider.GetRequiredService<UserTelegramService>();
        await telegramService.LoginAsync();
    }
}




//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new PhysicalFileProvider(imageFolderPath),
//    RequestPath = "/uploads/images"
//});


/////////////////////////FOR LOCAL///////////////////////

var imageFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "Files", "Images");

// Create the directory if it does not exist
if (!Directory.Exists(imageFolderPath))
{
    Directory.CreateDirectory(imageFolderPath);
}
// ... (The rest of your app.Use* calls and final app.Run())
app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imageFolderPath),
    RequestPath = "/uploads/images"
});


// ✅ Add this for user signatures

var signaturesFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
if (!Directory.Exists(signaturesFolderPath))
    Directory.CreateDirectory(signaturesFolderPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(signaturesFolderPath),
    RequestPath = "/Uploads"
});

// Enable Swagger middleware

// 2️⃣ Exception handling MUST be first in the pipeline
app.UseMiddleware<ExceptionNotificationMiddleware>();

// 3️⃣ WebSockets must be before any endpoint routing
app.UseWebSockets();



app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CMG Retail ERP API v1");
    c.RoutePrefix = "swagger";

    // 👇 ADD THESE LINES 👇
    // 1. Collapse all tag groups on load
    c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);

    // 2. Collapse all data models/schemas on load (0 means completely collapsed)
    c.DefaultModelsExpandDepth(0);

});

// Use HTTPS redirection
app.UseHttpsRedirection();

// Enable CORS
app.UseCors("AllowAll");

// Enable Authentication & Authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Map controller endpoints with conditional auth
var controllers = app.MapControllers();

if (app.Configuration["AppSettings:Environment"] == "DEV")
{
    // Allow all controllers without auth in DEV
    controllers.WithMetadata(new AllowAnonymousAttribute());
}
else
{
    // Require auth for all controllers in other environments
    controllers.RequireAuthorization();
}

// Use POS sync
app.UsePOSSync();

// Map SignalR Hub
app.MapHub<NotificationsServiceHub>("/hubs/notifications");

// For Test
//app.MapHub<NotificationsHub>("/hubs/notifications");


app.Run();