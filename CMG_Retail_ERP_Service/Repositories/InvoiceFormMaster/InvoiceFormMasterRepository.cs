using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.InvoiceFormMaster.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.InvoiceFormMaster
{
    public class InvoiceFormMasterRepository : BaseRepository, IInvoiceFormMasterRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override DbContext Context => _context;

        public InvoiceFormMasterRepository(
            RetailErpContext context,
            IMapper mapper,
            IConfiguration config,
            IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository,
            IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
        }

        private string CreateCacheKey(string? search, PaginationFilter pageFilter, InvoiceFormMasterFilterDto filter)
        {
            var input = $"invoiceForms:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "invoiceForms:list:" + Convert.ToHexString(hashBytes);
        }

        public async Task<PagedResponse<IEnumerable<InvoiceFormMasterReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            InvoiceFormMasterFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);
            var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<InvoiceFormMasterReadDto>>>(cacheKey);
            if (cachedResponse != null) return cachedResponse;

            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
            var queryable = _context.InvoiceFormMasters
                .Include(x => x.Store)
                .Include(x => x.Company)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .AsQueryable();

            // --- Global Search ---
            if (!string.IsNullOrEmpty(search))
            {
                var val = search.ToLower();
                queryable = queryable.Where(x =>
                    x.FormId.ToLower().Contains(val) ||
                    x.TaxableCustomerPrefix.ToLower().Contains(val) ||
                    x.NonTaxableCustomerPrefix.ToLower().Contains(val) ||
                    x.CreditNotePrefix.ToLower().Contains(val) ||
                    x.DebitNotePrefix.ToLower().Contains(val));
            }

            // --- Individual Filters ---
            if (filter.CompanyId.HasValue)
                queryable = queryable.Where(x => x.CompanyId == filter.CompanyId.Value);

            if (filter.StoreId.HasValue)
                queryable = queryable.Where(x => x.StoreId == filter.StoreId.Value);

            if (filter.EffectiveDate.HasValue)
                queryable = queryable.Where(x => x.EffectiveDate == filter.EffectiveDate.Value);

            if (filter.IsActive.HasValue)
                queryable = queryable.Where(x => x.IsActive == filter.IsActive.Value);

            var totalRecord = await queryable.CountAsync();
            var list = await queryable
                 .OrderByDescending(x => x.Id)
                .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                .Take(pageFilter.PageSize)
                .AsSplitQuery()
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<InvoiceFormMasterReadDto>>(list);
            var pagedResponse = PaginationHelper.CreatePagedResponse(result, pageFilter, totalRecord, _uriRepository, route ?? "");

            await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));
            return pagedResponse;
        }

        public async Task<InvoiceFormMasterReadDto> GetByIdAsync(int id)
        {
            var entity = await _context.InvoiceFormMasters
                .Include(x => x.Store)
                .Include(x => x.Company)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new NotFoundException($"Invoice Form with ID {id} not found.");

            return _mapper.Map<InvoiceFormMasterReadDto>(entity);
        }

        public async Task<InvoiceFormMasterReadDto> CreateAsync(InvoiceFormMasterWriteDto dto)
        {

            if (dto.StoreId <= 0)
                throw new ValidationException("StoreId is required.");

            if (dto.CompanyId <= 0)
                throw new ValidationException("CompanyId is required.");

            if (dto.EffectiveDate == default)
                throw new ValidationException("EffectiveDate is required.");

            // ------------------ Get Store Code ------------------
            var store = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.StoreId);
            if (store == null)
                throw new ValidationException($"Store with ID {dto.StoreId} not found.");

            //string storeCode = store.StoreCode;

            // ------------------ Generate FormId ------------------
            //var lastForm = await _context.InvoiceFormMasters
            //    .Where(x => x.StoreId == dto.StoreId)
            //    .OrderByDescending(x => x.Id)
            //    .FirstOrDefaultAsync();

            //int nextSequence = 1;
            //if (lastForm != null && lastForm.FormId.Length >= 3)
            //{
            //    var seqStr = lastForm.FormId[^3..]; 
            //    if (int.TryParse(seqStr, out var seq))
            //        nextSequence = seq + 1;
            //}

            //string formId = $"{storeCode}{nextSequence:000}"; // e.g., ASOT001

            //var exists = await _context.InvoiceFormMasters
            //    .FirstOrDefaultAsync(x => x.FormId == formId && x.StoreId == dto.StoreId 
            //    && x.CompanyId == dto.CompanyId 
            //    && x.EffectiveDate == dto.EffectiveDate);

            //if (exists != null)
            //    throw new ConflictException("Invoice form with the same details already exists.");

            var payload = _mapper.Map<Models.InvoiceFormMaster>(dto);
            //payload.FormId = formId;

            await ExecuteInTransactionAsync(async () =>
            {
                await _context.InvoiceFormMasters.AddAsync(payload);
                await _context.SaveChangesAsync();
                // Clear cache
                const string ListCachePrefix = "invoiceForms:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

            return await GetByIdAsync(payload.Id);
        }
    }
}
