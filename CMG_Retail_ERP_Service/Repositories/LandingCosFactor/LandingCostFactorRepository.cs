
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.LandingCosFactor;
using CMG_Retail_ERP_Service.Repositories.LandingCosFactor.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;



namespace CMG_Retail_ERP_Service.Repositories.LandingCosFactor
{
    public class LandingCosFactorRepository : BaseRepository, ILandingCosFactorRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public LandingCosFactorRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, LandingCostFactorFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"landing_cost_factors:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "landing_cost_factors:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<LandingCostFactorReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, LandingCostFactorFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<LandingCostFactorReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.LandingCostFactors.AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.LcfCode).ToLower().Contains(val) || (x.LcfDescription).ToLower().Contains(val)
                    || (x.GlMappingCode).ToLower().Contains(val)
                    );
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }

                if (filter.TransportType != null)
                {
                    queryable = queryable.Where(x => x.TransportType == filter.TransportType);
                }

                if (filter.GoodsType != null)
                {
                    queryable = queryable.Where(x => x.GoodsType == filter.GoodsType);
                }

                if (filter.DeliveryTerms != null)
                {
                    queryable = queryable.Where(x => x.DeliveryTerms == filter.DeliveryTerms);
                }


                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<LandingCostFactorReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<LandingCostFactorReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<LandingCostFactorReadDto> GetByIdAsync(int id)
        {

            var entity = await _context.LandingCostFactors
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Landing Cost Factor with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var readDto = _mapper.Map<LandingCostFactorReadDto>(entity);



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }




        public async Task<LandingCostFactorReadDto> CreateAsync(LandingCostFactorWriteDto dto)
        {




            // Map DTO to entity
            var payload = _mapper.Map<Models.LandingCostFactor>(dto);


            await ExecuteInTransactionAsync(async () =>
            {
                // 1. STAGE: Add the new entity
                await _context.LandingCostFactors.AddAsync(payload);


                await _context.SaveChangesAsync();


                // Clear redis cache
                const string ListCachePrefix = "landing_cost_factors:list:*";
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


        private async Task ValidateUpdateDto(int id, LandingCostFactorUpdateDto dto)
        {




            //only update is provide status
            if (!dto.IsActive.HasValue)
            {
                var uom = await _context.LandingCostFactors
                        .FirstOrDefaultAsync(x => x.Id == id);

                if (uom != null)
                    dto.IsActive = uom.IsActive;
            }


        }

        public async Task<LandingCostFactorReadDto> UpdateAsync(int id, LandingCostFactorUpdateDto dto)
        {


            await ValidateUpdateDto(id, dto);



            await ExecuteInTransactionAsync(async () =>
            {
                // 1. Find the existing entity
                var payload = await _context.LandingCostFactors
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                {
                    // Throws a KeyNotFoundException, which we will map to 404 below
                    throw new KeyNotFoundException($"Cannot find Landing Cost Factor with Id {id}!");
                }

                // 2. Update scalar properties using AutoMapper
                _mapper.Map(dto, payload);

                // 3. COMMIT changes
                await _context.SaveChangesAsync();

                // 4. Clear redis Cache
                const string ListCachePrefix = "landing_cost_factors:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

            // --- Success Response ---
            // Return the updated Item Division
            return await GetByIdAsync(id);
        }


    }
}

