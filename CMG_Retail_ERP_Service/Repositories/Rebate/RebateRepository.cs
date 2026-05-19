using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ImportLog.Dto;
using CMG_Retail_ERP_Service.Repositories.Rebate.Dto;
using CMG_Retail_ERP_Service.Repositories.RebateUpload.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CMG_Retail_ERP_Service.Repositories.Rebate
{
    public class RebateRepository : BaseRepository, IRebateRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ICurrentUserService _currentUserService;

        protected override DbContext Context => _context;

        public RebateRepository(
            RetailErpContext context,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository,
            IRedisCacheService cacheService,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _currentUserService = currentUserService;
        }

        private string CreateCacheKey(string? search, PaginationFilter pageFilter, RebateFilterDto filter)
        {
            var input =
                $"rebate:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "rebate:list:" + Convert.ToHexString(hash);
        }


        public async Task<PagedResponse<IEnumerable<RebateReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            RebateFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse =
                    await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<RebateReadDto>>>(
                        cacheKey);

                if (cachedResponse != null)
                    return cachedResponse;

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

                var queryable = RelationalQueryableExtensions
                    .AsSplitQuery(_context.SupplierRebates) // Recommended for heavy includes
                    .Include(x => x.ImportLog)
                    .Include(x => x.Company)
                    .Include(x => x.Customer)
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.Store)
                    .Include(x => x.Division)
                    .Include(x => x.RebateCode)
                    .ThenInclude(x => x.Tax)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.ImportLog)
                    .AsNoTracking().AsQueryable();

                // ✅ SEARCH
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.Trim().ToLower();

                    queryable = queryable.Where(x =>
                        x.Id.ToString().ToLower().Contains(search) ||
                        (x.RefInvoiceNumber != null && x.RefInvoiceNumber.ToLower().Contains(search)) ||
                        (x.InvoiceNumber != null && x.InvoiceNumber.ToLower().Contains(search)));
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }

                if (filter.StoreId != null)
                {
                    queryable = queryable.Where(x => x.StoreId == filter.StoreId);
                }

                if (filter.SupplierId != null)
                {
                    queryable = queryable.Where(x => x.SupplierId == filter.SupplierId);
                }

                if (filter.SupplierContractId != null)
                {
                    queryable = queryable.Where(x => x.SupplierContractId == filter.SupplierContractId);
                }

                if (filter.PeriodType != null)
                {
                    queryable = queryable.Where(x => x.PeriodType == filter.PeriodType);
                }

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.CreationMethod != null)
                {
                    queryable = queryable.Where(x => x.CreationMethod == filter.CreationMethod);
                }

                if (filter.DivisionId != null)
                {
                    queryable = queryable.Where(x => x.DivisionId == filter.DivisionId);
                }

                if (filter.RebateCodeId != null)
                {
                    queryable = queryable.Where(x => x.RebateCodeId == filter.RebateCodeId);
                }

                if (filter.CustomerId != null)
                {
                    queryable = queryable.Where(x => x.CustomerId == filter.CustomerId);
                }

                if (filter.InvoiceNumber != null)
                {
                    filter.InvoiceNumber = filter.InvoiceNumber.Trim().ToLower();
                    queryable = queryable.Where(x =>
                        x.InvoiceNumber != null && x.InvoiceNumber.ToLower().Contains(filter.InvoiceNumber));
                }

                if (filter.UploadFileName != null)
                {
                    filter.UploadFileName = filter.UploadFileName.Trim().ToLower();
                    queryable = queryable.Where(x => x.ImportLog.FileName.ToLower().Contains(filter.UploadFileName));
                }

                if (filter.CreatedDateStart.HasValue || filter.CreatedDateEnd.HasValue)
                {
                    var start = filter.CreatedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.CreatedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.CreatedAt >= start) &&
                        (!end.HasValue || x.CreatedAt <= end)
                    );
                }

                if (filter.UpdatedDateStart.HasValue || filter.UpdatedDateEnd.HasValue)
                {
                    var start = filter.UpdatedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.UpdatedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.UpdatedAt >= start) &&
                        (!end.HasValue || x.UpdatedAt <= end)
                    );
                }

                if (filter.ConfirmedDateStart.HasValue || filter.ConfirmedDateEnd.HasValue)
                {
                    var start = filter.ConfirmedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.ConfirmedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.ConfirmedAt >= start) &&
                        (!end.HasValue || x.ConfirmedAt <= end)
                    );
                }

                // =========================
                // PAGINATION
                // =========================

                var totalRecord = await queryable.CountAsync();

                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery()
                    .ToListAsync();

                var result = _mapper.Map<IEnumerable<RebateReadDto>>(resultList);


                foreach (var item in result)
                {
                    var taxRate = item.RebateCode.Tax?.TaxRatePercentage ?? 0;
                    item.RebateTaxAmount = Math.Round(item.RebateAmountWithoutTax * taxRate / 100, 2);
                    item.TotalRebateAmount = item.RebateAmountWithoutTax + item.RebateTaxAmount;

                    if (item.ConfirmedAt != null)
                    {
                        item.ExchangeRate =
                            (await _context.ExchangeRateMasters.OrderBy(x => x.EffectiveDate)
                                .Include(x => x.FromCurrency)
                                .Include(x => x.ToCurrency)
                                .FirstOrDefaultAsync(x =>
                                    DateOnly.FromDateTime(item.ConfirmedAt.Value.Date) >= x.EffectiveDate &&
                                    x.FromCurrency.CurrencyCode == "USD" && x.ToCurrency.CurrencyCode == "KHR"))
                            ?.ExchangeRateValue ?? 0;

                        var totalRebateInKhr = item.TotalRebateAmount * item.ExchangeRate.Value;
                        item.TotalRebateAmountInKhr =
                            Math.Round(totalRebateInKhr / 100, MidpointRounding.AwayFromZero) *
                            100; // Round to nearest 100 KHR
                    }
                }

                var pagedResponse = PaginationHelper.CreatePagedResponse<RebateReadDto>(
                    result,
                    pageFilter,
                    totalRecord,
                    _uriRepository,
                    route ?? "");

                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromMinutes(5));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<RebateReadDto> GetByIdAsync(int id)
        {
            var entity = await _context.SupplierRebates
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.Company)
                .Include(x => x.Customer)
                .Include(x => x.Supplier)
                .Include(x => x.SupplierContract)
                .Include(x => x.Store)
                .Include(x => x.Division)
                .Include(x => x.RebateCode)
                .ThenInclude(x => x.Tax)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .Include(x => x.ImportLog)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new NotFoundException($"Rebate with ID {id} not found.");

            var result = _mapper.Map<RebateReadDto>(entity);
            var taxRate = result.RebateCode.Tax?.TaxRatePercentage ?? 0;
            result.RebateTaxAmount = Math.Round(result.RebateAmountWithoutTax * taxRate / 100, 2);
            result.TotalRebateAmount = result.RebateAmountWithoutTax + result.RebateTaxAmount;

            if (result.ConfirmedAt != null)
            {
                result.ExchangeRate =
                    (await _context.ExchangeRateMasters.OrderBy(x => x.EffectiveDate)
                        .Include(x => x.FromCurrency)
                        .Include(x => x.ToCurrency)
                        .FirstOrDefaultAsync(x =>
                            DateOnly.FromDateTime(result.ConfirmedAt.Value.Date) >= x.EffectiveDate &&
                            x.FromCurrency.CurrencyCode == "USD" && x.ToCurrency.CurrencyCode == "KHR"))
                    ?.ExchangeRateValue ?? 0;

                var totalRebateInKhr = result.TotalRebateAmount * result.ExchangeRate.Value;
                result.TotalRebateAmountInKhr =
                    Math.Round(totalRebateInKhr / 100, MidpointRounding.AwayFromZero) * 100; // Round to nearest 100 KHR
            }

            return result;
        }

        public async Task<RebateReadDto> UpdateAsync(int id, RebateUpdateDto dto)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
            {
                throw new ValidationException($"Employee {userId} not found.");
            }

            int dbUserId = userMaster.Id;

            var supplierRebate = await _context.SupplierRebates.FindAsync(id);

            if (supplierRebate == null)
                throw new NotFoundException($"Rebate with ID {id} not found");

            if (supplierRebate.Status != "PENDING")
                throw new ValidationException("The rebate has already been updated or has been deleted");

            await ExecuteInTransactionAsync(async () =>
            {
                supplierRebate.NetPurchaseAmount = dto.NetPurchaseAmount;
                supplierRebate.RebateAmountWithoutTax = dto.RebateAmountWithoutTax;

                supplierRebate.UpdatedAt = DateTime.Now;
                supplierRebate.UpdatedByUserId = dbUserId;
                await _context.SaveChangesAsync();
                // Clear cache
                await _cacheService.DeleteByPrefixAsync("rebate:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<RebateReadDto> UpdateStausAsync(int id)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
            {
                throw new ValidationException($"Employee {userId} not found.");
            }

            int dbUserId = userMaster.Id;

            var supplierRebate = await _context.SupplierRebates.FindAsync(id);

            if (supplierRebate == null)
                throw new NotFoundException($"Rebate with ID {id} not found");

            if (supplierRebate.Status != "PENDING")
                throw new ValidationException("The rebate has already been updated or has been deleted");

            await ExecuteInTransactionAsync(async () =>
            {
                var now = DateTime.Now;
                supplierRebate.Status = "UPDATED";
                supplierRebate.UpdatedAt = now;
                supplierRebate.UpdatedByUserId = dbUserId;
                supplierRebate.ConfirmedAt = now;
                await _context.SaveChangesAsync();
                // Clear cache
                await _cacheService.DeleteByPrefixAsync("rebate:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<RebateReadDto> DeleteAsync(int id)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
            {
                throw new ValidationException($"Employee {userId} not found.");
            }

            int dbUserId = userMaster.Id;

            var supplierRebate = await _context.SupplierRebates.FindAsync(id);

            if (supplierRebate == null)
                throw new NotFoundException($"Rebate with ID {id} not found");

            if (supplierRebate.Status != "PENDING")
                throw new ValidationException("The rebate has already been updated or has been deleted");

            await ExecuteInTransactionAsync(async () =>
            {
                supplierRebate.Status = "DELETED";
                supplierRebate.UpdatedAt = DateTime.Now;
                supplierRebate.UpdatedByUserId = dbUserId;
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("rebate:list:*");
            });

            return await GetByIdAsync(id);
        }
    }
}