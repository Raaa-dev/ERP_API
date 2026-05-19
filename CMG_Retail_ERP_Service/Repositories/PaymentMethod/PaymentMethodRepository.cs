
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.PaymentMethod;
using CMG_Retail_ERP_Service.Repositories.PaymentMethod.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;



namespace CMG_Retail_ERP_Service.Repositories.UOM
{
    public class PaymentMethodRepository : BaseRepository, IPaymentMethodRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public PaymentMethodRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, PaymentMethodFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"payment_method_master:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "payment_method_master:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<PaymentMethodReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PaymentMethodFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<PaymentMethodReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.PaymentMethodMasters
                    .Include(x => x.Currency)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.PaymentMethodCode).ToLower().Contains(val) || (x.PaymentMethodDescription).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    //queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }


                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                     .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<PaymentMethodReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<PaymentMethodReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<PaymentMethodReadDto> GetByIdAsync(int id)
        {

            var entity = await _context.PaymentMethodMasters
                .Include(x => x.Currency)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Payment Method with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var readDto = _mapper.Map<PaymentMethodReadDto>(entity);



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
       


        public async Task<PaymentMethodReadDto> CreateAsync(PaymentMethodWriteDto dto)
        {



            // Map DTO to entity
            var payload = _mapper.Map<Models.PaymentMethodMaster>(dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1. STAGE: Add the new entity
                await _context.PaymentMethodMasters.AddAsync(payload);


                await _context.SaveChangesAsync();


                // Clear redis cache
                const string ListCachePrefix = "payment_method_master:list:*";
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


        private async Task ValidateUpdateDto(int id, PaymentMethodUpdateDto dto)
        {




            //only update is provide status
            //if (!dto.IsActive.HasValue)
            //{
            //    var uom = await _context.TaxMasters
            //            .FirstOrDefaultAsync(x => x.Id == id);

            //    if (uom != null)
            //        dto.IsActive = uom.IsActive;
            //}


        }

        public async Task<PaymentMethodReadDto> UpdateAsync(int id, PaymentMethodUpdateDto dto)
        {


            await ValidateUpdateDto(id, dto);



            await ExecuteInTransactionAsync(async () =>
            {
                // 1. Find the existing entity
                var payload = await _context.PaymentMethodMasters
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                {
                    // Throws a KeyNotFoundException, which we will map to 404 below
                    throw new KeyNotFoundException($"Cannot find Data with Id {id}!");
                }

                // 2. Update scalar properties using AutoMapper
                _mapper.Map(dto, payload);

                // 3. COMMIT changes
                await _context.SaveChangesAsync();

                // 4. Clear redis Cache
                const string ListCachePrefix = "payment_method_master:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

            // --- Success Response ---
            // Return the updated Item Division
            return await GetByIdAsync(id);
        }


    }
}

