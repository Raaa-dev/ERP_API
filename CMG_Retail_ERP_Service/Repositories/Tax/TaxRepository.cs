
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.Tax;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;



namespace CMG_Retail_ERP_Service.Repositories.Tax
{
    public class TaxRepository : BaseRepository, ITaxRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public TaxRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, TaxFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"tax_master:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "tax_master:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<TaxReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, TaxFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<TaxReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.TaxMasters.AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.TaxCode).ToLower().Contains(val) || (x.TaxDescription).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }

                if(filter.TaxType != null)
                {
                    queryable = queryable.Where(x => x.TaxType == filter.TaxType);
                }


                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<TaxReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<TaxReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<TaxReadDto> GetByIdAsync(int id)
        {

            var entity = await _context.TaxMasters
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Tax with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var readDto = _mapper.Map<TaxReadDto>(entity);



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(TaxWriteDto dto)
        {



        }


        public async Task<TaxReadDto> CreateAsync(TaxWriteDto dto)
        {

            await ValidateCreateDto(dto);



            // Map DTO to entity
            var payload = _mapper.Map<Models.TaxMaster>(dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1. STAGE: Add the new entity
                await _context.TaxMasters.AddAsync(payload);


                await _context.SaveChangesAsync();


                // Clear redis cache
                const string ListCachePrefix = "tax_master:list:*";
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


        private async Task ValidateUpdateDto(int id, TaxUpdateDto dto)
        {



            //only update is provide status
            if (!dto.IsActive.HasValue)
            {
                var uom = await _context.TaxMasters
                        .FirstOrDefaultAsync(x => x.Id == id);

                if (uom != null)
                    dto.IsActive = uom.IsActive;
            }


        }

        public async Task<TaxReadDto> UpdateAsync(int id, TaxUpdateDto dto)
        {


            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1. Find the existing entity
                var payload = await _context.TaxMasters
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                {
                    // Throws a KeyNotFoundException, which we will map to 404 below
                    throw new KeyNotFoundException($"Cannot find UOM with Id {id}!");
                }

                if (payload.IsUsed == true)
                {
                    // Throws a KeyNotFoundException, which we will map to 404 below
                    throw new ValidationException($"This tax master cannot be edited because it is already in use.");
                }

                // 2. Update scalar properties using AutoMapper
                _mapper.Map(dto, payload);

                // 3. COMMIT changes
                await _context.SaveChangesAsync();

                // 4. Clear redis Cache
                const string ListCachePrefix = "tax_master:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

          

            // --- Success Response ---
            // Return the updated Item Division
            return await GetByIdAsync(id);
        }


    }
}

