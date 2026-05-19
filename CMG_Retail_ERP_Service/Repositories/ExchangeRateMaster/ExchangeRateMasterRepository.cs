using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ExchangeRateMaster.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Services.Redis;

namespace CMG_Retail_ERP_Service.Repositories.ExchangeRateMaster
{
    public class ExchangeRateMasterRepository : BaseRepository,  IExchangeRateMasterRepository
    {

        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public ExchangeRateMasterRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, ExchangeRateMasterFilterDto filter)
        {
            var input = $"exchangeRates:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "exchangeRates:list:" + Convert.ToHexString(hashBytes);


        }
        public async Task<PagedResponse<IEnumerable<ExchangeRateMasterReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            ExchangeRateMasterFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<ExchangeRateMasterReadDto>>>(cacheKey);
            if (cachedResponse != null)
                return cachedResponse;

            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
            var queryable = _context.ExchangeRateMasters
                .Include(x => x.FromCurrency)
                .Include(x => x.ToCurrency)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .AsQueryable();

            // --- Global Search ---
            if (!string.IsNullOrEmpty(search))
            {
                var val = search.ToLower();
                queryable = queryable.Where(x =>
                    x.FromCurrency.CurrencyCode.ToLower().Contains(val) ||
                    x.FromCurrency.CurrencyDescription.ToLower().Contains(val) ||
                    x.ToCurrency.CurrencyCode.ToLower().Contains(val) ||
                    x.ToCurrency.CurrencyDescription.ToLower().Contains(val));
            }

            // --- Individual Filters ---
            if (!string.IsNullOrEmpty(filter.CurrencyCode))
            {
                var val = filter.CurrencyCode.ToLower();
                queryable = queryable.Where(x =>
                    x.FromCurrency.CurrencyCode.ToLower().Contains(val) ||
                    x.ToCurrency.CurrencyCode.ToLower().Contains(val));
            }

            if (!string.IsNullOrEmpty(filter.CurrencyDescription))
            {
                var val = filter.CurrencyDescription.ToLower();
                queryable = queryable.Where(x =>
                    x.FromCurrency.CurrencyDescription.ToLower().Contains(val) ||
                    x.ToCurrency.CurrencyDescription.ToLower().Contains(val));
            }

            if (filter.EffectiveDate.HasValue)
                queryable = queryable.Where(x => x.EffectiveDate == filter.EffectiveDate.Value);

            if (filter.IsActive != null)
                queryable = queryable.Where(x => x.IsActive == filter.IsActive);

            var totalRecord = await queryable.CountAsync();

            var resultList = await queryable
                 .OrderByDescending(x => x.Id)
                .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                .Take(pageFilter.PageSize)
                .AsSplitQuery()
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<ExchangeRateMasterReadDto>>(resultList);

            var pagedResponse = PaginationHelper.CreatePagedResponse(
                result, pageFilter, totalRecord, _uriRepository, route ?? "");

            await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

            return pagedResponse;
        }


        public async Task<ExchangeRateMasterReadDto> GetByIdAsync(int id)
        {
            var entity = await _context.ExchangeRateMasters
                .Include(x => x.FromCurrency)
                .Include(x => x.ToCurrency)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new NotFoundException($"Exchange Rate with ID {id} not found.");

            return _mapper.Map<ExchangeRateMasterReadDto>(entity);
        }



        public async Task<ExchangeRateMasterReadDto> CreateAsync(ExchangeRateMasterWriteDto dto)
        {
            // ------------------- VALIDATIONS -------------------    
            if (dto.FromCurrencyId <= 0)
                throw new ValidationException("From Currency is required and must be greater than 0.");

            if (dto.ToCurrencyId <= 0)
                throw new ValidationException("To Currency is required and must be greater than 0.");

            if (dto.ExchangeRateValue <= 0)
                throw new ValidationException("Exchange Rate Value must be greater than 0.");

            if (dto.EffectiveDate == default)
                throw new ValidationException("Effective Date is required.");

            if (dto.FromCurrencyId == dto.ToCurrencyId)
                throw new ValidationException("From and To currencies cannot be the same.");

            // ------------------- CHECK EXISTING -------------------    
            var exists = await _context.ExchangeRateMasters.FirstOrDefaultAsync(x =>
                x.FromCurrencyId == dto.FromCurrencyId &&
                x.ToCurrencyId == dto.ToCurrencyId &&
                x.EffectiveDate == dto.EffectiveDate);

            if (exists != null)
                throw new ConflictException("Exchange rate for these currencies on this date already exists.");

            // ------------------- MAP DTO → ENTITY -------------------    
            var payload = _mapper.Map<Models.ExchangeRateMaster>(dto);

            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    await _context.ExchangeRateMasters.AddAsync(payload);
                    await _context.SaveChangesAsync();

                    // Clear cache
                    const string ListCachePrefix = "exchangeRates:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
                });
            }
            catch (NotFoundException ex)
            {
                throw new NotFoundException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new InternalServerException(
                    $"Unexpected internal error during exchange rate creation. Transaction was rolled back. {ex.Message}");
            }

            if (payload == null)
                throw new InternalServerException("Internal error: exchange rate was not created after commit.");

            // ------------------- RETURN CREATED -------------------
            return await GetByIdAsync(payload.Id);
        }

        public async Task<ExchangeRateMasterReadDto> UpdateAsync(int id, ExchangeRateMasterUpdateDto dto)
        {
            if (dto.FromCurrencyId <= 0)
                throw new ValidationException("From Currency is required!");

            if (dto.ToCurrencyId <= 0)
                throw new ValidationException("To Currency is required!");

            if (dto.ExchangeRateValue <= 0)
                throw new ValidationException("Exchange rate must be greater than zero!");

            if (dto.EffectiveDate == default)
                throw new ValidationException("Effective Date is required!");

            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    var entity = await _context.ExchangeRateMasters.FirstOrDefaultAsync(x => x.Id == id);
                    if (entity == null)
                        throw new ConflictException($"Exchange rate id {id} is not found!");

                    _mapper.Map(dto, entity);
                    
                    await _context.SaveChangesAsync();

                    const string ListCachePrefix = "exchangeRates:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
                });
            }
            catch (NotFoundException ex)
            {
                throw new NotFoundException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new InternalServerException(
                    $"An unexpected internal error occurred during update, and the transaction was rolled back. {ex.Message}"
                );
            }

            return await GetByIdAsync(id);
        }

    }
}
