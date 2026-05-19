using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.Currency
{
    public class CurrencyRepository: BaseRepository,ICurrencyRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public CurrencyRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }
        private string CreateCacheKey(string search, PaginationFilter pageFilter, CurrencyFilterDto filter)
        {
            var input = $"currencies:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "currencies:list:" + Convert.ToHexString(hashBytes);
        }

        public async Task<PagedResponse<IEnumerable<CurrencyReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, CurrencyFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<CurrencyReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    return cachedResponse;
                }

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.CurrencyMasters.Include(x => x.CreatedByUser).AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => x.Id.ToString().Contains(val) || (x.CurrencyCode).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }
                if (!string.IsNullOrEmpty(filter.CurrencyCode))
                {
                    queryable = queryable.Where(c => c.CurrencyCode.Contains(filter.CurrencyCode));
                }
                if (!string.IsNullOrEmpty(filter.CurrencyDescription))
                {
                    queryable = queryable.Where(c => c.CurrencyDescription.Contains(filter.CurrencyDescription));
                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                     .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<CurrencyReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<CurrencyReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");


                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<CurrencyReadDto> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _context.CurrencyMasters
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (entity == null)
                {
                    throw new NotFoundException($"Currency with ID {id} not found.");
                }

                var readDto = _mapper.Map<CurrencyReadDto>(entity);
                return readDto;
            }
            catch (NotFoundException ex)
            {
                throw new NotFoundException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public async Task<CurrencyReadDto> CreateAsync(CurrencyWriteDto dto)
        {
            if (string.IsNullOrEmpty(dto.CurrencyCode))
                throw new ValidationException($"Currency code is required!");

            if (string.IsNullOrEmpty(dto.CurrencyDescription))
                throw new ValidationException($"Currency description is required!");

            if (string.IsNullOrEmpty(dto.CurrencySymbol))
                throw new ValidationException($"Currency symbol is required!");

            if (dto.IsBaseCurrency == null)
                throw new ValidationException($"Base currency is required!");

            var currency = await _context.CurrencyMasters.FirstOrDefaultAsync(c => c.CurrencyCode == dto.CurrencyCode);
            if (currency != null)
                throw new ConflictException($"Currency code {dto.CurrencyCode} is already exist!");

            var payload = _mapper.Map<Models.CurrencyMaster>(dto);


            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    await _context.CurrencyMasters.AddAsync(payload);


                    await _context.SaveChangesAsync();


                    // Clear redis cache
                    const string ListCachePrefix = "currencies:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCachePrefix);


                });


            }
            catch (NotFoundException ex)
            {
                throw new NotFoundException(ex.Message);
            }

            catch (Exception ex)
            {
                throw new InternalServerException($"An unexpected internal error occurred during creation, and the transaction was rolled back. {ex.Message}");
            }

            // 4. Return the created currency
            if (payload == null)
            {
                throw new InternalServerException("Internal error: object was not created after commit.");

            }

            // Return the created
            return await GetByIdAsync(payload.Id);
        }
        public async Task<CurrencyReadDto> UpdateAsync(int id, CurrencyUpdateDto dto)
        {
           
            if (string.IsNullOrEmpty(dto.CurrencyDescription))
                throw new ValidationException($"Currency description is required!");

            if (string.IsNullOrEmpty(dto.CurrencySymbol))
                throw new ValidationException($"Currency symbol is required!");

            if (dto.IsBaseCurrency == null)
                throw new ValidationException($"Base currency is required!");

            await ExecuteInTransactionAsync(async () =>
            {
                var currency = await _context.CurrencyMasters.FirstOrDefaultAsync(c => c.Id == id);
                if (currency == null)
                    throw new ConflictException($"Currency id {id} is not found!");

                if (currency.IsUsed == true)
                {
                    // Throws a KeyNotFoundException, which we will map to 404 below
                    throw new ValidationException($"This curreny master cannot be edited because it is already in use.");
                }

                currency.CurrencyDescription = dto.CurrencyDescription;
                currency.IsBaseCurrency = dto.IsBaseCurrency;
                currency.CurrencySymbol = dto.CurrencySymbol;
                currency.IsActive = dto.IsActive;

                _context.Entry(currency).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                // Clear redis cache
                const string ListCachePrefix = "currencies:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);


            });


            // Return the created
            return await GetByIdAsync(id);
        }
    }
}
