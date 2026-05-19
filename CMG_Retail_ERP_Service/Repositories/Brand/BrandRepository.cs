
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

using CMG_Retail_ERP_Service.Repositories.Brand;
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;
using CMG_Retail_ERP_Service.Services.Redis;



namespace CMG_Retail_ERP_Service.Repositories.Brand
{
    public class BrandRepository : BaseRepository, IBrandRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public BrandRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, BrandFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"brands:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "brands:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<BrandReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, BrandFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<BrandReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.BrandMasters.Include(x => x.Country).AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.BrandCode).ToLower().Contains(val) || (x.BrandDescription).ToLower().Contains(val));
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
                var result = _mapper.Map<IEnumerable<BrandReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<BrandReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<BrandReadDto> GetByIdAsync(int id)
        {

            var entity = await _context.BrandMasters
                .Include(x => x.Country)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Brand with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var readDto = _mapper.Map<BrandReadDto>(entity);



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(BrandWriteDto dto)
        {
            // Mandatory Input Checks

            var country = await _context.CountryMasters.FirstOrDefaultAsync(x => x.Id == dto.CountryId);

            if (country == null)
            {
                throw new NotFoundException($"Country with ID {dto.CountryId} not found.");
            }


        }


        public async Task<BrandReadDto> CreateAsync(BrandWriteDto dto)
        {

            await ValidateCreateDto(dto);



            // Map DTO to entity
            var payload = _mapper.Map<Models.BrandMaster>(dto);


            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    // 1. STAGE: Add the new entity
                    await _context.BrandMasters.AddAsync(payload);


                    await _context.SaveChangesAsync();


                    // Clear redis cache
                    const string ListCachePrefix = "brands:list:*";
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
                        throw new ValidationException($"A unique record already exists in the system.");

                    }


                    // 2. Handle Check Violation (Code 23514)
                    else if (postgresEx.SqlState == "23514")
                    {
                        // The constraint name is available in postgresEx.ConstraintName
                        // The violation details are in postgresEx.Detail


                        if (postgresEx.ConstraintName == "brand_code_trim_check")
                        {
                            throw new ValidationException("Brand code cannot contain spaces.");

                        }
                        else if (postgresEx.ConstraintName == "brand_des_trim_check")
                        {
                            throw new ValidationException("Brand description cannot contain spaces.");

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


        private async Task ValidateUpdateDto(int id, BrandUpdateDto dto)
        {


            var country = await _context.CountryMasters.FirstOrDefaultAsync(x => x.Id == dto.CountryId);

            if (country == null)
            {
                throw new NotFoundException($"Country with ID {dto.CountryId} not found.");
            }

            //only update is provide status
            if (!dto.IsActive.HasValue)
            {
                var brand = await _context.BrandMasters
                        .FirstOrDefaultAsync(x => x.Id == id);

                if (brand != null)
                    dto.IsActive = brand.IsActive;
            }


        }

        public async Task<BrandReadDto> UpdateAsync(int id, BrandUpdateDto dto)
        {


            await ValidateUpdateDto(id, dto);



            // --- Update Logic and Transaction ---
            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    // 1. Find the existing entity
                    var payload = await _context.BrandMasters
                        .FirstOrDefaultAsync(x => x.Id == id);

                    if (payload == null)
                    {
                        // Throws a KeyNotFoundException, which we will map to 404 below
                        throw new KeyNotFoundException($"Cannot find Brand with Id {id}!");
                    }

                    // 2. Update scalar properties using AutoMapper
                    _mapper.Map(dto, payload);

                    // 3. COMMIT changes
                    await _context.SaveChangesAsync();

                    // 4. Clear redis Cache
                    const string ListCachePrefix = "brands:list:*";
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
                        throw new ValidationException($"A unique record already exists in the system.");

                    }


                    // 2. Handle Check Violation (Code 23514)
                    else if (postgresEx.SqlState == "23514")
                    {
                        // The constraint name is available in postgresEx.ConstraintName
                        // The violation details are in postgresEx.Detail


                        if (postgresEx.ConstraintName == "brand_code_trim_check")
                        {
                            throw new ValidationException("Brand code cannot contain spaces.");

                        }
                        else if (postgresEx.ConstraintName == "brand_des_trim_check")
                        {
                            throw new ValidationException("Brand description cannot contain spaces.");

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

