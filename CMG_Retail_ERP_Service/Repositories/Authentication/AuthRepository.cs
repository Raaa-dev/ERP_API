using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Azure;
using CMG_Retail_ERP_Service.Configurations;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Authentication.Dto;
using CMG_Retail_ERP_Service.Repositories.FileLocation.Dto;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Security;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStep.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using StackExchange.Redis;
using UAParser;



namespace CMG_Retail_ERP_Service.Repositories.Authentication
{
    public class AuthRepository : BaseRepository, IAuthRepository
    {
        private readonly RetailErpContext _context;
        private readonly JwtService _jwtService;
        private readonly HttpClient _httpClient;
        private readonly IdentitySettings _identitySettings;
        private readonly string _ErrorLogEndpoint;
        private readonly IRedisCacheService _cacheService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IOptions<ApiSecuritySettings> _securitySettings;


        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public AuthRepository(RetailErpContext context, JwtService jwtService, HttpClient httpClient, IOptions<IdentitySettings> identitySettings, IConfiguration config,
            IRedisCacheService cacheService, IHttpContextAccessor httpContextAccessor,
            IOptions<ApiSecuritySettings> securitySettings)
        {
            _context = context;
            _jwtService = jwtService;
            _httpClient = httpClient;
            _identitySettings = identitySettings.Value;
            _ErrorLogEndpoint = config["Telegram:ErrorLogEndpoint"] ?? throw new Exception("Missing ErrorLogEndpoint");
            _cacheService = cacheService;
            _httpContextAccessor = httpContextAccessor;   // <-- SAVE IT
            _securitySettings = securitySettings;

        }

        public class GeoIpResponse
        {
            public string? City { get; set; }
            public string? Country { get; set; }
        }

        private async Task<GeoIpResponse> GetLocationFromIpAsync(string ip)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ip))
                    return new GeoIpResponse();

                if (ip == "127.0.0.1" || ip == "::1")
                    return new GeoIpResponse();

                string url = $"https://ipapi.co/{ip}/json/";

                using var http = new HttpClient();
                var json = await http.GetStringAsync(url).ConfigureAwait(false);

                dynamic data = Newtonsoft.Json.JsonConvert.DeserializeObject(json)!;

                return new GeoIpResponse
                {
                    City = (string?)data.city ?? "",
                    Country = (string?)data.country_name ?? ""
                };
            }
            catch
            {
                return new GeoIpResponse();
            }
        }


        private string GetClientIp(HttpContext? http)
        {
            if (http == null) return "";

            if (http.Request.Headers.TryGetValue("CF-Connecting-IP", out var cfIp))
                return cfIp!;

            if (http.Request.Headers.TryGetValue("X-Forwarded-For", out var xff))
                return xff.ToString().Split(',')[0].Trim();

            if (http.Request.Headers.TryGetValue("X-Real-IP", out var realIp))
                return realIp!;

            return http.Connection.RemoteIpAddress?.ToString() ?? "";
        }



        private async Task<UserDeviceLog> BuildDeviceLogAsync(int userId, bool isSuccess)
        {
            var http = _httpContextAccessor.HttpContext;

            string userAgent = http?.Request.Headers["User-Agent"].ToString() ?? "";
            string ip = GetClientIp(http);

            var parser = UAParser.Parser.GetDefault();
            UAParser.ClientInfo ua = parser.Parse(userAgent);

            string deviceType = "Desktop";
            string deviceBrand = ua.Device.Brand;
            string deviceModel = ua.Device.Model;

            // Detect device type
            if (!string.IsNullOrEmpty(ua.Device.Family))
            {
                string family = ua.Device.Family.ToLower();

                if (family.Contains("mobile") || family.Contains("phone"))
                    deviceType = "Mobile";
                else if (family.Contains("tablet"))
                    deviceType = "Tablet";
            }

            // Special case Postman
            if (userAgent.Contains("PostmanRuntime"))
            {
                deviceType = "API Client";
                deviceBrand = "Postman";
                deviceModel = "Runtime";
            }

            // Cambodia local time
            var dt = DateTime.UtcNow.AddHours(7);

            // 🔥 Get GeoIP
            var location = await GetLocationFromIpAsync(ip).ConfigureAwait(false);

            var queueDto = new UserDeviceLog
            {
                UserId = userId,
                LoginTime = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified),
                IpAddress = ip,
                DeviceType = deviceType,
                DeviceBrand = deviceBrand,
                DeviceModel = deviceModel,
                OsName = ua.OS.Family,
                OsVersion = $"{ua.OS.Major}.{ua.OS.Minor}",
                BrowserName = ua.UA.Family,
                BrowserVersion = $"{ua.UA.Major}.{ua.UA.Minor}",
                IsSuccess = isSuccess,
                UserAgent = userAgent,
                LocationCity = location.City ?? "",
                LocationCountry = location.Country ?? ""

            };

          
            await _context.UserDeviceLogs.AddAsync(queueDto);
            await _context.SaveChangesAsync();

            return queueDto;
        }


        private async Task SaveDeviceLog(int userId, bool isSuccess)
        {
            var log = await BuildDeviceLogAsync(userId, isSuccess);
            //await _context.UserDeviceLogs.AddAsync(log);
            //await _context.SaveChangesAsync();
        }


        public async Task<AuthResponseDto> LoginIdentity(LoginIdentityDto loginIdentityDto)
        {
            // Key is based on the EmployeeId used for login
            string cacheKey = GetAuthCacheKey(loginIdentityDto.EmployeeId);

            try
            {
                // --- 1. EXTERNAL IDENTITY SERVER AUTHENTICATION (MUST run every time) ---

                bool isEmail = loginIdentityDto.EmployeeId.ToString().Contains("@");

                object requestBody = isEmail
                    ? new
                    {
                        clientId = _identitySettings.ClientId,
                        clientSecret = _identitySettings.ClientSecret,
                        username = loginIdentityDto.EmployeeId,
                        password = loginIdentityDto.Password
                    }
                    : new
                    {
                        clientId = _identitySettings.ClientId,
                        clientSecret = _identitySettings.ClientSecret,
                        userId = loginIdentityDto.EmployeeId,
                        password = loginIdentityDto.Password
                    };

                var jsonContent = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json-patch+json");

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Tenant", _identitySettings.Tenant);

                var apiUrl = isEmail ? _identitySettings.Urls?.EmailLogin : _identitySettings.Urls.UserIdLogin;

                var response = await _httpClient.PostAsync(apiUrl, jsonContent);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    // ⚠️ Identity login failed (Bad credentials, etc.). Return failure early.
                    var errorMessage = $"Identity login failed. Status: {response.StatusCode}, Response: {responseString}";

                    var errorLogDto = new ErrorLogDto
                    {
                        Source = "LoginIdentity",
                        Message = errorMessage,
                        StackTrace = Environment.StackTrace,
                        Method = "POST",
                        CorrelationId = Guid.NewGuid().ToString(),
                        Timestamp = DateTime.UtcNow
                    };

                    if (response.StatusCode != HttpStatusCode.BadRequest &&
                        response.StatusCode != HttpStatusCode.Unauthorized)
                    {
                        try
                        {
                            var errorLogEndpoint = _ErrorLogEndpoint;
                            await _httpClient.PostAsJsonAsync(errorLogEndpoint, errorLogDto);
                        }
                        catch (Exception)
                        {
                            // Swallow logging error
                        }
                    }



                    return new AuthResponseDto
                    {
                        Success = false,
                        Message = "Employee ID does not exist or incorrect password.",
                        StatusCode = HttpStatusCode.BadRequest
                    };
                }

                // IDENTITY LOGIN SUCCESSFUL.

                // --- 2. EXTRACT DATA & GENERATE TOKEN ---
                var responseData = JsonConvert.DeserializeObject<dynamic>(responseString);
                string id = responseData?.id ?? "";
                string userId = responseData?.userId ?? "";
                string email = responseData?.email ?? "";
                string displayName = responseData?.displayName ?? "";
                string phoneNumber = responseData?.phoneNumber ?? "";
                string position = responseData?.position ?? "";

               

                // --- 4. CACHE MISS: Update DB and Perform Expensive Lookups ---

                // Save or update user in DB
                var existingUser = await _context.UserMasters.FirstOrDefaultAsync(u => u.EmployeeId == userId);

                // --- DB Update Logic (Original Code) ---
                if (existingUser == null)
                {


                    return new AuthResponseDto { Success = false, Message = $"Employee ID {loginIdentityDto.EmployeeId} does not exist" };

                    //var newUser = new Models.UserMaster
                    //{
                    //    Username = displayName,
                    //    EmployeeId = userId,
                    //    Email = email?.ToString(),
                    //    PhoneNumber = phoneNumber?.ToString(),
                    //    Position = position,
                    //    UserType = "Identity"
                    //};

                    //await _context.UserMasters.AddAsync(newUser);
                }
                else
                {
                    if (existingUser.IsActive == false)
                    {
                        return new AuthResponseDto { Success = false, Message = "User account is currently inactive." };
                    }

                    existingUser.Username = displayName;
                    existingUser.Email = email?.ToString();
                    existingUser.PhoneNumber = phoneNumber?.ToString();
                    existingUser.Position = position;
                }

                // Save database changes
                await _context.SaveChangesAsync();
                // --- END DB Update Logic ---

               



                // Generate the NEW JWT token (using helper)
                string token = GenerateNewJwtToken(existingUser);

                if (string.IsNullOrEmpty(token))
                {
                    return new AuthResponseDto { Success = false, Message = "Failed to generate token." };
                }

                // --- 3. 🚀 CACHE READ ATTEMPT (Retrieve Permissions/Roles) ---

                var cachedAuthData = await _cacheService.GetObjectAsync<AuthResponseDto>(cacheKey);

                if (cachedAuthData != null)
                {
                    // CACHE HIT: Attach the new token to the stable cached data and return.
                    // THIS SKIPS ALL DB/PERMISSION LOOKUPS BELOW.
                    cachedAuthData.Token = token;
                    cachedAuthData.Success = true;
                    return cachedAuthData;
                }


                // Load user with permissions and roles (Expensive DB call)
                var user = await _context.UserMasters
                    .Include(u => u.Permissions)
                    .Include(u => u.Roles)
                    .FirstOrDefaultAsync(u => u.EmployeeId == userId);

                if (user == null)
                {
                    return new AuthResponseDto { Success = false, Message = "User not found" };
                }

                // --- Collect permissions and role names (Original Code) ---
                var userPermissionList = user.Permissions
                    .Select(p => new PermissionReadDto { Id = p.Id, NameEn = p.NameEn })
                    .ToList();

                var permissionIds = new HashSet<int>(userPermissionList.Select(p => p.Id));
                var userRoleIds = user.Roles.Select(r => r.Id).ToList();

                var rolePermissions = await _context.Roles
                    .Where(r => userRoleIds.Contains(r.Id))
                    .SelectMany(r => r.Permissions)
                    .ToListAsync();

                var permissionGroups = await _context.PermissionGroups.ToListAsync();



                foreach (var permission in rolePermissions)
                {
                    if (!permissionIds.Add(permission.Id))
                        continue;

                    // child group (e.g. Division, Department)
                    var group = permissionGroups
                        .FirstOrDefault(x => x.Id == permission.PermissionGroupId);

                    // parent group (e.g. Item Hierarchy)
                    Models.PermissionGroup parentGroup = null;

                    if (group?.ParentId != null)
                    {
                        parentGroup = permissionGroups
                            .FirstOrDefault(x => x.Id == group.ParentId);
                    }

                    // build code parts
                    var parentCode = parentGroup != null
                        ? parentGroup.NameEn.Replace(" ", "_").ToUpper()
                        : null;

                    var groupCode = group != null
                        ? group.NameEn.Replace(" ", "_").ToUpper()
                        : "UNKNOWN";

                    var actionCode = permission.NameEn.ToUpper(); // READ / CREATE / UPDATE

                    var code = parentCode != null
                        ? $"{parentCode}.{groupCode}.{actionCode}"
                        : $"{groupCode}.{actionCode}";

                    userPermissionList.Add(new PermissionReadDto
                    {
                        Id = permission.Id,
                        NameEn = permission.NameEn,
                        Code = code
                    });
                }

                var userRoleNames = user.Roles.Select(r => r.NameEn).ToList();

                

                // Get workflow steps by user roles
                var workflowStepList = await _context.WorkflowStepRoles
                    .Include(x => x.WorkflowStep)
                    .Where(x => userRoleIds.Contains(x.RoleId))
                    .Select(x => new WorkflowStepReadDto
                    {
                        Id = x.WorkflowStep.Id,
                        ModuleCode = x.WorkflowStep.ModuleCode,
                    })
                    .Distinct()
                    .ToListAsync();

                // --- 5. BUILD RESPONSE & CACHE WRITE ---

                var finalResponse = new AuthResponseDto
                {
                    Success = true,
                    Token = token,
                    UserId = userId,
                    Email = email,
                    DisplayName = displayName,
                    PhoneNumber = phoneNumber,
                    Position = position,
                    IsActive = user.IsActive,
                    UserPermissionList = userPermissionList,
                    UserRoleNames = userRoleNames,
                    Id = user.Id,
                    WorkflowStepList = workflowStepList, 
                };

                // Store the stable data (permissions/roles) for 24 hours. Token is null here.
                var cacheableResponse = new AuthResponseDto
                {
                    Success = finalResponse.Success,
                    UserId = finalResponse.UserId,
                    Email = finalResponse.Email,
                    DisplayName = finalResponse.DisplayName,
                    PhoneNumber = finalResponse.PhoneNumber,
                    Position = finalResponse.Position,
                    IsActive = finalResponse.IsActive,
                    UserPermissionList = finalResponse.UserPermissionList,
                    UserRoleNames = finalResponse.UserRoleNames,
                    Id = finalResponse.Id,
                    WorkflowStepList = workflowStepList,
                };

                await _cacheService.SetObjectAsync(cacheKey, cacheableResponse, TimeSpan.FromMinutes(1));

                return finalResponse;
            }
            catch (Exception ex)
            {
                throw new Exception($"LoginIdentity failed: {ex.Message}");
            }
        }


        // Inside your service/repository class
        private string GetAuthCacheKey(string employeeId)
        {
            // Key will be auth:system:<employeeId>
            return $"auth:system:{employeeId}";
        }

        public async Task<AuthResponseDto> LoginSystem(LoginDto loginDto)
        {
            string cacheKey = GetAuthCacheKey(loginDto.EmployeeId);

            try
            {
                string userId = loginDto?.EmployeeId ?? "";
                string employeePassword = loginDto?.Password ?? ""; // Get the password for validation

                // --- 1. USER & PASSWORD VALIDATION ---
                var existingUser = await _context.UserMasters.FirstOrDefaultAsync(u => u.EmployeeId == userId);
                // 🎯 CORRECTED LINE:
                // 1. Check if user exists (existingUser == null)
                // 2. Check if the password field in the DB is null or empty (string.IsNullOrEmpty(existingUser.Password))
                // 3. Perform BCrypt verification (only runs if the previous two checks pass)
                if (existingUser == null || string.IsNullOrEmpty(existingUser.Password) || !BCrypt.Net.BCrypt.Verify(employeePassword, existingUser.Password))
                {

                    return new AuthResponseDto { Success = false, Message = "Invalid Employee ID or password." };
                }

             

                // --- 2. CACHE READ ATTEMPT ---
                var cachedAuthData = await _cacheService.GetObjectAsync<AuthResponseDto>(cacheKey);

                // Always generate a fresh token, regardless of cache hit/miss
                string token = GenerateNewJwtToken(existingUser); // 🚨 Use a helper method for token generation (see note below)


                if (cachedAuthData != null)
                {
                    // CACHE HIT: Return cached permissions/roles with the fresh token
                    cachedAuthData.Token = token;
                    cachedAuthData.Success = true;
                    return cachedAuthData;
                }

                // --- 3. CACHE MISS: Perform Expensive Database Lookups ---

                if (existingUser.IsActive == false)
                {

                    return new AuthResponseDto { Success = false, Message = "User account is currently inactive." };
                }



                // Get user with direct permissions and roles (Expensive DB call)
                var user = await _context.UserMasters
                     .Include(u => u.Permissions)
                     .Include(u => u.Roles)
                     .FirstOrDefaultAsync(u => u.EmployeeId == userId);

                // ... (Your existing logic to collect all Permissions and Role Names)

                // Initialize permission list from direct user permissions
                var userPermissionList = user.Permissions
                    .Select(p => new PermissionReadDto { Id = p.Id, NameEn = p.NameEn }).ToList();

                var permissionIds = new HashSet<int>(userPermissionList.Select(p => p.Id));
                var userRoleIds = user.Roles.Select(r => r.Id).ToList();

                var rolePermissions = await _context.Roles
                     .Where(r => userRoleIds.Contains(r.Id))
                     .SelectMany(r => r.Permissions)
                     .ToListAsync();

                var permissionGroups = await _context.PermissionGroups.ToListAsync();

                foreach (var permission in rolePermissions)
                {
                    if (!permissionIds.Add(permission.Id))
                        continue;

                    // child group (e.g. Division, Department)
                    var group = permissionGroups
                        .FirstOrDefault(x => x.Id == permission.PermissionGroupId);

                    // parent group (e.g. Item Hierarchy)
                    Models.PermissionGroup parentGroup = null;

                    if (group?.ParentId != null)
                    {
                        parentGroup = permissionGroups
                            .FirstOrDefault(x => x.Id == group.ParentId);
                    }

                    // build code parts
                    var parentCode = parentGroup != null
                        ? parentGroup.NameEn.Replace(" ", "_").ToUpper()
                        : null;

                    var groupCode = group != null
                        ? group.NameEn.Replace(" ", "_").ToUpper()
                        : "UNKNOWN";

                    var actionCode = permission.NameEn.ToUpper(); // READ / CREATE / UPDATE

                    var code = parentCode != null
                        ? $"{parentCode}.{groupCode}.{actionCode}"
                        : $"{groupCode}.{actionCode}";

                    userPermissionList.Add(new PermissionReadDto
                    {
                        Id = permission.Id,
                        NameEn = permission.NameEn,
                        Code = code
                    });
                }

                var userRoleNames = user.Roles.Select(r => r.NameEn).ToList();

                // Get workflow steps by user roles
                var workflowStepList = await _context.WorkflowStepRoles
                    .Include(x => x.WorkflowStep)
                    .Where(x => userRoleIds.Contains(x.RoleId))
                    .Select(x => new WorkflowStepReadDto
                    {
                        Id = x.WorkflowStep.Id,
                        ModuleCode = x.WorkflowStep.ModuleCode,
                    })
                    .Distinct()
                    .ToListAsync();

                // --- 4. BUILD FINAL RESPONSE & CACHE WRITE ---

                var finalResponse = new AuthResponseDto
                {
                    Success = true,
                    Token = token,
                    UserId = userId,
                    Email = user.Email,
                    DisplayName = user.Username,
                    PhoneNumber = user.PhoneNumber,
                    Position = user.Position,
                    IsActive = user.IsActive,
                    UserPermissionList = userPermissionList,
                    UserRoleNames = userRoleNames,
                    Id = user.Id,
                    WorkflowStepList = workflowStepList
                };

                // Clone the response object and REMOVE THE TOKEN before caching
                var cacheableResponse = new AuthResponseDto
                {
                    // Copy all static data fields
                    Success = finalResponse.Success,
                    UserId = finalResponse.UserId,
                    Email = finalResponse.Email,
                    DisplayName = finalResponse.DisplayName,
                    // ... (copy all fields except Token)
                    UserPermissionList = finalResponse.UserPermissionList,
                    UserRoleNames = finalResponse.UserRoleNames,
                    Id = finalResponse.Id,
                    WorkflowStepList = workflowStepList
                };

                // Store the permission/role data for 24 hours
                await _cacheService.SetObjectAsync(cacheKey, cacheableResponse, TimeSpan.FromMinutes(1));

                return finalResponse;
            }
            catch (Exception ex)
            {
                return new AuthResponseDto { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        // 🚨 NOTE: The JWT token generation logic needs to be moved to a separate helper 
        // or method (like 'GenerateNewJwtToken(UserMaster user)') to avoid code duplication.
        private string GenerateNewJwtToken(Models.UserMaster user)
        {
            // ⚠️ Place your full JWT token generation logic here.
            // This is vital to correctly implement the cache hit logic.
            // ...
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("f62f757ba8114bbaa2f3d90c27a7696e"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, user.EmployeeId),
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, "Admin"),
    };

            var tokenJWT = new JwtSecurityToken(
                issuer: "https://uat-truckq.khmerbeverages.com",
                audience: "API",
                claims: claims,
                expires: DateTime.Now.AddHours(168),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(tokenJWT);
        }

        public async Task<BaseResponse<string>> ResetPasswordAsync(ResetPasswordDto dto)
        {
            // 1. User ID Validation
            var user = await _context.UserMasters.FindAsync(dto.UserId);
            if (user == null)
            {
                throw new ValidationException($"Employee ID is invalid or not found!");

            }

            // 2. New Password Length Validation (At least 6 characters)
            if (string.IsNullOrEmpty(dto.NewPassword) || dto.NewPassword.Length < 6)
            {
                throw new ValidationException($"New Password is required and must be at least 6 characters long.");

            }



            // --- Database Operation & Success Return ---

            // **This block replaces the flawed ExecuteInTransactionAsync call.**
            // **It correctly performs the update and returns the result.**

            // 4. Return the result from the transaction execution
            return await ExecuteInTransactionAsync(async () =>
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
                await _context.SaveChangesAsync();

                return BaseResponse<string>.Ok("Password reset successfully.");
            });


        }


        public async Task<AuthResponseDto> Login(LoginDto loginDto)
        {
            string employeeId = loginDto.EmployeeId;
            string cacheKey = GetAuthCacheKey(employeeId);

            string failKey = $"login:fail:{employeeId}";
            string blockKey = $"login:block:{employeeId}";

            // Load security config
            var sec = _securitySettings.Value; // Inject via constructor

            // -------------------------------------------------------------
            // 0. CHECK IF USER IS BLOCKED
            // -------------------------------------------------------------
            var isBlocked = await _cacheService.GetStringAsync(blockKey);
            if (!string.IsNullOrEmpty(isBlocked))
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = $"Too many failed attempts. Try again in {sec.LoginBlockMinutes} minutes."
                };
            }

            // -------------------------------------------------------------
            // 1. ATTEMPT EXTERNAL IDENTITY LOGIN
            // -------------------------------------------------------------
            var identityResponse = await LoginIdentity(new LoginIdentityDto
            {
                EmployeeId = loginDto.EmployeeId,
                Password = loginDto.Password
            });

            if (identityResponse.Success)
            {
                // Reset failures
                await _cacheService.DeleteKeyAsync(failKey);

                // Attach cached roles
                var cachedData = await _cacheService.GetObjectAsync<AuthResponseDto>(cacheKey);
                if (cachedData != null)
                {
                    identityResponse.UserPermissionList = cachedData.UserPermissionList;
                    identityResponse.UserRoleNames = cachedData.UserRoleNames;
                }

                await SaveDeviceLog(identityResponse.Id, true);

                return identityResponse;
            }

            // -------------------------------------------------------------
            // 2. HANDLE EXTERNAL FAILURE → COUNT AS FAILED ATTEMPT
            // -------------------------------------------------------------
            await HandleFailedAttempt(employeeId, sec);

            bool isCredentialFailure =
                identityResponse.StatusCode == HttpStatusCode.BadRequest ||
                identityResponse.StatusCode == HttpStatusCode.Unauthorized ||
                !identityResponse.Success;

            if (!isCredentialFailure)
                return identityResponse;

            // -------------------------------------------------------------
            // 3. FALLBACK TO LOCAL LOGIN
            // -------------------------------------------------------------
            var systemResponse = await LoginSystem(loginDto);

            if (!systemResponse.Success)
            {
                await HandleFailedAttempt(employeeId, sec);
                return systemResponse;
            }

            // -------------------------------------------------------------
            // 4. LOCAL LOGIN SUCCESS → RESET FAILURE COUNTER
            // -------------------------------------------------------------
            await _cacheService.DeleteKeyAsync(failKey);

            var cachedLocalData = await _cacheService.GetObjectAsync<AuthResponseDto>(cacheKey);
            if (cachedLocalData != null)
            {
                systemResponse.UserPermissionList = cachedLocalData.UserPermissionList;
                systemResponse.UserRoleNames = cachedLocalData.UserRoleNames;


                var defaultCompany = await _context.CompanyMasters.Where(x => x.IsDefault == true).FirstOrDefaultAsync();

                if (defaultCompany != null)
                {
                    systemResponse.DefaultCompanyId = defaultCompany.Id;
                }
            }

            await SaveDeviceLog(systemResponse.Id, true);

            return systemResponse;
        }



        private async Task HandleFailedAttempt(string employeeId, ApiSecuritySettings sec)
        {
            string failKey = $"login:fail:{employeeId}";
            string blockKey = $"login:block:{employeeId}";

            // Increment failure count
            long fails = await _cacheService.IncrementAsync(failKey);

            // Expire the failure counter after 15 minutes
            await _cacheService.SetExpireAsync(failKey, TimeSpan.FromMinutes(sec.LoginBlockMinutes));

            if (fails >= sec.LoginMaxAttempts)
            {
                // Block user
                await _cacheService.SetStringAsync(blockKey, "1", TimeSpan.FromMinutes(sec.LoginBlockMinutes));

                throw new ValidationException(
                    $"Too many failed login attempts. Try again in {sec.LoginBlockMinutes} minutes.");
            }
        }



    }
}
