using CMG_Retail_ERP_Service.Services.POS;
using CMG_Retail_ERP_Service.Services.POS.Dto;
using Hangfire;
using Hangfire.Redis.StackExchange;

namespace CMG_Retail_ERP_API.Extensions;

public static class WebApplicationBuilderExtension
{
    public static WebApplicationBuilder AttachPOSSyncService(this WebApplicationBuilder builder)
    {
        GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute
        {
            Attempts = 20,
            DelaysInSeconds = [60 * 30],
            OnAttemptsExceeded = AttemptsExceededAction.Fail,
        });
        builder.Services.AddHttpClient("POS", http => http.Timeout = TimeSpan.FromSeconds(30));
        builder.Services.AddScoped<IPOSService, POSService>();
        builder.Services.AddHangfire(cfg =>
        {
            var redisConnectionString = builder.Configuration.GetSection("RedisCache:ConnectionString").Value;
            cfg.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseRedisStorage(redisConnectionString, new RedisStorageOptions
            {
                Prefix = "pos-sync:",
                Db = 0
            });
        });
        POSApiGroup[] groups = [.. builder.Configuration.GetSection("POS:ApiGroups").GetChildren().Select(c => new
        {
            enabled = c.GetValue<bool>("Enabled"),
            name = c.Key,
            url = c.GetValue<string>("Url") ?? "",
            tenants = c.GetValue<string>("Tenants")?.Split(",").Select(t => t.Trim()).ToArray() ?? [],
        }).Where(c => c.enabled && c.tenants.Length > 0  && !string.IsNullOrEmpty(c.url)).Select(c => new POSApiGroup
        {
            Name = c.name,
            Url = c.url,
            Tenants = c.tenants,
        })];
        builder.Services.AddHangfireServer(o =>
        {
            o.Queues = [.. groups.SelectMany(g => g.Tenants.Select(tn => $"{g.Name}-{tn}".ToLower()))];
            o.ServerName = "ERP-API-POS-SYNC-SERVER";
        });
        return builder;
    }
}
