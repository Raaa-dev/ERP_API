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
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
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
using CMG_Retail_ERP_Service.Repositories.Role;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Vml.Office;
using CMG_Retail_ERP_Service.Services.Redis;


namespace CMG_Retail_ERP_Service.Repositories.ItemDivision
{
    public class ItemDivisionRepository : BaseRepository, IItemDivisionRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public ItemDivisionRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, ItemDivisionFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"item_divisions:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "item_divisions:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<ItemDivisionReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ItemDivisionFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<ItemDivisionReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.ItemDivisions.Include(x => x.Company).AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.DivisionCode).ToLower().Contains(val) || (x.DivisionDescription).ToLower().Contains(val));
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
                var result = _mapper.Map<IEnumerable<ItemDivisionReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<ItemDivisionReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<ItemDivisionReadDto> GetByIdAsync(int id)
        {
            // 1. Fetch the Entity once, including all related entities (Users and Permissions)
            var entity = await _context.ItemDivisions
                .Include(x => x.Company)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Division with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var readDto = _mapper.Map<ItemDivisionReadDto>(entity);

           

            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateItemDivisionDto(ItemDivisionWriteDto dto)
        {
            
           

            // 2. Check if the Company ID exists (Async database call)
            var company = await _context.CompanyMasters.FirstOrDefaultAsync(x => x.Id == dto.CompanyId);

            if (company == null)
            {
                throw new NotFoundException($"Company with ID {dto.CompanyId} not found.");
            }

            
        }


        public async Task<ItemDivisionReadDto> CreateAsync(ItemDivisionWriteDto dto)
            {

            await ValidateItemDivisionDto(dto);



            // Map DTO to entity
            var payload = _mapper.Map<Models.ItemDivision>(dto);


            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    // 1. STAGE: Add the new entity
                    await _context.ItemDivisions.AddAsync(payload);


                    await _context.SaveChangesAsync();


                    const string ListCachePrefix = "item_divisions:list:*";

                    // Call the new method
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
                        const string codeUniqueConstraint = "item_divisions_unique";

                        if (postgresEx.ConstraintName == codeUniqueConstraint)
                        {
                            // ✅ Confirmation: The error came from the DepartmentCode field.
                            throw new ValidationException($"Division with Code {dto.DivisionCode}' already exists.");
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
                throw new InternalServerException("Internal error: Division object was not created after commit.");

            }




            // Return the created
            return await GetByIdAsync(payload.Id);
        }


        private async Task ValidateItemDivisionUpdateDto(int id, ItemDivisionUpdateDto dto)
        {
           

            // Now, the async calls work because the method is 'async Task'
            // 2. Check if the Company ID exists
            var company = await _context.CompanyMasters.FirstOrDefaultAsync(x => x.Id == dto.CompanyId);
            if (company == null)
            {
                throw new NotFoundException($"Company with ID {dto.CompanyId} not found.");
            }

           
            if (!dto.IsActive.HasValue)
            {
                var itemDivision = await _context.ItemDivisions
                        .FirstOrDefaultAsync(x => x.Id == id);

                if(itemDivision != null)
                    dto.IsActive = itemDivision.IsActive;
            }

           
        }

        public async Task<ItemDivisionReadDto> UpdateAsync(int id, ItemDivisionUpdateDto dto)
        {
            
            
            await ValidateItemDivisionUpdateDto(id, dto);



            // --- Update Logic and Transaction ---
            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    // 1. Find the existing ItemDivision entity
                    var itemDivision = await _context.ItemDivisions
                        .FirstOrDefaultAsync(x => x.Id == id);

                    if (itemDivision == null)
                    {
                        // Throws a KeyNotFoundException, which we will map to 404 below
                        throw new KeyNotFoundException($"Cannot find Item Division with Id {id}!");
                    }

                    // 2. Update scalar properties using AutoMapper
                    _mapper.Map(dto, itemDivision);

                    // 3. COMMIT changes
                    await _context.SaveChangesAsync();

                    // 4. Invalidate Cache
                    const string DivisionListCachePrefix = "item_divisions:list:*";
                    await _cacheService.DeleteByPrefixAsync(DivisionListCachePrefix);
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
                        const string codeUniqueConstraint = "item_divisions_unique";

                        if (postgresEx.ConstraintName == codeUniqueConstraint)
                        {
                            // ✅ Confirmation: The error came from the DepartmentCode field.
                            throw new ValidationException($"Division with Code {dto.DivisionCode}' already exists.");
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
            catch (Exception ex)
            {
                // Catches any other unexpected errors 
                throw new InternalServerException($"An unexpected internal error occurred during Item Division update, and the transaction was rolled back. Error: {ex.Message}");
            }

            // --- Success Response ---
            // Return the updated Item Division
            return await GetByIdAsync(id);
        }


    }
}

