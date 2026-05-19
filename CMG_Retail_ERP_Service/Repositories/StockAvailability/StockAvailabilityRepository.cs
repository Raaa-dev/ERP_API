using System.Data;
using System.Net;
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using AutoMapper.QueryableExtensions;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StockAvailability.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;



namespace CMG_Retail_ERP_Service.Repositories.StockAvailability
{
    public class StockAvailabilityRepository : BaseRepository, IStockAvailabilityRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ICurrentUserService _currentUserService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public StockAvailabilityRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository, IRedisCacheService cacheService, ICurrentUserService currentUserService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _currentUserService = currentUserService;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, InventoryStockBalanceFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"stock_availability:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "stock_availability:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<InventoryStockBalanceReadDto>>> GetAllAsync(
    string? search,
    PaginationFilter pageFilter,
    InventoryStockBalanceFilterDto filter)
        {
            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

            var queryable = _context.InventoryStockBalances
                .Include(x => x.Store)
                .Include(x => x.Item)
                .Include(x => x.Company)
                //.Include(x => x.Batch)
                .AsQueryable();

            if (filter.CompanyId != null)
            {
                queryable = queryable.Where(x =>
                    x.Store != null &&
                    x.Store.CompanyId == filter.CompanyId
                );
            }

            if (filter.StoreId != null)
            {
                queryable = queryable.Where(x => x.StoreId == filter.StoreId);
            }

            if (!string.IsNullOrWhiteSpace(filter.SkuCode))
            {
                var skuCode = filter.SkuCode.ToLower().Trim();
                queryable = queryable.Where(x =>
                    x.Item != null &&
                    x.Item.ItemCode.ToLower().Contains(skuCode)
                );
            }

            var totalRecord = await queryable.CountAsync();

            var resultList = await queryable
                .OrderByDescending(x => x.LastUpdated)
                .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                .Take(pageFilter.PageSize)
                .AsSplitQuery()
                .ToListAsync();

            var result = _mapper.Map<List<InventoryStockBalanceReadDto>>(resultList);

            var batchIds = resultList
                .Where(x => x.BatchId.HasValue)
                .Select(x => x.BatchId!.Value)
                .Distinct()
                .ToList();

            if (batchIds.Any())
            {
                var batches = await _context.InventoryBatches
                    .Where(x => batchIds.Contains(x.Id))
                    .ToListAsync();

                var batchDict = _mapper.Map<List<InventoryBatchReadDto>>(batches)
                    .ToDictionary(x => x.Id, x => x);

                foreach (var item in result)
                {
                    if (item.BatchId.HasValue && batchDict.TryGetValue(item.BatchId.Value, out var batch))
                    {
                        item.Batch = batch;
                    }
                }
            }

            var pagedResponse = PaginationHelper.CreatePagedResponse<InventoryStockBalanceReadDto>(
                result, pageFilter, totalRecord, _uriRepository, route ?? ""
            );

            return pagedResponse;
        }

        public async Task<InventoryStockBalanceReadDto> GetByIdAsync(int itemId, int storeId, long? batchId)
        {
            try
            {
                var entity = await _context.InventoryStockBalances
                    .Include(x => x.Item)
                    .Include(x => x.Batch)
                    .Include(x => x.Company)
                    .Include(x => x.Store)
                    .Where(x =>
                        x.ItemId == itemId &&
                        x.StoreId == storeId &&
                        (
                            batchId == null
                                ? x.BatchId == null
                                : x.BatchId == batchId
                        )
                    )
                    .FirstOrDefaultAsync();

                if (entity == null)
                    throw new NotFoundException(
                        $"Stock Availability with Item ID {itemId}, Store ID {storeId}, Batch ID {batchId} not found."
                    );

                var readDto = _mapper.Map<InventoryStockBalanceReadDto>(entity);

                var pendingAllocated = await _context.InventoryTransactions
                    .Where(x =>
                        x.ItemId == itemId &&
                        x.StoreId == storeId &&
                        x.StockType == "QTY_ON_ALLOCATED" &&
                        (
                            batchId == null
                                ? x.BatchId == null
                                : x.BatchId == batchId
                        )
                    )
                    .GroupBy(x => new
                    {
                        x.ReferenceType,
                        x.ReferenceId,
                        x.ReferenceLineId,
                        x.ItemId,
                        x.StoreId,
                        x.BatchId,
                        x.DocumentNumber,
                        TransactionDate = x.TransactionDate.Date
                    })
                    .Select(g => new InventoryTransactionPendingDto
                    {
                        ReferenceType = g.Key.ReferenceType,
                        ReferenceId = g.Key.ReferenceId,
                        LineReferenceId = g.Key.ReferenceLineId,
                        ItemId = g.Key.ItemId,
                        StoreId = g.Key.StoreId,
                        BatchId = g.Key.BatchId,
                        DocumentNumber = g.Key.DocumentNumber,
                        TransactionDate = DateOnly.FromDateTime(g.Key.TransactionDate),
                        Qty = g.Sum(x => (x.QtyIn ?? 0) - (x.QtyOut ?? 0)),
                        

                    })
                    .Where(x => x.Qty > 0)
                    .ToListAsync();

                readDto.PendingAllocatedTransactions = pendingAllocated;

                return readDto;
            }
            catch (NotFoundException)
            {
                // Re-throw custom not found exception
                throw;
            }
            catch (Exception ex)
            {
                throw new CustomException(
                    $"Error retrieving stock availability for Item ID {itemId}.",
                    new List<string>
                    {
                        ex.InnerException?.Message ?? ex.Message
                    },
                    HttpStatusCode.InternalServerError
                );
            }
        }


    }
}

