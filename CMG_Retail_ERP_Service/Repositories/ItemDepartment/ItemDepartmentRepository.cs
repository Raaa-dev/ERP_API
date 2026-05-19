
using System.Text;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Text.Json; // 👈 Needed for JsonSerializer
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto;
using CMG_Retail_ERP_Service.Services.Redis;



namespace CMG_Retail_ERP_Service.Repositories.ItemDepartment
{
    public class ItemDepartmentRepository : BaseRepository, IItemDepartmentRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public ItemDepartmentRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, ItemDepartmentFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"item_departments:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "item_departments:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<ItemDepartmentReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ItemDepartmentFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<ItemDepartmentReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.ItemDepartments.Include(x => x.ItemDivision).AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.DepartmentCode).ToLower().Contains(val) || (x.DepartmentDescription).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }


                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<ItemDepartmentReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<ItemDepartmentReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<ItemDepartmentReadDto> GetByIdAsync(int id)
        {

            var entity = await _context.ItemDepartments
                .Include(x => x.ItemDivision)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Department with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var readDto = _mapper.Map<ItemDepartmentReadDto>(entity);



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateItemDepartmentDto(ItemDepartmentWriteDto dto)
        {
            // Mandatory Input Checks

            var division = await _context.ItemDivisions.FirstOrDefaultAsync(x => x.Id == dto.ItemDivisionId);

            if (division == null)
            {
                throw new NotFoundException($"Division with ID {dto.ItemDivisionId} not found.");
            }

            
        }


        public async Task<ItemDepartmentReadDto> CreateAsync(ItemDepartmentWriteDto dto)
        {

            await ValidateItemDepartmentDto(dto);



            // Map DTO to entity
            var payload = _mapper.Map<Models.ItemDepartment>(dto);


            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    // 1. STAGE: Add the new entity
                    await _context.ItemDepartments.AddAsync(payload);


                    await _context.SaveChangesAsync();


                    // Clear redis cache
                    const string ListCachePrefix = "item_departments:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCachePrefix);


                });


            }
            catch (KeyNotFoundException ex)
            {
                // Handles the error thrown inside the transaction for missing Permission IDs

                throw new NotFoundException(ex.Message);

            }
            catch (DbUpdateException ex)
            {
                // Check for the Npgsql exception type
                if (ex.InnerException is Npgsql.PostgresException postgresEx)
                {
                    // 1. Handle Unique Violation (Code 23505)
                    if (postgresEx.SqlState == "23505")
                    {
                        // The name of the unique index or constraint defined in your database schema
                        const string DepartmentCodeUniqueConstraint = "item_departments_unique";

                        if (postgresEx.ConstraintName == DepartmentCodeUniqueConstraint)
                        {
                            // ✅ Confirmation: The error came from the DepartmentCode field.
                            throw new ValidationException($"A Department code '{dto.DepartmentCode}' already exists.");
                        }
                        else
                        {
                            // 🛑 Fallback: The violation came from a different unique field (e.g., ID, or a combined unique index)
                            throw new ValidationException($"A unique record already exists in the system.");
                        }
                    }


                    // 2. Handle Check Violation (Code 23514)
                    else if (postgresEx.SqlState == "23514")
                    {
                        // The constraint name is available in postgresEx.ConstraintName
                        // The violation details are in postgresEx.Detail

                        // Example: Check if the salary constraint was violated
                        if (postgresEx.ConstraintName == "department_code_length_check")
                        {
                            throw new ValidationException("Department code allows only two character.");
                        }else if (postgresEx.ConstraintName == "department_code_trim_check")
                        {
                            throw new ValidationException("Department code cannot contain spaces.");
                        }
                        
                        throw new ValidationException("Data entered violates a required rule.");


                    }
                    else
                    {
                        // Add the SQL State and Constraint Name to the message for easier debugging/logging
                        var debugMessage = $"Unhandled PostgreSQL error. SQLState: {postgresEx.SqlState}, Constraint: {postgresEx.ConstraintName}, Detail: {postgresEx.Detail}";

                        // Throw a generic Internal Server Error to the user
                        throw new InternalServerException("An unexpected database integrity error occurred. Please contact support.", new Exception(debugMessage));
                    }


                }

                // Default catch for any other DbUpdateException (e.g., connection issues, other integrity errors)
                throw new InternalServerException("An unexpected database error occurred, and the transaction was rolled back.");
            }
            catch (Exception)
            {
                throw new InternalServerException("An unexpected internal error occurred during creation, and the transaction was rolled back.");


            }

            // 4. Return the created user
            if (payload == null)
            {
                throw new InternalServerException("Internal error: object was not created after commit.");

            }




            // Return the created
            return await GetByIdAsync(payload.Id);
        }


        private async Task ValidateItemDepartmentUpdateDto(int id, ItemDepartmentUpdateDto dto)
        {
           

            // Now, the async calls work because the method is 'async Task'
            // 2. Check if the Company ID exists
            var division = await _context.ItemDivisions.FirstOrDefaultAsync(x => x.Id == dto.ItemDivisionId);
            if (division == null)
            {
                throw new NotFoundException($"Division with ID {dto.ItemDivisionId} not found.");
            }

            
            if (!dto.IsActive.HasValue)
            {
                var itemDepartment = await _context.ItemDepartments
                        .FirstOrDefaultAsync(x => x.Id == id);

                if (itemDepartment != null)
                    dto.IsActive = itemDepartment.IsActive;
            }

           
        }

        public async Task<ItemDepartmentReadDto> UpdateAsync(int id, ItemDepartmentUpdateDto dto)
        {


            await ValidateItemDepartmentUpdateDto(id, dto);



            // --- Update Logic and Transaction ---
            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    // 1. Find the existing entity
                    var itemDepartment = await _context.ItemDepartments
                        .FirstOrDefaultAsync(x => x.Id == id);

                    if (itemDepartment == null)
                    {
                        // Throws a KeyNotFoundException, which we will map to 404 below
                        throw new KeyNotFoundException($"Cannot find Item Department with Id {id}!");
                    }

                    // 2. Update scalar properties using AutoMapper
                    _mapper.Map(dto, itemDepartment);

                    // 3. COMMIT changes
                    await _context.SaveChangesAsync();

                    // 4. Clear redis Cache
                    const string ListCachePrefix = "item_departments:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
                });
            }
            // --- Specialized Error Handling (Mapping to Custom Exceptions) ---
            catch (KeyNotFoundException ex)
            {
                // Throws NotFoundException which your global handler converts to 404
                throw new NotFoundException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                // Check for the Npgsql exception type
                if (ex.InnerException is Npgsql.PostgresException postgresEx)
                {
                    // 1. Handle Unique Violation (Code 23505)
                    if (postgresEx.SqlState == "23505")
                    {
                        // The name of the unique index or constraint defined in your database schema
                        const string DepartmentCodeUniqueConstraint = "item_departments_unique";

                        if (postgresEx.ConstraintName == DepartmentCodeUniqueConstraint)
                        {
                            // ✅ Confirmation: The error came from the DepartmentCode field.
                            throw new ValidationException($"A Department code '{dto.DepartmentCode}' already exists.");
                        }
                        else
                        {
                            // 🛑 Fallback: The violation came from a different unique field (e.g., ID, or a combined unique index)
                            throw new ValidationException($"A unique record already exists in the system.");
                        }
                    }


                    // 2. Handle Check Violation (Code 23514)
                    else if (postgresEx.SqlState == "23514")
                    {
                        // The constraint name is available in postgresEx.ConstraintName
                        // The violation details are in postgresEx.Detail

                        // Example: Check if the salary constraint was violated
                        if (postgresEx.ConstraintName == "department_code_length_check")
                        {
                            throw new ValidationException("Department code allows only two character.");
                        }
                        
                        throw new ValidationException("Data entered violates a required rule.");


                    }
                    else
                    {
                        // Add the SQL State and Constraint Name to the message for easier debugging/logging
                        var debugMessage = $"Unhandled PostgreSQL error. SQLState: {postgresEx.SqlState}, Constraint: {postgresEx.ConstraintName}, Detail: {postgresEx.Detail}";

                        // Throw a generic Internal Server Error to the user
                        throw new InternalServerException("An unexpected database integrity error occurred. Please contact support.", new Exception(debugMessage));
                    }


                }

                // Default catch for any other DbUpdateException (e.g., connection issues, other integrity errors)
                throw new InternalServerException("An unexpected database error occurred, and the transaction was rolled back.");
            }
            catch (Exception)
            {
                throw new InternalServerException("An unexpected internal error occurred during creation, and the transaction was rolled back.");


            }

            // --- Success Response ---
            // Return the updated Item Division
            return await GetByIdAsync(id);
        }


    }
}

