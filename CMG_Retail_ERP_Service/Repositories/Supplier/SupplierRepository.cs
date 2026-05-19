
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;



namespace CMG_Retail_ERP_Service.Repositories.Supplier
{
    public class SupplierRepository : BaseRepository, ISupplierRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public SupplierRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, SupplierFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"supplier_master:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "supplier_master:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<SupplierReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, SupplierFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<SupplierReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.SupplierMasters
                    .Include(x => x.Country)
                    .Include(x => x.PrimaryContract)
                    .Include(x => x.Currency)
                    .Include(x => x.StateProvince)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.SupplierCode).ToLower().Contains(val) || (x.SupplierNameEn).ToLower().Contains(val) || (x.SupplierNameKh).ToLower().Contains(val) );
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }

                if (filter.SupplierSource != null)
                {
                    queryable = queryable.Where(x => x.SupplierSource == filter.SupplierSource);
                }

                if (filter.SupplierType != null)
                {
                    queryable = queryable.Where(x => x.SupplierType == filter.SupplierType);
                }

                if (filter.IsLandingCostFactor != null)
                {
                    queryable = queryable.Where(x => x.IsLandingCostFactor == filter.IsLandingCostFactor);
                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<SupplierReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<SupplierReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<SupplierReadDto> GetByIdAsync(int id)
        {

            var entity = await _context.SupplierMasters
                .Include(x => x.Country)
                .Include(x => x.PrimaryContract)
                .Include(x => x.Currency)
                .Include(x => x.StateProvince)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Supplier with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var readDto = _mapper.Map<SupplierReadDto>(entity);



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(SupplierWriteDto dto)
        {

            if (!await _context.CountryMasters.AnyAsync(x => x.Id == dto.CountryId))
                throw new NotFoundException($"Country with ID {dto.CountryId} not found.");

            if (!await _context.StateProvinceMasters.AnyAsync(x => x.Id == dto.StateProvinceId))
                throw new NotFoundException($"City with ID {dto.StateProvinceId} not found.");

            if (!await _context.CurrencyMasters.AnyAsync(x => x.Id == dto.CurrencyId))
                throw new NotFoundException($"Currency with ID {dto.CurrencyId} not found.");

        }


        public async Task<SupplierReadDto> CreateAsync(SupplierWriteDto dto)
        {

            await ValidateCreateDto(dto);



            // Map DTO to entity
            var payload = _mapper.Map<Models.SupplierMaster>(dto);


            await ExecuteInTransactionAsync(async () =>
            {
                // 1. STAGE: Add the new entity
                await _context.SupplierMasters.AddAsync(payload);


                await _context.SaveChangesAsync();


                // Clear redis cache
                const string ListCachePrefix = "supplier_master:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);





            });


            // 4. Return the created user
            if (payload == null)
            {
                throw new InternalServerException("Internal error: object was not created after commit.");

            }




            // Return the created
            return await GetByIdAsync(payload.Id);
        }


        private async Task ValidateUpdateDto(int id, SupplierUpdateDto dto)
        {

            if (!await _context.CountryMasters.AnyAsync(x => x.Id == dto.CountryId))
                throw new NotFoundException($"Country with ID {dto.CountryId} not found.");

            if (!await _context.StateProvinceMasters.AnyAsync(x => x.Id == dto.StateProvinceId))
                throw new NotFoundException($"City with ID {dto.StateProvinceId} not found.");


            if (!await _context.CurrencyMasters.AnyAsync(x => x.Id == dto.CurrencyId))
                throw new NotFoundException($"Curreny with ID {dto.CurrencyId} not found.");

            //only update is provide status
            if (!dto.IsActive.HasValue)
            {
                var isActive = await _context.SupplierMasters
                        .FirstOrDefaultAsync(x => x.Id == id);

                if (isActive != null)
                    dto.IsActive = isActive.IsActive;
            }


        }

        public async Task<SupplierReadDto> UpdateAsync(int id, SupplierUpdateDto dto)
        {


            await ValidateUpdateDto(id, dto);


            await ExecuteInTransactionAsync(async () =>
            {
                // 1. Find the existing entity
                var payload = await _context.SupplierMasters
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                {
                    // Throws a KeyNotFoundException, which we will map to 404 below
                    throw new KeyNotFoundException($"Cannot find Supplier with Id {id}!");
                }

                // 2. Update scalar properties using AutoMapper
                _mapper.Map(dto, payload);

                // 3. COMMIT changes
                await _context.SaveChangesAsync();

                // 4. Clear redis Cache
                const string ListCachePrefix = "supplier_master:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

            // --- Success Response ---
            // Return the updated Item Division
            return await GetByIdAsync(id);
        }


    }
}

