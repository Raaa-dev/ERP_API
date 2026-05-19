
using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using ClosedXML.Excel;
using CMG_Retail_ERP_Service.Exceptions;
// NOTE: Since exceptions are no longer used for flow control, 
// the using for CMG_Retail_ERP_Service.Exceptions could potentially be removed.
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Authentication.Dto;
using CMG_Retail_ERP_Service.Repositories.ImportLog.Dto;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Role;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStep.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using OfficeOpenXml;
using StackExchange.Redis;
using static CMG_Retail_ERP_Service.Helpers.ExcelConversionUtils;

namespace CMG_Retail_ERP_Service.Repositories.User
{
    public class UserRepository : BaseRepository, IUserRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly IConnectionMultiplexer _redis;
        private readonly ISignalRService _signalRService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IImportLogRepository _importLogRepository;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public UserRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
            IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository,
            IRedisCacheService cacheService, IConnectionMultiplexer redis, ISignalRService signalRService
            , IWebHostEnvironment webHostEnvironment, IImportLogRepository importLogRepository)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _redis = redis;
            _signalRService = signalRService;
            _webHostEnvironment = webHostEnvironment;
            _importLogRepository = importLogRepository;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, UserFilterDto filter)
        {
            // 1. Combine all relevant parameters into a single string
            var input = $"users:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // 2. Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "users:list:" + Convert.ToHexString(hashBytes);
            }
        }

        private string CreateCacheKeyUserDeviceLog(string search, PaginationFilter pageFilter, UserDeviceLogFilterDto filter)
        {
            // 1. Combine all relevant parameters into a single string
            var input = $"user_device_logs:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // 2. Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "user_device_logs:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<UserReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            UserFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse =
                    await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<UserReadDto>>>(cacheKey);

                if (cachedResponse != null)
                    return cachedResponse;

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

                var queryable = _context.UserMasters.AsQueryable();

                // 🔎 SEARCH
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x =>
                        x.Username.ToLower().Contains(val) ||
                        x.EmployeeId.ToLower().Contains(val));
                }

                // 🔎 FILTERS
                if (filter.IsActive != null)
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);

                if (filter.RoleId != null)
                    queryable = queryable.Where(u => u.Roles.Any(r => r.Id == filter.RoleId));

                if (filter.UserType != null)
                    queryable = queryable.Where(x => x.UserType == filter.UserType);

                // ✅ COUNT FIRST (no include)
                var totalRecord = await queryable.CountAsync();

                // ✅ PROJECTION (NO INCLUDE NEEDED)
                var result = await queryable
                    .OrderBy(x => x.Id) // IMPORTANT for stable paging
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .ProjectTo<UserReadDto>(_mapper.ConfigurationProvider)
                    .ToListAsync();

                var pagedResponse =
                    PaginationHelper.CreatePagedResponse<UserReadDto>(
                        result,
                        pageFilter,
                        totalRecord,
                        _uriRepository,
                        route ?? "");

                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<PagedResponse<IEnumerable<UserDeviceLogReadDto>>> GetAllUserDeviceLogAsync(string? search, PaginationFilter pageFilter, UserDeviceLogFilterDto filter)
        {
            // The method already returns a PagedResponse, which handles success/failure internally.
            // No changes are required here for BaseResponse<T> validation consistency.
            string cacheKey = CreateCacheKeyUserDeviceLog(search, pageFilter, filter);

            try
            {
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<UserDeviceLogReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    return cachedResponse;
                }

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.UserDeviceLogs.AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.IpAddress).ToLower().Contains(val) ||
                        (x.BrowserName).ToLower().Contains(val)
                    );
                }

               
                if (filter.UserId != null)
                {
                    queryable = queryable.Where(x => x.UserId == filter.UserId);
                }

                //queryable = queryable;

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();

                var result = _mapper.Map<IEnumerable<UserDeviceLogReadDto>>(resultList);


                var pagedResponse = PaginationHelper.CreatePagedResponse<UserDeviceLogReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");
                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                // Note: Throwing a generic Exception here is generally not ideal, but maintained from original code structure.
                throw new Exception(ex.Message);
            }
        }

        public async Task<BaseResponse<UserReadDto>> GetByIdAsync(int id)
        {
            // Load user with direct permissions + roles (and role permissions)
            var user = await _context.UserMasters
                .Include(u => u.DeviceTokens)
                .Include(u => u.Permissions)
                .Include(u => u.Signature)
                .Include(u => u.Roles)
                    .ThenInclude(r => r.Permissions)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return BaseResponse<UserReadDto>.Fail(404, $"User with ID {id} not found.");

            var userDto = _mapper.Map<UserReadDto>(user);

            if (user.Signature != null)
            {
                userDto.SignatureFileId = user.Signature.Id;
                userDto.SignatureUrl = user.Signature.FileLink;
            }
            // Load permission groups once
            var permissionGroups = await _context.PermissionGroups.ToListAsync();

            // Start from direct user permissions (same as your login code)
            var userPermissionList = user.Permissions
                .Select(p => new PermissionReadDto
                {
                    Id = p.Id,
                    NameEn = p.NameEn,
                    Code = BuildPermissionCode(p, permissionGroups),
                })
                .ToList();

            var permissionIds = new HashSet<int>(userPermissionList.Select(x => x.Id));

            // Add role permissions (avoid duplicates)
            foreach (var role in user.Roles)
            {
                foreach (var permission in role.Permissions)
                {
                    if (!permissionIds.Add(permission.Id))
                        continue;

                    userPermissionList.Add(new PermissionReadDto
                    {
                        Id = permission.Id,
                        NameEn = permission.NameEn,
                        Code = BuildPermissionCode(permission, permissionGroups),
                    });
                }
            }

            // Attach to DTO
            userDto.UserPermissionList = userPermissionList;

            // -------------------------
            // 2️⃣ BUILD WORKFLOW STEPS
            // -------------------------

            var roleIds = user.Roles.Select(r => r.Id).ToList();

            var workflowStepList = await _context.WorkflowStepRoles
                .Where(x => roleIds.Contains(x.RoleId))
                .Select(x => x.WorkflowStep)
                .GroupBy(x => x.Id)
                .Select(g => new WorkflowStepReadDto
                {
                    Id = g.First().Id,
                    ModuleCode = g.First().ModuleCode
                })
                .ToListAsync();

            userDto.WorkflowStepList = workflowStepList;

            return BaseResponse<UserReadDto>.Ok(userDto);
        }

        private static string BuildPermissionCode(
            Models.Permission permission,
            List<Models.PermissionGroup> permissionGroups)
        {
            // child group (e.g. Department)
            var group = permissionGroups.FirstOrDefault(x => x.Id == permission.PermissionGroupId);

            // parent group (e.g. Item Hierarchy)
            Models.PermissionGroup parentGroup = null;
            if (group?.ParentId != null)
                parentGroup = permissionGroups.FirstOrDefault(x => x.Id == group.ParentId);

            // format parts
            var parentCode = parentGroup != null
                ? parentGroup.NameEn.Replace(" ", "_").ToUpper()
                : null;

            var groupCode = group != null
                ? group.NameEn.Replace(" ", "_").ToUpper()
                : "UNKNOWN";

            var actionCode = (permission.NameEn ?? "").Replace(" ", "_").ToUpper(); // READ/CREATE/UPDATE

            return parentCode != null
                ? $"{parentCode}.{groupCode}.{actionCode}"
                : $"{groupCode}.{actionCode}";
        }




        ////////////////CREATE USER SYSTEM/////////////////////
        public async Task<BaseResponse<UserReadDto>> CreateAsync(UserWriteDto dto)
        {
            // --- 1. Validation and Pre-Checks (Remain OUTSIDE the transaction) ---

            // Validate required fields
            if (string.IsNullOrEmpty(dto.EmployeeId))
            {
                throw new ValidationException($"{nameof(dto.EmployeeId)} is required!");

            }

            // Validate required fields
            if (string.IsNullOrEmpty(dto.Username))
            {
                throw new ValidationException($"{nameof(dto.Username)} is required!");


            }

            // Check for Minimum Length (>= 4 characters)
            if (dto.EmployeeId.Length < 4)
            {
                throw new ValidationException($"{nameof(dto.EmployeeId)} must be at least 4 characters long.");


            }

            // Check for Only Digits
            if (!dto.EmployeeId.All(char.IsDigit))
            {
                throw new ValidationException($"{nameof(dto.EmployeeId)} must contain only numbers.");

            }

            if (string.IsNullOrEmpty(dto.Password))
            {
                throw new ValidationException($"{nameof(dto.Password)} is required for System user type!");

             

            }

            // Check for existing user
            if (await _context.UserMasters.AnyAsync(x => x.EmployeeId == dto.EmployeeId))
            {
                throw new ValidationException($"User employee id {dto.EmployeeId} already exists!");

            }

            // Declare the user variable outside the try/catch block
            Models.UserMaster user = null;

            try
            {
                // 2. Execute Database Operations within the Generic Transaction Wrapper
                await ExecuteInTransactionAsync(async () =>
                {
                    // Map DTO to entity
                    user = _mapper.Map<Models.UserMaster>(dto);
                    user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
                    user.UserType = "System";
                    user.IsActive = true;

                    // Add and save the new user
                    await _context.UserMasters.AddAsync(user);
                    await _context.SaveChangesAsync();


                    if(dto.RoleId != null)
                    {
                        var userWithRole = _context.UserMasters.Include(r => r.Roles).FirstOrDefault(u => u.Id == user.Id);
                        if (userWithRole == null)
                            throw new NotFoundException($"User with ID {user.Id} not found.");

                        userWithRole.Roles.Clear();


                        var roles = await _context.Roles.Where(r => r.Id == dto.RoleId).ToListAsync();


                        foreach (var role in roles)
                        {
                            if (!userWithRole.Roles.Contains(role))
                            {
                                userWithRole.Roles.Add(role);
                            }
                        }
                        await _context.SaveChangesAsync();

                    }
                   


                    const string UserListCachePrefix = "users:list:*";

                    // Call the new method
                    await _cacheService.DeleteByPrefixAsync(UserListCachePrefix);

                    const string RoleListCachePrefix = "roles:list:*";

                    // Call the new method
                    await _cacheService.DeleteByPrefixAsync(RoleListCachePrefix);
                });
            }
            catch (Exception)
            {
                // 3. Handle Error Response
                // Catch the re-thrown exception from BaseRepository (after Rollback)
                throw new InternalServerException("An unexpected database error occurred during creation, and the transaction was rolled back.");

            }

            // 4. Return the created user
            if (user == null)
            {
                throw new InternalServerException("Internal error: User object was not created after commit.");

            }

            return await GetByIdAsync(user.Id);
        }

        ////////////////CREATE USER IDENTITY/////////////////////
        public async Task<BaseResponse<UserReadDto>> CreateIdentityAsync(UserIdentityWriteDto dto)
        {
            // --- 1. Validation and Pre-Checks (Remain OUTSIDE the transaction) ---

            // Validate required fields
            if (string.IsNullOrEmpty(dto.EmployeeId))
            {
                throw new ValidationException($"{nameof(dto.EmployeeId)} is required!");


            }

            // Check for Minimum Length (>= 4 characters)
            if (dto.EmployeeId.Length < 4)
            {
                throw new ValidationException($"{nameof(dto.EmployeeId)} must be at least 4 characters long.");

            }

            // Check for Only Digits
            if (!dto.EmployeeId.All(char.IsDigit))
            {
                throw new ValidationException($"{nameof(dto.EmployeeId)} must contain only numbers.");

            }

            // Check for existing user
            // Note: This check uses the regular context without a transaction, which is fine for reads.
            if (await _context.UserMasters.AnyAsync(x => x.EmployeeId == dto.EmployeeId))
            {
                throw new ValidationException($"User employee id {dto.EmployeeId} already exists!");

            }

            // Declare the user variable outside the try/catch/transaction block 
            // so it's accessible for GetByIdAsync after a successful commit.
            Models.UserMaster user = null;

            try
            {
                // 2. Execute Database Operations within the Generic Transaction Wrapper
                // The ExecuteInTransactionAsync method (inherited from BaseRepository) handles:
                // - BeginTransactionAsync()
                // - CommitAsync() if successful
                // - RollbackAsync() if an exception occurs, and then re-throws the exception.
                await ExecuteInTransactionAsync(async () =>
                {
                    // Core database logic goes here.

                    // Map DTO to entity
                    user = _mapper.Map<Models.UserMaster>(dto);
                    user.UserType = "Identity";
                    user.Username = user.EmployeeId;
                    user.IsActive = true;

                    // Add and save the new user (This is tracked by the active transaction)
                    await _context.UserMasters.AddAsync(user);
                    await _context.SaveChangesAsync();

                    if (dto.RoleId != null)
                    {
                        var userWithRole = _context.UserMasters.Include(r => r.Roles).FirstOrDefault(u => u.Id == user.Id);
                        if (userWithRole == null)
                            throw new NotFoundException($"User with ID {user.Id} not found.");

                        userWithRole.Roles.Clear();


                        var roles = await _context.Roles.Where(r => r.Id == dto.RoleId).ToListAsync();


                        foreach (var role in roles)
                        {
                            if (!userWithRole.Roles.Contains(role))
                            {
                                userWithRole.Roles.Add(role);
                            }
                        }
                        await _context.SaveChangesAsync();

                    }


                    const string UserListCachePrefix = "users:list:*";

                    // Call the new method
                    await _cacheService.DeleteByPrefixAsync(UserListCachePrefix);


                    // If there were other related repository/context calls that needed 
                    // to be part of the same transaction, they would go here.
                });
            }
            catch (Exception)
            {
                // 3. Handle Error Response
                // Catch the exception that was re-thrown by ExecuteInTransactionAsync 
                // after the rollback and return the generic server error response.
                throw new InternalServerException("An unexpected database error occurred, and the transaction was rolled back.");

            }

            // 4. Return the created user
            if (user == null)
            {
                throw new InternalServerException("Internal error: User object was not created after commit.");

            }

            // This runs only after a successful transaction commit.
            return await GetByIdAsync(user.Id);
        }

        // 🚨 IMPORTANT CHANGE: The return type must be changed from Task<UserReadDto> 
        // to Task<BaseResponse<UserReadDto>> to fully use BaseResponse for error handling.
        public async Task<BaseResponse<UserReadDto>> UpdateAsync(int id, UserUpdateDto dto)
        {
            // NO LONGER NEEDED: var user = await _context.UserMasters.Include(u => u.Roles).FirstOrDefaultAsync(x => x.Id == id);
            // The fetching will now happen inside the transaction with a lock.

            UserReadDto? updatedDto = null;


            try
            {
                // Change 1: Call ExecuteInTransactionAsync with the Pessimistic Lock logic inside.
                // We do NOT need to set the IsolationLevel here, as ForUpdate() handles the locking.
                await ExecuteInTransactionAsync(async () =>
                {


                    // --- LOCK TRANSACTION ---
                    // 🎯 Move the fetch and INCLUDE inside the transaction.
                    //var user = await _context.UserMasters.Include(u => u.Roles).Where(x => x.Id == id).FirstOrDefaultAsync();
                    await _context.Database.ExecuteSqlInterpolatedAsync($@"
                        SELECT 1 FROM user_roles WHERE user_id = {id} FOR UPDATE NOWAIT");

                    var user = await _context.UserMasters
                          .FromSqlInterpolated($@"SELECT * FROM user_master WHERE id = {id} FOR UPDATE NOWAIT")
                          .Include(u => u.Roles)
                          .FirstOrDefaultAsync();

                    // --- LOCK TRANSACTION ---



                    if (user == null)
                    {
                        // Throw an exception that will be caught by the outer try/catch
                        // and result in a rollback and re-throw by ExecuteInTransactionAsync.
                        throw new NotFoundException($"Cannot find User with Id {id}!");
                    }



                    // --- END CRITICAL CHANGE ---

                    // Apply changes from DTO to entity (User details)
                    _mapper.Map(dto, user);

                    await Task.Delay(1000);
                    // Save the user details changes.
                    // The lock is held until the transaction commits.
                    await _context.SaveChangesAsync();


                    // --- ROLE UPDATE LOGIC (No Change Needed Here) ---
                    if (dto.RoleId != null)
                    {

                        user.Roles.Clear();

                        if (dto.RoleId > 0)
                        {
                            var roleEntity = await _context.Roles.FirstOrDefaultAsync(r => r.Id == dto.RoleId);

                            if (roleEntity != null)
                            {
                                user.Roles.Add(roleEntity);
                            }
                        }

                        await _context.SaveChangesAsync();
                    }
                    // --- END ROLE UPDATE LOGIC ---

                    // Map the fresh entity inside the transaction
                    updatedDto = _mapper.Map<UserReadDto>(user);

                    // --- CACHE INVALIDATION ---
                    const string UserListCachePrefix = "users:list:*";

                    await _cacheService.DeleteByPrefixAsync(UserListCachePrefix);

                    const string RoleListCachePrefix = "roles:list:*";

                    // Call the new method
                    await _cacheService.DeleteByPrefixAsync(RoleListCachePrefix);

                    // Clear user auth cache (important)
                    if (!string.IsNullOrWhiteSpace(user.EmployeeId))
                    {
                        string authCacheKey = $"auth:system:{user.EmployeeId}";

                        await _cacheService.RemoveKeyAsync(authCacheKey);
                    }


                });


                // ⭐️START REAL TIME NOTIFICATION TO FRONTEND ⭐️
                // This executes ONLY if ExecuteInTransactionAsync completed without throwing an exception
                if (updatedDto != null)
                {
                    string updateMessage = $"User '{updatedDto.Username}' (ID: {updatedDto.Id}) has been updated.";
                    //await _signalRService.BroadcastUpdateAsync("User Update", updateMessage);
                }
                // ⭐️END REAL TIME NOTIFICATION TO FRONTEND ⭐️


                return BaseResponse<UserReadDto>.Ok(updatedDto);

            }
            catch (Npgsql.PostgresException ex) when (ex.SqlState == "55P03")
            {
                // PostgreSQL NOWAIT lock error
                throw new InvalidOperationException(
                    "This record is currently being updated by another user. Please try again later.",
                    ex
                );
            }
            catch (NotFoundException) // Catch the specific exception thrown inside the transaction
            {
                throw; // Re-throw the NotFoundException
            }
            catch (Exception ex)
            {
                // Look for PostgresException somewhere in the chain
                var pgEx = FindPostgresException(ex);
                if (pgEx != null && pgEx.SqlState == "55P03")
                {
                    // Lock not available (NOWAIT). Throw your friendly error and include original PG exception.
                    throw new ValidationException("This record is currently being updated by another user. Please try again later.");
                }

                // Otherwise preserve the original exception as inner exception for diagnostics
                throw new InternalServerException("An unexpected database error occurred during update, and the transaction was rolled back.", ex);
            }

            if (updatedDto == null)
            {
                return BaseResponse<UserReadDto>.Fail(500, "Update succeeded but final DTO creation failed.");
            }

        

            return BaseResponse<UserReadDto>.Ok(updatedDto);
        }



        public async Task<Stream> DownloadUserSystemSampleTemplate(DateOnly dateFrom, DateOnly dateTo)
        {
            // Ensure the template file exists and has the necessary header row
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Files", "Template", "UserSystemTemplate.xlsx");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(new FileInfo(filePath));

            // Access the first worksheet (index 1 is correct for EPPlus)
            var worksheet = package.Workbook.Worksheets[0];

            if (worksheet == null)
            {
                // This check helps catch issues if the sheet is missing or named differently
                throw new InvalidOperationException("The required worksheet was not found at index 1 in the template.");
            }

            // ===========================
            // 1️⃣ Fetch Data for Template
            // ===========================

            // Fetch active roles for the dropdown lookup
            var roles = await _context.Roles
                .Where(x => x.IsActive == true)
                .Select(d => new { d.Id, d.NameEn })
                .Distinct()
                .ToListAsync();

            // Set the full date range for comparison with database's DateTime?
            var dateFromDateTime = dateFrom.ToDateTime(TimeOnly.MinValue);
            var dateToDateTime = dateTo.ToDateTime(TimeOnly.MaxValue);

            var users = await _context.UserMasters
                .Include(x => x.Roles)
                .Where(x => x.CreatedAt.HasValue
                          && x.CreatedAt.Value >= dateFromDateTime
                          && x.CreatedAt.Value <= dateToDateTime
                          && x.IsActive == true)
                .ToListAsync();

            // ===========================
            // 2️⃣ Prepare hidden lookup sheet (Roles)
            // ===========================
            var hiddenSheet = package.Workbook.Worksheets.Add("Lookups");
            hiddenSheet.Hidden = eWorkSheetHidden.VeryHidden;

            int rowIndex = 1;
            foreach (var role in roles)
            {
                hiddenSheet.Cells[rowIndex, 1].Value = role.Id;
                hiddenSheet.Cells[rowIndex, 2].Value = role.NameEn; // Column B: Role Name
                rowIndex++;
            }

            // ===========================
            // 3️⃣ Define named range for Role Names (using Column B)
            // ===========================
            string roleNameRange = $"Lookups!$B$1:$B${roles.Count}";

            // RoleName is in Column A based on the template image.
            const string RoleNameExcelCol = "A";

            // ===========================
            // 4️⃣ Fill existing user data
            // ===========================
            int row = 2; // Start after header row (Row 1)

            // Define the column indices based on the template image (1-based)
            const int RoleNameCol = 1;      // Column A
            const int EmployeeIdCol = 2;    // Column B
            const int UsernameCol = 3;      // Column C
            const int PasswordCol = 4;      // Column D
            const int PhoneNumberCol = 5;   // Column E
            const int EmailCol = 6;         // Column F
            const int PositionCol = 7;      // Column G

            foreach (var user in users)
            {
                // Fill user details
                worksheet.Cells[row, EmployeeIdCol].Value = user.EmployeeId;
                worksheet.Cells[row, UsernameCol].Value = user.Username;
                // Password is left blank in template download for existing users
                worksheet.Cells[row, PhoneNumberCol].Value = user.PhoneNumber;
                worksheet.Cells[row, EmailCol].Value = user.Email;
                worksheet.Cells[row, PositionCol].Value = user.Position;

                // Display the existing Role Name (safely access first role in collection)
                var primaryRoleName = user.Roles?.FirstOrDefault()?.NameEn;
                worksheet.Cells[row, RoleNameCol].Value = primaryRoleName;

                // Add the Role Name dropdown validation to Column A
                worksheet.DataValidations.AddListValidation($"{RoleNameExcelCol}{row}").Formula.ExcelFormula = roleNameRange;

                row++;
            }

            // ===========================
            // 5️⃣ Add 20 blank rows with validations
            // ===========================
            for (int i = row; i < row + 20; i++)
            {
                // Apply validation to the empty rows in the Role Name column (A)
                worksheet.DataValidations.AddListValidation($"{RoleNameExcelCol}{i}").Formula.ExcelFormula = roleNameRange;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns(0, 50);

            // ===========================
            // 6️⃣ Return Excel file as stream
            // ===========================
            var stream = new MemoryStream();
            await package.SaveAsAsync(stream);
            stream.Position = 0;
            return stream;
        }


        public async Task<Stream> DownloadUserIdentitySampleTemplate(DateOnly dateFrom, DateOnly dateTo)
        {
            // Ensure the template file exists and has the necessary header row
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Files", "Template", "UserIdentityTemplate.xlsx");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(new FileInfo(filePath));

            // Access the first worksheet (index 1 is correct for EPPlus)
            var worksheet = package.Workbook.Worksheets[0];

            if (worksheet == null)
            {
                // This check helps catch issues if the sheet is missing or named differently
                throw new InvalidOperationException("The required worksheet was not found at index 1 in the template.");
            }

            // ===========================
            // 1️⃣ Fetch Data for Template
            // ===========================

            // Fetch active roles for the dropdown lookup
            var roles = await _context.Roles
                .Where(x => x.IsActive == true)
                .Select(d => new { d.Id, d.NameEn })
                .Distinct()
                .ToListAsync();

            // Set the full date range for comparison with database's DateTime?
            var dateFromDateTime = dateFrom.ToDateTime(TimeOnly.MinValue);
            var dateToDateTime = dateTo.ToDateTime(TimeOnly.MaxValue);

            var users = await _context.UserMasters
                .Include(x => x.Roles)
                .Where(x => x.CreatedAt.HasValue
                          && x.CreatedAt.Value >= dateFromDateTime
                          && x.CreatedAt.Value <= dateToDateTime
                          && x.IsActive == true)
                .ToListAsync();

            // ===========================
            // 2️⃣ Prepare hidden lookup sheet (Roles)
            // ===========================
            var hiddenSheet = package.Workbook.Worksheets.Add("Lookups");
            hiddenSheet.Hidden = eWorkSheetHidden.VeryHidden;

            int rowIndex = 1;
            foreach (var role in roles)
            {
                hiddenSheet.Cells[rowIndex, 1].Value = role.Id;
                hiddenSheet.Cells[rowIndex, 2].Value = role.NameEn; // Column B: Role Name
                rowIndex++;
            }

            // ===========================
            // 3️⃣ Define named range for Role Names (using Column B)
            // ===========================
            string roleNameRange = $"Lookups!$B$1:$B${roles.Count}";

            // RoleName is in Column A based on the template image.
            const string RoleNameExcelCol = "A";

            // ===========================
            // 4️⃣ Fill existing user data
            // ===========================
            int row = 2; // Start after header row (Row 1)

            // Define the column indices based on the template image (1-based)
            const int RoleNameCol = 1;      // Column A
            const int EmployeeIdCol = 2;    // Column B


            foreach (var user in users)
            {
                // Fill user details
                worksheet.Cells[row, EmployeeIdCol].Value = user.EmployeeId;


                // Display the existing Role Name (safely access first role in collection)
                var primaryRoleName = user.Roles?.FirstOrDefault()?.NameEn;
                worksheet.Cells[row, RoleNameCol].Value = primaryRoleName;

                // Add the Role Name dropdown validation to Column A
                worksheet.DataValidations.AddListValidation($"{RoleNameExcelCol}{row}").Formula.ExcelFormula = roleNameRange;

                row++;
            }

            // ===========================
            // 5️⃣ Add 20 blank rows with validations
            // ===========================
            for (int i = row; i < row + 20; i++)
            {
                // Apply validation to the empty rows in the Role Name column (A)
                worksheet.DataValidations.AddListValidation($"{RoleNameExcelCol}{i}").Formula.ExcelFormula = roleNameRange;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns(0, 50);

            // ===========================
            // 6️⃣ Return Excel file as stream
            // ===========================
            var stream = new MemoryStream();
            await package.SaveAsAsync(stream);
            stream.Position = 0;
            return stream;
        }


        public async Task<BaseResponse<string>> UploadBulkUserSystemDataAsExcel(IFormFile file)
        {
            var importUserLog = new Models.ImportLog
            {
                FileName = file.FileName,
                ImportType = "User-System",
            };

            _context.ImportLogs.Add(importUserLog);
            await _context.SaveChangesAsync();
            var importLog = _mapper.Map<ImportLogWriteDto>(importUserLog);

            var data = new List<UploadUserSystemDto>();
            var validationErrors = new List<string>(); // Use this list for all validation errors

            // ***********************************************************************
            // Section 1: Parse the Excel File into a List of UploadUserSystemDto objects
            // ***********************************************************************
            try
            {
                using var stream = file.OpenReadStream();
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().ToList();

                if (rows.Count <= 1)
                {
                    // Throw a ValidationException here to unify error handling flow
                    throw new ValidationException("Excel file is empty or contains only a header row.");
                }

                var headerRow = rows.First();
                var headers = headerRow.Cells()
                    .ToDictionary(cell => cell.GetString().Trim(), cell => cell.Address.ColumnNumber, StringComparer.OrdinalIgnoreCase);

                var properties = typeof(UploadUserSystemDto).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanWrite)
                    .ToList();

                for (int i = 1; i < rows.Count; i++) // Start from the second row
                {
                    var row = rows[i];

                    // Check if row is effectively empty 
                    if (row.IsEmpty() || string.IsNullOrWhiteSpace(row.CellsUsed().Select(c => c.GetString()).FirstOrDefault()))
                    {
                        continue;
                    }

                    var item = new UploadUserSystemDto();
                    int rowNumber = i + 1; // Actual Excel row number

                    foreach (var prop in properties)
                    {
                        if (headers.TryGetValue(prop.Name, out int colIndex))
                        {
                            try
                            {
                                var cell = row.Cell(colIndex);
                                var value = GetCellValue(cell, prop.PropertyType); // Use the global helper

                                // Trim all string properties
                                if (value is string strValue)
                                {
                                    prop.SetValue(item, strValue.Trim());
                                }
                                else
                                {
                                    prop.SetValue(item, value);
                                }
                            }
                            catch (Exception ex)
                            {
                                // Add parsing errors to validation list instead of throwing and catching immediately
                                validationErrors.Add($"Row {rowNumber}, Column '{prop.Name}': Data format error: {ex.Message}");
                                goto NextRow; // Jump to the end of the current row's loop
                            }
                        }
                    }
                    data.Add(item);

                NextRow:; // Label for the goto statement
                }
            }
            catch (ValidationException vex)
            {
                // Catch validation exceptions thrown from the parsing section
                validationErrors.Add(vex.Message);
            }
            catch (Exception ex)
            {
                // Catch critical file access/library exceptions
                importLog.ImportStatus = false;
                importLog.ErrorLogs = "500 Critical Error reading Excel file: " + ex.Message;
                await _context.SaveChangesAsync();
                return BaseResponse<string>.Fail(500, "Critical Error reading Excel file: " + ex.Message);
            }

            if (!data.Any() || validationErrors.Any())
            {
                // If parsing failed or initial errors were found, stop here.
                importLog.ErrorLogs = string.Join("\n", validationErrors);
                importLog.ImportStatus = false;
                await _context.SaveChangesAsync();
                return BaseResponse<string>.Fail(400, "Validation Failed:\n" + string.Join("\n", validationErrors));
            }


            // *********************************************************************************
            // Section 2: Fetch existing reference data (Users and Roles)
            // *********************************************************************************

            var existingRoles = await _context.Roles
                .Where(r => r.IsActive == true)
                .ToDictionaryAsync(r => r.NameEn, r => r.Id, StringComparer.OrdinalIgnoreCase);

            // FIX: Include Roles collection when fetching users for many-to-many updates
            var existingUsers = await _context.UserMasters
                .Include(u => u.Roles)
                .ToDictionaryAsync(u => u.EmployeeId, u => u, StringComparer.OrdinalIgnoreCase);

            var allRoles = await _context.Roles.ToListAsync();
            var newUsers = new List<Models.UserMaster>();


            // *********************************************************************************
            // Section 3: Validation, Role Lookup, and User Creation/Update
            // *********************************************************************************

            foreach (var item in data)
            {
                int rowNumber = data.IndexOf(item) + 2;

                // --- 1. REQUIRED FIELD CHECKS (System User) ---
                if (string.IsNullOrWhiteSpace(item.EmployeeId)) { validationErrors.Add($"Row {rowNumber}: Employee ID is required."); continue; }
                if (string.IsNullOrWhiteSpace(item.Username)) { validationErrors.Add($"Row {rowNumber}: Username is required."); continue; }
                if (string.IsNullOrWhiteSpace(item.Password)) { validationErrors.Add($"Row {rowNumber}: Password is required."); continue; }
                if (string.IsNullOrWhiteSpace(item.RoleName)) { validationErrors.Add($"Row {rowNumber}: Role Name is required."); continue; }

                // --- 2. Role Lookup ---
                if (!existingRoles.TryGetValue(item.RoleName, out int roleId))
                {
                    validationErrors.Add($"Row {rowNumber}: Role Name '{item.RoleName}' is invalid or inactive.");
                    continue;
                }

                // --- 3. User Creation or Update ---
                if (existingUsers.TryGetValue(item.EmployeeId, out var userToManage))
                {
                    // --- UPDATE EXISTING USER ---
                    bool isModified = false;

                    // Prevent updating Identity User
                    if (userToManage.UserType != "System")
                    {
                        validationErrors.Add($"Row {rowNumber}: User is an existing '{userToManage.UserType}' user and cannot be bulk updated as a System user.");
                        continue;
                    }

                    // Check for scalar property changes
                    if (userToManage.Username != item.Username) { userToManage.Username = item.Username; isModified = true; }
                    if (userToManage.Email != item.Email) { userToManage.Email = item.Email; isModified = true; }
                    if (userToManage.PhoneNumber != item.PhoneNumber) { userToManage.PhoneNumber = item.PhoneNumber; isModified = true; }
                    if (userToManage.Position != item.Position) { userToManage.Position = item.Position; isModified = true; }

                    // FIX 1: Check if the role needs changing safely
                    if (userToManage.Roles.FirstOrDefault()?.Id != roleId)
                    {
                        isModified = true; // Role update required
                    }

                    if (isModified)
                    {
                        // FIX 2: Role Update Logic (Efficiently handled)
                        if (roleId > 0)
                        {
                            // Roles collection is already included/loaded from Section 2
                            userToManage.Roles.Clear();
                            var newRole = allRoles.FirstOrDefault(x => x.Id == roleId);

                            if (newRole != null)
                            {
                                userToManage.Roles.Add(newRole);
                            }
                        }
                        // No need for _context.UserMasters.Update(userToManage) because it's tracked.
                    }
                }
                else
                {
                    // --- CREATE NEW USER ---
                    var newUser = new Models.UserMaster
                    {
                        EmployeeId = item.EmployeeId,
                        Username = item.Username,
                        Email = item.Email,
                        PhoneNumber = item.PhoneNumber,
                        Position = item.Position,
                        UserType = "System",
                        IsActive = true,
                        Password = BCrypt.Net.BCrypt.HashPassword(item.Password),
                        // Roles = new List<Models.Role> { allRoles.FirstOrDefault(r => r.Id == roleId) } // Assign role on creation
                    };

                    // FIX 3: Assign the role via the collection for new users
                    var initialRole = allRoles.FirstOrDefault(r => r.Id == roleId);
                    if (initialRole != null)
                    {
                        newUser.Roles.Add(initialRole);
                    }

                    newUsers.Add(newUser);
                }
            }


            if (validationErrors.Any())
            {
                // Final check and logging for business validation errors
                importLog.ErrorLogs = string.Join("\n", validationErrors);
                importLog.ImportStatus = false;
                await _context.SaveChangesAsync();
                return BaseResponse<string>.Fail(400, "Validation Failed:\n" + string.Join("\n", validationErrors));
            }

            // *********************************************************************************
            // Section 4: Final Database Actions and Cleanup
            // *********************************************************************************

            if (newUsers.Any())
            {
                await _context.UserMasters.AddRangeAsync(newUsers);
            }

            await _context.SaveChangesAsync(); // Save all inserts and updates

            // Clear cache after successful update
            const string UserListCachePrefix = "users:list:*";
            await _cacheService.DeleteByPrefixAsync(UserListCachePrefix);

            // Final logging and file saving
            try
            {
                // 1. Save the file and get the full physical path AND the relative web path
                // NOTE: Tuple deconstruction assumes (physicalPath, relativeWebPath)
                (string physicalPath, string relativeWebPath,_) = await FileHelper
                    .SaveFileAsync(_webHostEnvironment, file, "Uploads/User/Success", "UserSystem");

                // 2. CONSTRUCT THE FULL DOWNLOADABLE URL (FIXED)
                // Get the base components of the current request from injected accessor.
                var request = _httpContextAccessor.HttpContext?.Request; // <<-- FIX IS HERE

                if (request == null)
                {
                    throw new InvalidOperationException("HttpContext is not available to construct the full URL.");
                }

                string scheme = request.Scheme;
                string host = request.Host.ToUriComponent();

                // Combine them to create the absolute URL: https://example.com/Uploads/User/Success/...
                string fullUrl = $"{scheme}://{host}/{relativeWebPath.Replace('\\', '/')}";

                // 3. APPLY THE LOGIC (Updating an existing log entry)
                var updateImportLog = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLog.Id);

                if (updateImportLog != null)
                {
                    // Store the full, downloadable URL
                    updateImportLog.FilePath = fullUrl;
                    updateImportLog.SuccessFilePath = relativeWebPath.Replace('\\', '/');
                    updateImportLog.ImportStatus = true;

                    // Save changes to the ImportLog table
                    await _context.SaveChangesAsync();
                


                }
            
                else
                {
                    // Handle the case where "Uploads" is not found in the path
                }


            }
            catch (Exception ex)
            {
                // Log the file saving failure
                importLog.ErrorLogs = $"An error occurred while saving the success file: {ex.Message}";
                importLog.ImportStatus = false;
                await _context.SaveChangesAsync();
                Console.WriteLine(importLog.SuccessFilePath);
            }

            return BaseResponse<string>.Success("User synchronization complete.",
                                                $"Created: {newUsers.Count} | Updated: {data.Count - newUsers.Count}");
        }

        public async Task<BaseResponse<string>> UploadBulkUserIdentityDataAsExcel(IFormFile file)
        {
            // NOTE: This uses the minimal set of fields expected for an Identity User bulk upload.

            var importUserLog = new Models.ImportLog
            {
                FileName = file.FileName,
                ImportType = "User-Identity",
            };

            _context.ImportLogs.Add(importUserLog);
            await _context.SaveChangesAsync();
            var importLog = _mapper.Map<ImportLogWriteDto>(importUserLog);

            var data = new List<UploadUserSystemDto>();
            var validationErrors = new List<string>();


            // ***********************************************************************
            // Section 1: Parse the Excel File (No changes to logic structure here)
            // ***********************************************************************
            try
            {
                using var stream = file.OpenReadStream();
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().ToList();

                if (rows.Count <= 1)
                {
                    throw new ValidationException("Excel file is empty or contains only a header row.");
                }

                var headerRow = rows.First();
                var headers = headerRow.Cells()
                    .ToDictionary(cell => cell.GetString().Trim(), cell => cell.Address.ColumnNumber, StringComparer.OrdinalIgnoreCase);

                var properties = typeof(UploadUserSystemDto).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanWrite)
                    .ToList();

                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];
                    var item = new UploadUserSystemDto();

                    if (row.IsEmpty() || string.IsNullOrWhiteSpace(row.CellsUsed().Select(c => c.GetString()).FirstOrDefault()))
                    {
                        continue;
                    }

                    foreach (var prop in properties)
                    {
                        // Only process the EmployeeId and RoleName fields from the template/DTO
                        if (prop.Name.Equals("EmployeeId", StringComparison.OrdinalIgnoreCase) ||
                            prop.Name.Equals("RoleName", StringComparison.OrdinalIgnoreCase))
                        {
                            if (headers.TryGetValue(prop.Name, out int colIndex))
                            {
                                try
                                {
                                    var cell = row.Cell(colIndex);
                                    var value = GetCellValue(cell, prop.PropertyType);

                                    if (value is string strValue)
                                    {
                                        prop.SetValue(item, strValue.Trim());
                                    }
                                    else
                                    {
                                        prop.SetValue(item, value);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    throw new ValidationException($"Error in row {i + 1}, column '{prop.Name}': {ex.Message}");
                                }
                            }
                        }
                    }
                    data.Add(item);
                }
            }
            catch (ValidationException vex)
            {
                // Catch validation exception from inside parsing loop
                validationErrors.Add(vex.Message);
            }
            catch (Exception ex)
            {
                importLog.ImportStatus = false;
                importLog.ErrorLogs = "500 Error reading Excel file: " + ex.Message;
                await _context.SaveChangesAsync();
                return BaseResponse<string>.Fail(500, "Critical Error reading Excel file: " + ex.Message);
            }

            if (!data.Any() || validationErrors.Any())
            {
                // If parsing failed or initial errors were found, stop here.
                importLog.ErrorLogs = string.Join("\n", validationErrors);
                importLog.ImportStatus = false;
                await _context.SaveChangesAsync();
                return BaseResponse<string>.Fail(400, "Validation Failed:\n" + string.Join("\n", validationErrors));
            }


            // *********************************************************************************
            // Section 2: Fetch existing reference data (Users and Roles)
            // *********************************************************************************

            var existingRoles = await _context.Roles
                .Where(r => r.IsActive == true)
                .ToDictionaryAsync(r => r.NameEn, r => r.Id, StringComparer.OrdinalIgnoreCase);

            // FIX 3: Fetch all roles for collection modification
            var allRoles = await _context.Roles.ToListAsync();

            // FIX 4: Include Roles collection when fetching existing users
            var existingUsers = await _context.UserMasters
                .Include(u => u.Roles)
                .ToDictionaryAsync(u => u.EmployeeId, u => u, StringComparer.OrdinalIgnoreCase);

            var newUsers = new List<Models.UserMaster>();


            // *********************************************************************************
            // Section 3: Validation, Role Lookup, and User Creation/Update
            // *********************************************************************************

            foreach (var item in data)
            {
                int rowNumber = data.IndexOf(item) + 2;

                // --- 1. REQUIRED FIELD CHECKS (Identity User) ---
                if (string.IsNullOrWhiteSpace(item.EmployeeId))
                {
                    validationErrors.Add($"Row {rowNumber}: Employee ID is required."); continue;
                }
                if (string.IsNullOrWhiteSpace(item.RoleName))
                {
                    validationErrors.Add($"Row {rowNumber}: Role Name is required."); continue;
                }

                // --- 2. Role Lookup ---
                if (!existingRoles.TryGetValue(item.RoleName, out int roleId))
                {
                    validationErrors.Add($"Row {rowNumber}: Role Name '{item.RoleName}' is invalid or inactive.");
                    continue;
                }

                // --- 3. User Creation or Update ---
                if (existingUsers.TryGetValue(item.EmployeeId, out var userToManage))
                {
                    // --- UPDATE EXISTING IDENTITY USER ---

                    // Prevent updating a System User
                    if (userToManage.UserType == "System")
                    {
                        validationErrors.Add($"Row {rowNumber}: User is a 'System' user and cannot be updated via the Identity template.");
                        continue;
                    }

                    // FIX 5: Check if role needs updating safely
                    if (userToManage.Roles.FirstOrDefault()?.Id != roleId)
                    {
                        // Role update is required
                        var newRole = allRoles.FirstOrDefault(x => x.Id == roleId);

                        if (newRole != null)
                        {
                            // Update Role: Clear existing and add new one (EF Core tracks this change)
                            userToManage.Roles.Clear();
                            userToManage.Roles.Add(newRole);
                            // No need to set isModified = true, as collection manipulation tracks changes automatically.
                        }
                    }
                }
                else
                {
                    // --- CREATE NEW IDENTITY USER ---
                    var newUser = new Models.UserMaster
                    {
                        EmployeeId = item.EmployeeId,
                        Username = item.EmployeeId,
                        UserType = "Identity",
                        IsActive = true,
                        Password = null, // External auth user
                        Roles = new List<Models.Role>() // Initialize collection
                    };

                    // FIX 6: Assign role collection to new user
                    var initialRole = allRoles.FirstOrDefault(r => r.Id == roleId);
                    if (initialRole != null)
                    {
                        newUser.Roles.Add(initialRole);
                    }

                    newUsers.Add(newUser);
                }
            }


            if (validationErrors.Any())
            {
                // Final validation check after processing all rows
                importLog.ErrorLogs = string.Join("\n", validationErrors);
                importLog.ImportStatus = false;
                await _context.SaveChangesAsync();
                return BaseResponse<string>.Fail(400, "Validation Failed:\n" + string.Join("\n", validationErrors));
            }

            // *********************************************************************************
            // Section 4: Final Database Actions and Cleanup
            // *********************************************************************************

            if (newUsers.Any())
            {
                await _context.UserMasters.AddRangeAsync(newUsers);
            }

            //await _context.SaveChangesAsync();

            // Clear cache after successful update
            const string UserListCachePrefix = "users:list:*";
            await _cacheService.DeleteByPrefixAsync(UserListCachePrefix);

            string updateMessage = $"User has been imported.";
            //await _signalRService.BroadcastUpdateAsync("User Update", updateMessage);

            // Final logging and file saving
            // The block you provided:
            // Final logging and file saving
            try
            {
                // 1. Save the file and get the full physical path AND the relative web path
                // NOTE: Tuple deconstruction assumes (physicalPath, relativeWebPath)
                (string physicalPath, string relativeWebPath, _) = await FileHelper
                    .SaveFileAsync(_webHostEnvironment, file, "Uploads/User/Success", "UserSystem");

                // 2. CONSTRUCT THE FULL DOWNLOADABLE URL (FIXED)
                // Get the base components of the current request from injected accessor.
                var request = _httpContextAccessor.HttpContext?.Request; // <<-- FIX IS HERE

                if (request == null)
                {
                    throw new InvalidOperationException("HttpContext is not available to construct the full URL.");
                }

                string scheme = request.Scheme;
                string host = request.Host.ToUriComponent();

                // Combine them to create the absolute URL: https://example.com/Uploads/User/Success/...
                string fullUrl = $"{scheme}://{host}/{relativeWebPath.Replace('\\', '/')}";

                // 3. APPLY THE LOGIC (Updating an existing log entry)
                var updateImportLog = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLog.Id);

                if (updateImportLog != null)
                {
                    // Store the full, downloadable URL
                    updateImportLog.FilePath = fullUrl;
                    updateImportLog.SuccessFilePath = relativeWebPath.Replace('\\', '/');
                    updateImportLog.ImportStatus = true;

                    // Save changes to the ImportLog table
                    await _context.SaveChangesAsync();



                }

                else
                {
                    // Handle the case where "Uploads" is not found in the path
                }
            }
            catch (Exception ex)
            {
                importLog.ErrorLogs = $"File Save/Final Log Error: {ex.Message}. Inner Exception: {ex.InnerException?.Message}";
                importLog.ImportStatus = false;

                await _context.SaveChangesAsync();

                return BaseResponse<string>.Fail(500, "Final file processing failed. See logs for details.");
            }


            return BaseResponse<string>.Success("Identity User synchronization complete.",
                                                $"Created: {newUsers.Count} | Updated: {data.Count - newUsers.Count}");
        }



        public async Task<BaseResponse<string>> PendingBulkUploadUserSystem(IFormFile file)
        {
            // --- Initial Log Setup (Status: Pending) ---
            var importUserLog = new Models.ImportLog
            {
                FileName = file.FileName,
                ImportType = "User-System",
                ImportStatus = false, // Set to false initially, indicating pending or failed.
                FilePath = null,      // Will store the full URL later
                SuccessFilePath = null // Will store the relative path later
            };

            _context.ImportLogs.Add(importUserLog);
            await _context.SaveChangesAsync();
            var importLog = _mapper.Map<ImportLogWriteDto>(importUserLog);

            var data = new List<UploadUserSystemDto>();
            var validationErrors = new List<string>();


            // ***********************************************************************
            // Section 1: Parse the Excel File and Validation
            // ***********************************************************************
            try
            {
                using var stream = file.OpenReadStream();
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().ToList();

                if (rows.Count <= 1)
                {
                    throw new ValidationException("Excel file is empty or contains only a header row.");
                }

                var headerRow = rows.First();
                var headers = headerRow.Cells()
                    .ToDictionary(cell => cell.GetString().Trim(), cell => cell.Address.ColumnNumber, StringComparer.OrdinalIgnoreCase);

                var properties = typeof(UploadUserSystemDto).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanWrite)
                    .ToList();

                for (int i = 1; i < rows.Count; i++) // Start from the second row
                {
                    var row = rows[i];
                    var item = new UploadUserSystemDto();
                    int rowNumber = i + 1;

                    if (row.IsEmpty() || string.IsNullOrWhiteSpace(row.CellsUsed().Select(c => c.GetString()).FirstOrDefault()))
                    {
                        continue;
                    }

                    foreach (var prop in properties)
                    {
                        if (headers.TryGetValue(prop.Name, out int colIndex))
                        {
                            try
                            {
                                var cell = row.Cell(colIndex);
                                var value = GetCellValue(cell, prop.PropertyType);

                                if (value is string strValue)
                                {
                                    prop.SetValue(item, strValue.Trim());
                                }
                                else
                                {
                                    prop.SetValue(item, value);
                                }
                            }
                            catch (Exception ex)
                            {
                                validationErrors.Add($"Row {rowNumber}, Column '{prop.Name}': Data format error: {ex.Message}");
                                goto NextRow;
                            }
                        }
                    }
                    data.Add(item);

                NextRow:;
                }
            }
            catch (ValidationException vex)
            {
                validationErrors.Add(vex.Message);
            }
            catch (Exception ex)
            {
                var logToUpdate = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLog.Id);
                if (logToUpdate != null)
                {
                    logToUpdate.ErrorLogs = "500 Critical Error reading Excel file: " + ex.Message;
                    logToUpdate.ImportStatus = false;
                    await _context.SaveChangesAsync();
                }
                return BaseResponse<string>.Fail(500, "Critical Error reading Excel file: " + ex.Message);
            }

            // --- Business Validation (Role Lookup & Required Fields) ---

            // Fetch required roles for validation (still needed to validate the file data)
            var existingRoles = await _context.Roles
                .Where(r => r.IsActive == true)
                .ToDictionaryAsync(r => r.NameEn, r => r.Id, StringComparer.OrdinalIgnoreCase);

            // Fetch existing users for validation (still needed to validate UserType consistency)
            var existingUsers = await _context.UserMasters
                .ToDictionaryAsync(u => u.EmployeeId, u => u, StringComparer.OrdinalIgnoreCase);

            foreach (var item in data)
            {
                int rowNumber = data.IndexOf(item) + 2;

                // --- REQUIRED FIELD CHECKS (System User) ---
                if (string.IsNullOrWhiteSpace(item.EmployeeId)) { validationErrors.Add($"Row {rowNumber}: Employee ID is required."); continue; }
                if (string.IsNullOrWhiteSpace(item.Username)) { validationErrors.Add($"Row {rowNumber}: Username is required."); continue; }
                if (string.IsNullOrWhiteSpace(item.Password)) { validationErrors.Add($"Row {rowNumber}: Password is required."); continue; }
                if (string.IsNullOrWhiteSpace(item.RoleName)) { validationErrors.Add($"Row {rowNumber}: Role Name is required."); continue; }

                // --- Role Lookup ---
                if (!existingRoles.TryGetValue(item.RoleName, out _))
                {
                    validationErrors.Add($"Row {rowNumber}: Role Name '{item.RoleName}' is invalid or inactive.");
                    continue;
                }

                // --- User Type Consistency Check ---
                if (existingUsers.TryGetValue(item.EmployeeId, out var userToManage))
                {
                    if (userToManage.UserType != "System")
                    {
                        validationErrors.Add($"Row {rowNumber}: User is an existing '{userToManage.UserType}' user and cannot be bulk updated as a System user.");
                        continue;
                    }
                }
            }

            // --- Initial Failure Check (if parsing or basic validation failed) ---
            if (!data.Any() || validationErrors.Any())
            {
                var logToUpdate = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLog.Id);
                if (logToUpdate != null)
                {
                    logToUpdate.ErrorLogs = string.Join("\n", validationErrors);
                    logToUpdate.ImportStatus = false;
                    await _context.SaveChangesAsync();
                }
                return BaseResponse<string>.Fail(400, "Validation Failed:\n" + string.Join("\n", validationErrors));
            }


            // *********************************************************************************
            // Section 2: File Save and Final Log Update (SET STATUS TO PENDING)
            // *********************************************************************************

            string statusMessage = $"Successfully parsed {data.Count} rows. Status set to Pending Approval.";

            try
            {
                // 1. Save the file and get the full physical path AND the relative web path
                (string physicalPath, string relativeWebPath, _) = await FileHelper
                    .SaveFileAsync(_webHostEnvironment, file, "Uploads/User/Pending", "UserSystem"); // Changed subfolder to Pending

                // 2. CONSTRUCT THE FULL DOWNLOADABLE URL
                var request = _httpContextAccessor.HttpContext?.Request;
                string fullUrl = physicalPath; // Fallback

                if (request != null)
                {
                    string scheme = request.Scheme;
                    string host = request.Host.ToUriComponent();
                    fullUrl = $"{scheme}://{host}/{relativeWebPath.Replace('\\', '/')}";
                }
                else
                {
                    statusMessage += " (Warning: Could not determine base URL.)";
                }

                // 3. Update the log entry with paths and PENDING status
                var updateImportLog = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLog.Id);

                if (updateImportLog != null)
                {
                    updateImportLog.FilePath = fullUrl;
                    updateImportLog.SuccessFilePath = relativeWebPath.Replace('\\', '/');
                    updateImportLog.ImportStatus = true; // Crucial: Set status to PENDING
                    updateImportLog.Message = statusMessage;

                    // Save changes to the ImportLog table
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                // Update the log failure if the file save or final log update fails
                var logToUpdate = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLog.Id);
                if (logToUpdate != null)
                {
                    logToUpdate.ErrorLogs = $"File Save/Final Log Error: {ex.Message}. Inner Exception: {ex.InnerException?.Message}";
                    logToUpdate.ImportStatus = false;
                    await _context.SaveChangesAsync();
                }
                return BaseResponse<string>.Fail(500, "Final file processing failed. See logs for details.");
            }

            // --- Signal completion and pending status ---
            //await _signalRService.BroadcastUpdateAsync("User System Import Pending", statusMessage);

            return BaseResponse<string>.Success(statusMessage,
                                                $"Total Rows Parsed: {data.Count}");
        }


     
        public async Task<BaseResponse<string>> PendingBulkUploadUserIdentity(IFormFile file)
        {
            // --- Initial Log Setup (Status: Pending) ---
            var importUserLog = new Models.ImportLog
            {
                FileName = file.FileName,
                ImportType = "User-Identity",
                ImportStatus = false, // Set to false initially, indicating pending or failed.
                FilePath = null,      // Will store the full URL later
                SuccessFilePath = null, // Will store the relative path later
                
            };

            _context.ImportLogs.Add(importUserLog);
            await _context.SaveChangesAsync();
            var importLog = _mapper.Map<ImportLogWriteDto>(importUserLog);

            var data = new List<UploadUserSystemDto>();
            var validationErrors = new List<string>();


            // ***********************************************************************
            // Section 1: Parse the Excel File and Validation
            // ***********************************************************************
            try
            {
                using var stream = file.OpenReadStream();
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().ToList();

                if (rows.Count <= 1)
                {
                    throw new ValidationException("Excel file is empty or contains only a header row.");
                }

                var headerRow = rows.First();
                var headers = headerRow.Cells()
                    .ToDictionary(cell => cell.GetString().Trim(), cell => cell.Address.ColumnNumber, StringComparer.OrdinalIgnoreCase);

                var properties = typeof(UploadUserSystemDto).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanWrite)
                    .ToList();

                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];
                    var item = new UploadUserSystemDto();
                    int rowNumber = i + 1;

                    if (row.IsEmpty() || string.IsNullOrWhiteSpace(row.CellsUsed().Select(c => c.GetString()).FirstOrDefault()))
                    {
                        continue;
                    }

                    foreach (var prop in properties)
                    {
                        // Only process the EmployeeId and RoleName fields
                        if (prop.Name.Equals("EmployeeId", StringComparison.OrdinalIgnoreCase) ||
                            prop.Name.Equals("RoleName", StringComparison.OrdinalIgnoreCase))
                        {
                            if (headers.TryGetValue(prop.Name, out int colIndex))
                            {
                                try
                                {
                                    var cell = row.Cell(colIndex);
                                    var value = GetCellValue(cell, prop.PropertyType);

                                    if (value is string strValue)
                                    {
                                        prop.SetValue(item, strValue.Trim());
                                    }
                                    else
                                    {
                                        prop.SetValue(item, value);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // Capture data parsing errors but continue parsing the file
                                    validationErrors.Add($"Error in row {rowNumber}, column '{prop.Name}': {ex.Message}");
                                }
                            }
                        }
                    }
                    data.Add(item);
                }
            }
            catch (ValidationException vex)
            {
                validationErrors.Add(vex.Message);
            }
            catch (Exception ex)
            {
                // Catch critical file access/library exceptions
                var logToUpdate = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLog.Id);
                if (logToUpdate != null)
                {
                    logToUpdate.ErrorLogs = "500 Critical Error reading Excel file: " + ex.Message;
                    logToUpdate.ImportStatus = false;
                    await _context.SaveChangesAsync();
                }
                return BaseResponse<string>.Fail(500, "Critical Error reading Excel file: " + ex.Message);
            }

            // --- Business Validation (Role Lookup) ---
            var existingRoles = await _context.Roles
                .Where(r => r.IsActive == true)
                .ToDictionaryAsync(r => r.NameEn, r => r.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var item in data)
            {
                int rowNumber = data.IndexOf(item) + 2;

                if (string.IsNullOrWhiteSpace(item.EmployeeId))
                {
                    validationErrors.Add($"Row {rowNumber}: Employee ID is required.");
                }
                if (string.IsNullOrWhiteSpace(item.RoleName))
                {
                    validationErrors.Add($"Row {rowNumber}: Role Name is required.");
                }
                // Check if role exists
                else if (!existingRoles.ContainsKey(item.RoleName))
                {
                    validationErrors.Add($"Row {rowNumber}: Role Name '{item.RoleName}' is invalid or inactive.");
                }
            }

            // --- Initial Failure Check ---
            if (!data.Any() || validationErrors.Any())
            {
                var logToUpdate = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLog.Id);
                if (logToUpdate != null)
                {
                    logToUpdate.ErrorLogs = string.Join("\n", validationErrors);
                    logToUpdate.ImportStatus = false;
                    await _context.SaveChangesAsync();
                }
                return BaseResponse<string>.Fail(400, "Validation Failed:\n" + string.Join("\n", validationErrors));
            }

            // *********************************************************************************
            // Section 2: File Save and Final Log Update (SET STATUS TO PENDING)
            // *********************************************************************************

            string statusMessage = $"Successfully parsed {data.Count} rows. Status set to Pending Approval.";

            try
            {
                // 1. Save the file and get the full physical path AND the relative web path
                (string physicalPath, string relativeWebPath, _) = await FileHelper
                    .SaveFileAsync(_webHostEnvironment, file, "Uploads/User/Pending", "UserIdentity"); // Changed subfolder to Pending

                // 2. CONSTRUCT THE FULL DOWNLOADABLE URL
                var request = _httpContextAccessor.HttpContext?.Request;

                if (request == null)
                {
                    // If HttpContext is missing, log the physical path and mark as pending/error
                    statusMessage += " (Warning: Could not determine base URL.)";
                }

                string fullUrl = physicalPath; // Fallback to physical path if URL construction fails

                if (request != null)
                {
                    string scheme = request.Scheme;
                    string host = request.Host.ToUriComponent();
                    fullUrl = $"{scheme}://{host}/{relativeWebPath.Replace('\\', '/')}";
                }

                // 3. Update the log entry with paths and PENDING status
                var updateImportLog = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLog.Id);

                if (updateImportLog != null)
                {
                    // FilePath stores the full URL for easy download
                    updateImportLog.FilePath = fullUrl;
                    // SuccessFilePath stores the relative path (used by the server/future processing)
                    updateImportLog.SuccessFilePath = relativeWebPath.Replace('\\', '/');
                    // Crucial: Set status to PENDING (true means it was successfully saved, but needs approval)
                    updateImportLog.ImportStatus = true;
                    updateImportLog.Message = statusMessage;

                    // Save changes to the ImportLog table
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                // Update the log failure if the file save or final log update fails
                var logToUpdate = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLog.Id);
                if (logToUpdate != null)
                {
                    logToUpdate.ErrorLogs = $"File Save/Final Log Error: {ex.Message}. Inner Exception: {ex.InnerException?.Message}";
                    logToUpdate.ImportStatus = false;
                    await _context.SaveChangesAsync();
                }
                return BaseResponse<string>.Fail(500, "Final file processing failed. See logs for details.");
            }

            // --- Signal completion and pending status ---
            //await _signalRService.BroadcastUpdateAsync("User Import Pending", statusMessage);

            return BaseResponse<string>.Success(statusMessage,
                                                $"Total Rows Parsed: {data.Count}");
        }


        public async Task<BaseResponse<ImportLogReadDto>> ApproveImportLogUserSystem(int importLogId)
        {
            var userClaimsPrincipal = _httpContextAccessor.HttpContext?.User;

            // --- Use the standard ClaimTypes.NameIdentifier ---
            // This is the standard .NET way to look for the User ID claim.
            var userIdClaim = userClaimsPrincipal?.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                // Fallback to "sub" if NameIdentifier didn't work (for non-standard setups)
                userIdClaim = userClaimsPrincipal?.FindFirst("sub");
            }

            if (userIdClaim == null)
            {
                throw new NotFoundException("User is authenticated, but the User ID claim ('sub' or NameIdentifier) is missing from the token.");

            }


            // --- 1. Fetch and Validate Import Log ---
            var importLog = await _context.ImportLogs
                .FirstOrDefaultAsync(l => l.Id == importLogId);

            if (importLog == null)
            {
                throw new NotFoundException($"Import Log ID {importLogId} not found.");

            }

            // Check for PENDING status and correct type
            if (importLog.ImportStatus != true || importLog.ImportType != "User-System")
            {
                throw new ValidationException($"Log ID {importLogId} is not pending System User import or is already processed.");

            }

            if (string.IsNullOrEmpty(importLog.SuccessFilePath))
            {
                throw new ValidationException("Pending file path is missing in the log entry.");

            }

            // --- 2. Resolve Physical File Path ---
            string relativePath = importLog.SuccessFilePath.Replace('/', Path.DirectorySeparatorChar);
            string physicalPath = Path.Combine(_webHostEnvironment.ContentRootPath, relativePath);

            if (!File.Exists(physicalPath))
            {
                // Log update handled inside catch/fail path for safety
                importLog.ImportStatus = false;
                importLog.ErrorLogs = $"Approval failed: Staged file not found at {physicalPath}";
                await _context.SaveChangesAsync();

                throw new InternalServerException("Staged file for approval not found on server.");

            }


            // --- 3. Execute Core Processing Logic ---
            var data = new List<UploadUserSystemDto>();
            var validationErrors = new List<string>();
            var newUsers = new List<Models.UserMaster>();

            try
            {
                using var stream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read);
                using var workbook = new XLWorkbook(stream);

                // --- Re-Parsing Logic ---
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().ToList();
                var headerRow = rows.First();
                var headers = headerRow.Cells()
                    .ToDictionary(cell => cell.GetString().Trim(), cell => cell.Address.ColumnNumber, StringComparer.OrdinalIgnoreCase);

                var properties = typeof(UploadUserSystemDto).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanWrite)
                    .ToList();

                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];
                    var item = new UploadUserSystemDto();
                    int rowNumber = i + 1;

                    if (row.IsEmpty() || string.IsNullOrWhiteSpace(row.CellsUsed().Select(c => c.GetString()).FirstOrDefault())) { continue; }

                    foreach (var prop in properties)
                    {
                        if (headers.TryGetValue(prop.Name, out int colIndex))
                        {
                            var cell = row.Cell(colIndex);
                            var value = GetCellValue(cell, prop.PropertyType);
                            prop.SetValue(item, value is string strValue ? strValue.Trim() : value);
                        }
                    }
                    data.Add(item);
                }
                // --- End Re-Parsing Logic ---

                if (!data.Any())
                {
                    throw new ValidationException("The staged file contains no valid data rows to process.");
                }

                // Fetch reference data (Roles and Users)
                var existingRoles = await _context.Roles
                    .Where(r => r.IsActive == true)
                    .ToDictionaryAsync(r => r.NameEn, r => r.Id, StringComparer.OrdinalIgnoreCase);

                var allRoles = await _context.Roles.ToListAsync();

                var existingUsers = await _context.UserMasters
                    .Include(u => u.Roles)
                    .ToDictionaryAsync(u => u.EmployeeId, u => u, StringComparer.OrdinalIgnoreCase);


                // --- Actual User Creation/Update Logic (System User) ---
                foreach (var item in data)
                {
                    int rowNumber = data.IndexOf(item) + 2;

                    // Basic validation check (assuming strict validation passed in pending upload)
                    if (string.IsNullOrWhiteSpace(item.EmployeeId) || string.IsNullOrWhiteSpace(item.RoleName) || string.IsNullOrWhiteSpace(item.Password)) continue;
                    if (!existingRoles.TryGetValue(item.RoleName, out int roleId)) continue;

                    if (existingUsers.TryGetValue(item.EmployeeId, out var userToManage))
                    {
                        // --- UPDATE EXISTING SYSTEM USER ---

                        // 🛑 CRITICAL CHECK: Prevent updating Identity Users via the System template
                        if (userToManage.UserType != "System")
                        {
                            // This is a logic error that should have been caught in the PendingUpload,
                            // but we protect the system here and skip the update.
                            validationErrors.Add($"Row {rowNumber}: User is an existing '{userToManage.UserType}' and cannot be updated via this approval.");
                            continue;
                        }

                        bool isModified = false;

                        // Update scalar properties
                        if (userToManage.Username != item.Username) { userToManage.Username = item.Username; isModified = true; }
                        if (userToManage.Email != item.Email) { userToManage.Email = item.Email; isModified = true; }
                        if (userToManage.PhoneNumber != item.PhoneNumber) { userToManage.PhoneNumber = item.PhoneNumber; isModified = true; }
                        if (userToManage.Position != item.Position) { userToManage.Position = item.Position; isModified = true; }

                        // Update Role
                        if (userToManage.Roles.FirstOrDefault()?.Id != roleId)
                        {
                            var newRole = allRoles.FirstOrDefault(x => x.Id == roleId);
                            if (newRole != null)
                            {
                                userToManage.Roles.Clear();
                                userToManage.Roles.Add(newRole);
                                isModified = true;
                            }
                        }

                        // Update Password if a new one is provided in the file (assuming file password field is only for updates)
                        if (!string.IsNullOrWhiteSpace(item.Password))
                        {
                            userToManage.Password = BCrypt.Net.BCrypt.HashPassword(item.Password);
                            isModified = true;
                        }

                        if (isModified)
                        {
                            // Mark as modified if tracked object changes were scalar properties
                            _context.UserMasters.Update(userToManage);
                        }
                    }
                    else
                    {
                        // --- CREATE NEW SYSTEM USER ---
                        var newUser = new Models.UserMaster
                        {
                            EmployeeId = item.EmployeeId,
                            Username = item.Username,
                            Email = item.Email,
                            PhoneNumber = item.PhoneNumber,
                            Position = item.Position,
                            UserType = "System",
                            IsActive = true,
                            // Crucial: Hash the password for the new user
                            Password = BCrypt.Net.BCrypt.HashPassword(item.Password),
                            Roles = new List<Models.Role>()
                        };

                        var initialRole = allRoles.FirstOrDefault(r => r.Id == roleId);
                        if (initialRole != null)
                        {
                            newUser.Roles.Add(initialRole);
                        }
                        newUsers.Add(newUser);
                    }
                }

                // --- Final Commit ---
                if (newUsers.Any())
                {
                    await _context.UserMasters.AddRangeAsync(newUsers);
                }

                await _context.SaveChangesAsync(); // Final commit of user creation/update

                // --- Final Log Update (Set to Approved/Completed) ---
                string successMessage = $"Approved successfully. Created: {newUsers.Count} | Updated: {data.Count - newUsers.Count}";

                var approverUser = await _context.UserMasters.FirstOrDefaultAsync(x => x.EmployeeId == userIdClaim.Value);

                importLog.ApproverUserId = approverUser?.Id;

                // Use ImportStatus=false to indicate it's no longer pending/active for approval
                importLog.ImportStatus = false;
                importLog.Message = successMessage;
                importLog.TotalRows = data.Count;
                importLog.Status = "Approved";

                var dt = DateTime.UtcNow.AddHours(7);

                importLog.ApprovalDate = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);

                await _context.SaveChangesAsync();

                // Clear cache after successful update
                const string UserListCachePrefix = "users:list:*";
                await _cacheService.DeleteByPrefixAsync(UserListCachePrefix);

                // --- Signal Success ---
                //await _signalRService.BroadcastUpdateAsync("User System Import Approved", importLog.Message);

                // --- SUCCESS RETURN ---
                var importLogReadDto = await _importLogRepository.GetByIdAsync(importLog.Id);
                return BaseResponse<ImportLogReadDto>.Ok(importLogReadDto, successMessage);
            }
            catch (Exception ex)
            {
                // Catch any failure during the heavy processing
                importLog.ImportStatus = false;
                importLog.ErrorLogs = $"Approval Failed: {ex.Message}. Inner Exception: {ex.InnerException?.Message}";
                await _context.SaveChangesAsync();

                throw new ValidationException("Approval process failed due to data or database error: " + ex.Message);

            }

        }

        public async Task<BaseResponse<ImportLogReadDto>> ApproveImportLogUserIdentity(int importLogId)
        {

            var userClaimsPrincipal = _httpContextAccessor.HttpContext?.User;

            // --- Use the standard ClaimTypes.NameIdentifier ---
            // This is the standard .NET way to look for the User ID claim.
            var userIdClaim = userClaimsPrincipal?.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                // Fallback to "sub" if NameIdentifier didn't work (for non-standard setups)
                userIdClaim = userClaimsPrincipal?.FindFirst("sub");
            }

            if (userIdClaim == null)
            {
                throw new NotFoundException("User is authenticated, but the User ID claim ('sub' or NameIdentifier) is missing from the token.");

            }

            // --- 1. Fetch and Validate Import Log ---
            var importLog = await _context.ImportLogs
                .FirstOrDefaultAsync(l => l.Id == importLogId);

            if (importLog == null)
            {
                throw new ValidationException($"Import Log ID {importLogId} not found.");

            }

            // Check if the log is already processed or is the wrong type
            if (importLog.Status != "Pending" || importLog.ImportType != "User-Identity")
            {
                throw new ValidationException($"Log ID {importLogId} is not pending Identity User import or is already processed.");

            }

            if (string.IsNullOrEmpty(importLog.SuccessFilePath))
            {
                throw new ValidationException("Pending file path is missing in the log entry.");

            }

            // --- 2. Resolve Physical File Path ---
            // Reconstruct the physical path from the relative path stored in the log
            string relativePath = importLog.SuccessFilePath.Replace('/', Path.DirectorySeparatorChar);
            string physicalPath = Path.Combine(_webHostEnvironment.ContentRootPath, relativePath);

            if (!File.Exists(physicalPath))
            {
                // Update log status to indicate file missing failure
                importLog.ImportStatus = false;
                importLog.ErrorLogs = $"Approval failed: Staged file not found at {physicalPath}";
                await _context.SaveChangesAsync();
                throw new ValidationException("Staged file for approval not found on server.");
            }


            // --- 3. Execute Core Processing Logic (Previously removed from PendingUpload) ---
            var data = new List<UploadUserSystemDto>();
            var validationErrors = new List<string>();
            var newUsers = new List<Models.UserMaster>();

            // NOTE: We need to re-parse the file to get the data list 'data'.
            // In a real application, you might save the parsed JSON data to a staging table/file 
            // instead of re-parsing the Excel file here for performance.

            try
            {
                using var stream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read);
                using var workbook = new XLWorkbook(stream);
                // ... (Parsing logic similar to Section 1 of PendingUpload method) ...
                // For brevity, assume the parsing logic successfully populates 'data' and 'validationErrors'.
                // If the original parsing was strict, we should only need to check data integrity here.

                // --- Simple Re-Parsing Logic Placeholder ---
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed().ToList();
                var headerRow = rows.First();
                var headers = headerRow.Cells()
                    .ToDictionary(cell => cell.GetString().Trim(), cell => cell.Address.ColumnNumber, StringComparer.OrdinalIgnoreCase);

                var properties = typeof(UploadUserSystemDto).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanWrite)
                    .ToList();

                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];
                    var item = new UploadUserSystemDto();
                    int rowNumber = i + 1;

                    if (row.IsEmpty() || string.IsNullOrWhiteSpace(row.CellsUsed().Select(c => c.GetString()).FirstOrDefault())) { continue; }

                    foreach (var prop in properties)
                    {
                        if (prop.Name.Equals("EmployeeId", StringComparison.OrdinalIgnoreCase) ||
                            prop.Name.Equals("RoleName", StringComparison.OrdinalIgnoreCase))
                        {
                            if (headers.TryGetValue(prop.Name, out int colIndex))
                            {
                                var cell = row.Cell(colIndex);
                                var value = GetCellValue(cell, prop.PropertyType);
                                prop.SetValue(item, value is string strValue ? strValue.Trim() : value);
                            }
                        }
                    }
                    data.Add(item);
                }
                // --- End Simple Re-Parsing Logic Placeholder ---

                if (!data.Any())
                {
                    throw new ValidationException("The staged file contains no valid data rows to process.");
                }

                // Fetch reference data (Roles and Users) needed for creation/update
                var existingRoles = await _context.Roles
                    .Where(r => r.IsActive == true)
                    .ToDictionaryAsync(r => r.NameEn, r => r.Id, StringComparer.OrdinalIgnoreCase);

                var allRoles = await _context.Roles.ToListAsync();

                var existingUsers = await _context.UserMasters
                    .Include(u => u.Roles)
                    .ToDictionaryAsync(u => u.EmployeeId, u => u, StringComparer.OrdinalIgnoreCase);


                // --- Actual User Creation/Update Logic (Section 3 of original logic) ---
                foreach (var item in data)
                {
                    int rowNumber = data.IndexOf(item) + 2;

                    // Re-validate critical fields (for safety)
                    if (string.IsNullOrWhiteSpace(item.EmployeeId) || string.IsNullOrWhiteSpace(item.RoleName)) continue;

                    if (!existingRoles.TryGetValue(item.RoleName, out int roleId)) continue; // Skip if role is missing/inactive

                    if (existingUsers.TryGetValue(item.EmployeeId, out var userToManage))
                    {
                        // --- UPDATE EXISTING IDENTITY USER (Role update only) ---
                        if (userToManage.UserType != "System" && userToManage.Roles.FirstOrDefault()?.Id != roleId)
                        {
                            var newRole = allRoles.FirstOrDefault(x => x.Id == roleId);
                            if (newRole != null)
                            {
                                userToManage.Roles.Clear();
                                userToManage.Roles.Add(newRole);
                            }
                        }
                    }
                    else
                    {
                        // --- CREATE NEW IDENTITY USER ---
                        var newUser = new Models.UserMaster
                        {
                            EmployeeId = item.EmployeeId,
                            Username = item.EmployeeId,
                            UserType = "Identity",
                            IsActive = true,
                            Password = null,
                            Roles = new List<Models.Role>()
                        };

                        var initialRole = allRoles.FirstOrDefault(r => r.Id == roleId);
                        if (initialRole != null)
                        {
                            newUser.Roles.Add(initialRole);
                        }
                        newUsers.Add(newUser);
                    }
                }

                // --- Commit User Changes ---
                if (newUsers.Any())
                {
                    await _context.UserMasters.AddRangeAsync(newUsers);
                }

                await _context.SaveChangesAsync(); // Final commit of user creation/update

                // --- Final Log Update (Set to Approved/Completed) ---
                importLog.ImportStatus = true; // Still true, but now means "Completed/Approved"
                importLog.Message = $"Approved successfully. Created: {newUsers.Count} | Updated: {data.Count - newUsers.Count}";
                importLog.TotalRows = data.Count;
                importLog.Status = "Approved";

                var approverUser = await _context.UserMasters.FirstOrDefaultAsync(x => x.EmployeeId == userIdClaim.Value);

                importLog.ApproverUserId = approverUser?.Id;

                var dt = DateTime.UtcNow.AddHours(7);

                importLog.ApprovalDate = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);


                await _context.SaveChangesAsync();

                // Clear cache after successful update
                const string UserListCachePrefix = "users:list:*";
                await _cacheService.DeleteByPrefixAsync(UserListCachePrefix);
            }
            catch (Exception ex)
            {
                // Catch any failure during the heavy processing
                importLog.ImportStatus = false;
                importLog.ErrorLogs = $"Approval Failed: {ex.Message}. Inner Exception: {ex.InnerException?.Message}";
                await _context.SaveChangesAsync();
                throw new ValidationException("Approval process failed due to data or database error: " + ex.Message);
            }

            // --- Signal Success ---
            //await _signalRService.BroadcastUpdateAsync("User Import Approved", importLog.Message);

            var importLogReadDto = await _importLogRepository.GetByIdAsync(importLog.Id);

            // 2. Wrap the DTO in a successful BaseResponse<ImportLogReadDto>
            return BaseResponse<ImportLogReadDto>.Ok(importLogReadDto, importLog.Message);

        }

        public async Task<BaseResponse<UserReadDto>> UploadSignatureAsync(int userId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BaseResponse<UserReadDto>.Fail(400, "No file provided.");

            var allowedTypes = new[] { "application/pdf", "image/png", "image/jpeg" };
            if (!allowedTypes.Contains(file.ContentType.ToLower()))
                return BaseResponse<UserReadDto>.Fail(400, "Only PDF, PNG, or JPEG files are allowed.");

            const long maxSize = 5 * 1024 * 1024;
            if (file.Length > maxSize)
                return BaseResponse<UserReadDto>.Fail(400, "File size must not exceed 5MB.");

            var request = _httpContextAccessor.HttpContext?.Request;
            if (request == null)
                return BaseResponse<UserReadDto>.Fail(500, "HttpContext unavailable.");

            var user = await _context.UserMasters
                .Include(u => u.Signature)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return BaseResponse<UserReadDto>.Fail(404, $"User with ID {userId} not found.");

            string physicalPath = null;

            try
            {
                (physicalPath, string relativeWebPath, _) = await FileHelper
                    .SaveFileAsync(_webHostEnvironment, file, "Uploads/User/Signatures", $"Signature_{userId}");

                string fullUrl = $"{request.Scheme}://{request.Host.ToUriComponent()}/{relativeWebPath.Replace('\\', '/')}";

                var fileLocation = new Models.FileLocation
                {
                    FilePath = relativeWebPath.Replace('\\', '/'),
                    FileType = file.ContentType,
                    RefId = userId,
                    FileName = file.FileName,
                    FileLink = fullUrl,
                    CreatedByUserId = userId,
                    CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow.AddHours(7), DateTimeKind.Unspecified), 
                    Location = "LOCAL"
                };

                await _context.FileLocations.AddAsync(fileLocation);
                await _context.SaveChangesAsync();

                var oldSignature = user.Signature;

                user.SignatureId = fileLocation.Id;
                await _context.SaveChangesAsync();

                if (oldSignature != null)
                {
                    var oldPhysicalPath = Path.Combine(
                        _webHostEnvironment.ContentRootPath,
                        oldSignature.FilePath.Replace('/', Path.DirectorySeparatorChar));

                    if (File.Exists(oldPhysicalPath))
                        File.Delete(oldPhysicalPath);

                    _context.FileLocations.Remove(oldSignature);
                    await _context.SaveChangesAsync();
                }

                await _cacheService.DeleteByPrefixAsync("users:list:*");
                await _cacheService.RemoveKeyAsync($"auth:system:{user.EmployeeId}");

                return await GetByIdAsync(userId);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}