using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.UserRole.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Text.Json; // 👈 Needed for JsonSerializer
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using CMG_Retail_ERP_Service.Repositories.Response;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.InkML;
using CMG_Retail_ERP_Service.Services.Redis;


namespace CMG_Retail_ERP_Service.Repositories.Role
{
    public class RoleRepository : BaseRepository, IRoleRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public RoleRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, RoleFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"roles:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "roles:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<RoleReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, RoleFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<RoleReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.Roles.AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.NameEn).ToLower().Contains(val) || (x.NameKh).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }

                queryable = queryable.Include(c => c.Users);
                queryable = queryable.Include(c => c.Permissions); // Expensive join

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<RoleReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<RoleReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

                // 5. 🆕 CACHE WRITE: Store the final, complete PagedResponse object in Redis
                // Roles change infrequently, so use a longer TTL (e.g., 30 minutes to 1 hour).
                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public async Task<RoleReadDto> GetByIdAsync(int id)
        {
            // 1. Fetch the Entity once, including all related entities (Users and Permissions)
            var roleEntity = await _context.Roles
                .Include(c => c.Users)
                .Include(c => c.Permissions) // This includes the linked Permission entities
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (roleEntity == null)
            {
                throw new NotFoundException($"Role with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var roleReadDto = _mapper.Map<RoleReadDto>(roleEntity);

            // 3. 🚨 CRITICAL STEP: Extract the Permission IDs and attach them to the DTO.
            // The Permissions collection will be populated from the Include() above.
            roleReadDto.PermissionIdList = roleEntity.Permissions
                .OrderBy(x => x.DisplayOrder)
                .Select(p => p.Id) // Select only the ID of each Permission
                .ToList();

            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return roleReadDto;
        }

        public async Task<RoleReadDto> CreateAsync(RoleWriteDto dto)
            {

            // Validate required fields
            if (string.IsNullOrEmpty(dto.NameEn))
            {
                throw new ValidationException($"Role name is required!");

            }

            if (dto.PermissionIdList == null || !dto.PermissionIdList.Any())
            {
                throw new ValidationException($"Permission is required! (PermissionIdList cannot be empty)");

            }

            if (dto.PermissionIdList.Any(id => id <= 0))
            {
                throw new ValidationException($"PermissionIdList cannot contain a zero (0) or negative value.");

            }

            // Map DTO to entity
            var role = _mapper.Map<Models.Role>(dto);


            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    // 1. STAGE: Add the new role entity
                    await _context.Roles.AddAsync(role);

                    // NO SAVE HERE! Wait until all changes are staged.

                    // This is required to populate the 'role.Id' property 
                    // needed for the subsequent context retrieval/tracking.
                    // However, if the transaction wrapper handles save/commit,
                    // this line needs to be handled differently. 
                    // In many modern patterns, you rely on the transaction scope.

                    // For simplicity, let's keep the context tracking, but ensure 
                    // the transaction wrapper handles the rollback properly:

                    // --- Core Logic for Linking Permissions ---

                    // Retrieve permissions (this is a READ operation, safe)
                    var permissionsToAdds = await _context.Permissions
                        .Where(p => dto.PermissionIdList.Contains(p.Id))
                        .ToListAsync();

                    var foundIds = permissionsToAdds.Select(p => p.Id).ToList();
                    var missingIds = dto.PermissionIdList.Except(foundIds).ToList();

                    if (missingIds.Any())
                        // If this throws, the transaction wrapper MUST roll back ALL previous changes.
                        throw new KeyNotFoundException($"Permission IDs not found: {string.Join(", ", missingIds)}");

                    // Retrieve the newly added role (or just use the tracked 'role' object if possible)
                    var roleWithPermission = _context.Roles.Include(p => p.Permissions)
                        .FirstOrDefault(x => x.Id == role.Id);
                    // Use .Local or assume 'role' is tracked if you removed the first SaveChanges.

                    foreach (var permissionToAdd in permissionsToAdds)
                    {
                        role.Permissions.Add(permissionToAdd); // Assuming 'role' is still tracked
                    }

                    // 2. COMMIT: Save all staged changes (role creation and permission links)
                    await _context.SaveChangesAsync();

                    const string RoleListCachePrefix = "roles:list:*";

                    // Call the new method
                    await _cacheService.DeleteByPrefixAsync(RoleListCachePrefix);


                });


            }
            catch (KeyNotFoundException ex)
            {
                // Handles the error thrown inside the transaction for missing Permission IDs
               
                throw new NotFoundException(ex.Message);

            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex) when (ex.InnerException != null)
            {
                // Check for the Npgsql exception type
                if (ex.InnerException is Npgsql.PostgresException postgresEx &&
                    postgresEx.SqlState == "23505") // PostgreSQL Unique Violation Error Code
                {
                    throw new ValidationException($"A Role with the name '{dto.NameEn}' already exists.");


                }

                throw new InternalServerException("An unexpected database error occurred, and the transaction was rolled back.");
               

            }
            catch (Exception)
            {
                throw new InternalServerException("An unexpected internal error occurred during creation, and the transaction was rolled back.");


            }

            // 4. Return the created user
            if (role == null)
            {
                throw new InternalServerException("Internal error: Role object was not created after commit.");

            }




            // Return the created
            return await GetByIdAsync(role.Id);
        }

        public async Task<RoleReadDto> UpdateAsync(int id, RoleUpdateDto dto)
        {
            // --- Initial Validation (Cleanly throws 400 ValidationException) ---
            if (string.IsNullOrEmpty(dto.NameEn))
            {
                throw new ValidationException($"Role name is required!"); // Throws 400
            }

            if (dto.PermissionIdList == null || !dto.PermissionIdList.Any())
            {
                throw new ValidationException($"Permission is required! (PermissionIdList cannot be empty)"); // Throws 400
            }

            if (dto.PermissionIdList.Any(permissionId => permissionId <= 0))
            {
                throw new ValidationException($"PermissionIdList cannot contain a zero (0) or negative value."); // Throws 400
            }

            // --- Update Logic and Transaction ---
            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    // 1. Find the existing Role and INCLUDE current Permissions
                    var role = await _context.Roles
                        .Include(r => r.Permissions)
                        .FirstOrDefaultAsync(x => x.Id == id);

                    if (role == null)
                    {
                        // Throws a KeyNotFoundException, which we will map to 404 below
                        throw new KeyNotFoundException($"Cannot find Role with Id {id}!");
                    }

                    // 2. Update scalar properties
                    _mapper.Map(dto, role);

                    // ... (Steps 3.A to 3.C remain the same: determine ADD and REMOVE lists) ...
                    var existingPermissionIds = role.Permissions.Select(p => p.Id).ToList();
                    var permissionsToRemove = role.Permissions
                        .Where(p => !dto.PermissionIdList.Contains(p.Id))
                        .ToList();
                    var permissionIdsToAdd = dto.PermissionIdList
                        .Except(existingPermissionIds)
                        .ToList();

                    // D. Fetch the new Permissions from the database
                    var newPermissionsToAdd = await _context.Permissions
                        .Where(p => permissionIdsToAdd.Contains(p.Id))
                        .ToListAsync();

                    // E. Check for missing (non-existent) Permission IDs
                    var foundNewIds = newPermissionsToAdd.Select(p => p.Id).ToList();
                    var missingIds = permissionIdsToAdd.Except(foundNewIds).ToList();

                    if (missingIds.Any())
                    {
                        // Throws a KeyNotFoundException, which we will map to 404 below
                        throw new KeyNotFoundException($"One or more new Permission IDs were not found: {string.Join(", ", missingIds)}");
                    }

                    // F. Apply Changes to the Role entity
                    foreach (var permissionToRemove in permissionsToRemove)
                    {
                        role.Permissions.Remove(permissionToRemove);
                    }

                    foreach (var permissionToAdd in newPermissionsToAdd)
                    {
                        role.Permissions.Add(permissionToAdd);
                    }

                    // 4. COMMIT
                    await _context.SaveChangesAsync();


                    const string RoleListCachePrefix = "roles:list:*";

                    // Call the new method
                    await _cacheService.DeleteByPrefixAsync(RoleListCachePrefix);

                });
            }
            // --- Specialized Error Handling (Mapping to Custom Exceptions) ---
            catch (KeyNotFoundException ex)
            {
                // Throws NotFoundException which your global handler converts to 404
                throw new NotFoundException(ex.Message);
            }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException postgresEx && postgresEx.SqlState == "23505")
            {
                // Throws ValidationException which your global handler converts to 400
                // (Or use throw new ConflictException(...) if you have one for 409)
                throw new ValidationException($"A Role with the name '{dto.NameEn}' already exists.");
            }
            catch (Exception ex)
            {
                // Catches any other unexpected errors (including other DbUpdateExceptions)
                // and throws InternalServerException which your global handler converts to 500
                // You can conditionally throw a specific InternalServerException here if needed.
                throw new InternalServerException($"An unexpected internal error occurred during role update, and the transaction was rolled back. Error: {ex.Message}");
            }

            // --- Success Response ---
            // Return the updated role (This is the only line that remains on the 'happy path')
            return await GetByIdAsync(id);
        }

        public async Task<List<UserRoleReadDto>> ListUserRoleAsync(int userId)
        {
            try
            {
                var userWithRole = await _context.UserMasters
                    .Include(u => u.Roles)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (userWithRole == null)
                    throw new NotFoundException($"User with ID {userId} not found.");

                return userWithRole.Roles.Select(role => new UserRoleReadDto
                {
                    UserId = userWithRole.Id,
                    RoleId = role.Id,
                }).ToList();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool>AssignUserMultiRoleAsync(UserRoleWriteMultiDto writeDto)
        {
            try
            {
                var userWithRole = _context.UserMasters.Include(r => r.Roles).FirstOrDefault(u => u.Id == writeDto.UserId);
                if (userWithRole == null)
                    throw new NotFoundException($"User with ID {writeDto.UserId} not found.");

                if (writeDto.ClearExisting)
                {
                    userWithRole.Roles.Clear();
                }

                var roles = await _context.Roles.Where(r => writeDto.RoleIdList.Contains(r.Id)).ToListAsync();

                var foundIds = roles.Select(r => r.Id).ToList();
                var missingIds = writeDto.RoleIdList.Except(foundIds).ToList();
                if (missingIds.Any())
                    throw new KeyNotFoundException($"Role IDs not found: {string.Join(", ", missingIds)}");

                foreach (var role in roles)
                {
                    if (!userWithRole.Roles.Contains(role))
                    {
                        userWithRole.Roles.Add(role);
                    }
                }
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
    }
}

