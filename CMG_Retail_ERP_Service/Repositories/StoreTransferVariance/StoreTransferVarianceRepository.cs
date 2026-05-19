using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StoreTransferVariance.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransferVariance
{
    public class StoreTransferVarianceRepository : BaseRepository, IStoreTransferVarianceRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ICurrentUserService _currentUserService;

        // Implementation of the abstract member from BaseRepository
        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public StoreTransferVarianceRepository(
            RetailErpContext context,
            IMapper mapper,
            IConfiguration config,
            IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository,
            IRedisCacheService cacheService,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _currentUserService = currentUserService;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, StoreTransferVarianceFilterDto filter)
        {
            // Changed prefix to 'store_transfer_variance' to avoid overwriting Credit Term cache
            var input =
                $"store_transfer_variance:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "store_transfer_variance:list:" + Convert.ToHexString(hashBytes);
            }
        }


        public async Task<PagedResponse<IEnumerable<StoreTransferVarianceReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            StoreTransferVarianceFilterDto filter)
        {
            var userId = _currentUserService.UserId ?? "anonymous";
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse =
                    await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<StoreTransferVarianceReadDto>>>(
                        cacheKey);

                if (cachedResponse != null)
                    return cachedResponse;

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

                var queryable = RelationalQueryableExtensions
                    .AsSplitQuery<
                        TransferVarianceHeader>(_context.TransferVarianceHeaders) // Recommended for heavy includes
                    .Include(x => x.Transfer)
                    .ThenInclude(x => x.FromStore)
                    .Include(x => x.Transfer)
                    .ThenInclude(x => x.ToStore)
                    .Include(x => x.Transfer)
                    .ThenInclude(x => x.Company)
                    .Include(x => x.Transfer)
                    .ThenInclude(x => x.Division)
                    .Include(x => x.TransferVarianceDetails)
                    .ThenInclude(x => x.TransferDetail)
                    .ThenInclude(x => x.ItemStore)
                    .ThenInclude(x => x.Item)
                    .ThenInclude(x => x.Uom)
                    .AsNoTracking().AsQueryable();

                // ✅ SEARCH
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.Trim().ToLower();

                    queryable = queryable.Where(x =>
                        x.Transfer.TransferNumber.ToLower().Contains(search));
                }

                if (filter.TransferNumber != null)
                {
                    queryable =
                        queryable.Where(x => x.Transfer.TransferNumber.ToLower().Contains(filter.TransferNumber));
                }


                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.FromStoreId != null)
                {
                    queryable = queryable.Where(x => x.Transfer.FromStoreId == filter.FromStoreId);
                }

                if (filter.ToStoreId != null)
                {
                    queryable = queryable.Where(x => x.Transfer.ToStoreId == filter.ToStoreId);
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.Transfer.CompanyId == filter.CompanyId);
                }

                if (filter.ReasonCodeId != null)
                {
                    queryable = queryable.Where(x => x.Transfer.ReasonCodeId == filter.ReasonCodeId);
                }

                if (filter.CreatedById != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedById);
                }


                if (filter.DivisionId != null)
                {
                    queryable = queryable.Where(x => x.Transfer.DivisionId == filter.DivisionId);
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

                var result = _mapper.Map<IEnumerable<StoreTransferVarianceReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<StoreTransferVarianceReadDto>(
                    result,
                    pageFilter,
                    totalRecord,
                    _uriRepository,
                    route ?? "");

                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<StoreTransferVarianceReadDto> GetByIdAsync(int id)
        {
            // 1. Fetch Workflow History specific to STORE_TRANSFER_VARIANCE
            var histories = await EntityFrameworkQueryableExtensions
                .Include<Models.WorkflowStatusHistory, UserMaster>(_context.WorkflowStatusHistories,
                    x => x.CreatedByUser)
                .Where(x => x.EntityType == "STORE_TRANSFER_VARIANCE" && x.EntityId == id)
                .OrderBy(x => x.CreatedAt)
                .Select(x => new WorkflowStatusHistoryReadDto
                {
                    Status = x.Status,
                    Action = x.Action,
                    CreatedAt = x.CreatedAt,
                    CreatedByUserId = x.CreatedByUserId,
                    Remark = x.Remark,
                    EntityType = x.EntityType,
                    CreatedByUser = x.CreatedByUser == null
                        ? null
                        : new UserReadDto
                        {
                            Id = x.CreatedByUser.Id,
                            Username = x.CreatedByUser.Username,
                            EmployeeId = x.CreatedByUser.EmployeeId,
                            PhoneNumber = x.CreatedByUser.PhoneNumber,
                            UserType = x.CreatedByUser.UserType
                        }
                })
                .ToListAsync();

            // 2. Fetch the Transfer Header with all necessary relations
            var entity = await RelationalQueryableExtensions
                .AsSplitQuery<
                    TransferVarianceHeader>(_context.TransferVarianceHeaders) // Recommended for heavy includes
                .Include(x => x.Transfer)
                .ThenInclude(x => x.FromStore)
                .Include(x => x.Transfer)
                .ThenInclude(x => x.ToStore)
                .Include(x => x.Transfer)
                .ThenInclude(x => x.Company)
                .Include(x => x.Transfer)
                .ThenInclude(x => x.Division)
                .Include(x => x.TransferVarianceDetails)
                .ThenInclude(x => x.TransferDetail)
                .ThenInclude(x => x.ItemStore)
                .ThenInclude(x => x.Item)
                .ThenInclude(x => x.Uom)
                .FirstOrDefaultAsync(c => c.Id == id);

            // 3. Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Transfer Variance record with ID {id} not found.");
            }

            // 4. Map Entity to DTO
            try
            {
                var readDto = _mapper.Map<StoreTransferVarianceReadDto>(entity);

                // If your TransferReadDto has a property for histories, assign it here
                readDto.WorkflowStatusHistories = histories;
                return readDto;
            }
            catch (Exception e)
            {
                // Log error here if you have a logger
                throw;
            }
        }

        private async Task ValidateUpdateDto(int id, StoreTransferVarianceUpdateDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.TransferHeaders.AnyAsync(x => x.Id == dto.TransferId))
                throw new NotFoundException($"Transfer with ID {dto.TransferId} not found.");
        }

        public async Task<StoreTransferVarianceReadDto> UpdateAsync(int id, StoreTransferVarianceUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.TransferVarianceHeaders
                    .Include(x => x.TransferVarianceDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Transfer with ID {id} not found");

                var requestedTransferDetailId = dto.TransferVarianceDetails
                    .Select(x => x.TransferDetailId)
                    .Distinct()
                    .ToList();


                var transferDetails = await _context.TransferDetails
                    .Where(x => requestedTransferDetailId.Contains(x.Id))
                    .ToListAsync();

                // ==========================
                // DETAIL VALIDATION
                // ==========================


                if (!transferDetails.Any())
                    throw new NotFoundException("Transfer detail not found.");


                if (dto.TransferVarianceDetails != null && dto.TransferVarianceDetails.Any())
                {
                    foreach (var transferVarianceDetail in dto.TransferVarianceDetails)
                    {
                        var transferDetail =
                            transferDetails.FirstOrDefault(x => x.Id == transferVarianceDetail.TransferDetailId);

                        if (transferDetail == null)
                            throw new NotFoundException(
                                $"Transfer detail with ID {transferVarianceDetail.TransferDetailId} not found.");

                        var totalQty = transferVarianceDetail.ToReceiverStoreQty +
                                       transferVarianceDetail.ToTransferStoreQty;

                        var varianceQty = payload.TransferVarianceDetails
                            .FirstOrDefault(x => x.TransferDetailId == transferVarianceDetail.TransferDetailId)
                            ?.VarianceQty ?? 0;

                        if (varianceQty != totalQty)
                        {
                            throw new ValidationException(
                                $"The sum for transfer must be the same as variance quantity for Transfer Detail ID {transferVarianceDetail.TransferDetailId}."
                            );
                        }
                    }
                }


                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================

                // DTO is the source of truth
                var dtoTransferVarianceDetails = dto.TransferVarianceDetails
                    .Select(x => x.TransferDetailId)
                    .ToHashSet();

                // Get tracked children from payload
                var toRemove = payload.TransferVarianceDetails
                    .Where(x => !dtoTransferVarianceDetails.Contains(x.TransferDetailId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.TransferVarianceDetails.RemoveRange(toRemove);


                // ============================
                // 5️⃣ UPDATE / INSERT
                // ============================

                foreach (var dtoDetail in dto.TransferVarianceDetails)
                {
                    var existing = payload.TransferVarianceDetails
                        .FirstOrDefault(x => x.TransferDetailId == dtoDetail.TransferDetailId);


                    if (existing != null)
                    {
                        existing.ToTransferStoreQty = dtoDetail.ToTransferStoreQty;
                        existing.ToReceiverStoreQty = dtoDetail.ToReceiverStoreQty;
                    }
                    else
                    {
                        var transferDetail = transferDetails.FirstOrDefault(x => x.Id == dtoDetail.TransferDetailId);


                        // INSERT
                        payload.TransferVarianceDetails.Add(new TransferVarianceDetail()
                        {
                            TransferVarianceId = payload.Id,
                            TransferDetailId = dtoDetail.TransferDetailId,
                            ItemStoreId = transferDetail.ItemStoreId,
                            ToTransferStoreQty = dtoDetail.ToTransferStoreQty,
                            ToReceiverStoreQty = dtoDetail.ToReceiverStoreQty,
                            ItemId = transferDetail.ItemId,
                        });
                    }
                }

                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("store_transfer_variance:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<StoreTransferVarianceReadDto> UpdateStatusAsync(int id,
            StoreTransferVarianceStatusUpdateDto dto)
        {
            await ExecuteInTransactionAsync(async () =>
            {
                var userId = _currentUserService.UserId ?? null; // get authenticated user as int
                // This will hold the internal DB ID (int) if found.
                var userMaster = await _context.UserMasters
                    .Where(u => u.EmployeeId == userId)
                    .Select(u => new { u.Id, u.EmployeeId, u.Username })
                    .FirstOrDefaultAsync();

                if (userMaster == null)
                {
                    throw new ValidationException($"Employee {userId} not found.");
                }

                int dbUserId = userMaster.Id;


                // 1️⃣ Load header WITH details
                var payload = await _context.TransferVarianceHeaders
                    .Include(x => x.TransferVarianceDetails)
                        .ThenInclude(transferVarianceDetail => transferVarianceDetail.TransferDetail)
                    .Include(x => x.Transfer)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Transfer with ID {id} not found");

                if (payload.Transfer.Status != "VERIFIED")
                {
                    throw new ValidationException(
                        $"Transfer {payload.Transfer.TransferNumber} has already been updated.");
                }

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException(
                        $"Transfer Variance {payload.Transfer.TransferNumber} has already been updated.");
                }

                if (payload.TransferVarianceDetails.Any(x =>
                        x.VarianceQty != (x.ToTransferStoreQty + x.ToReceiverStoreQty)))
                {
                    throw new ValidationException(
                        $"Please update the transfer variance qty before updating.");
                }

                payload.Transfer.Status = "COMPLETED";

                payload.Status = "APPROVED";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "STORE_TRANSFER_VARIANCE",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "APPROVE",
                    remark:
                    $"Transfer Variance {payload.Transfer.TransferNumber} has been updated by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                );

                var itemStoreIds = payload.TransferVarianceDetails
                    .Select(x => x.ItemStoreId)
                    .ToHashSet();

                var itemIds = await _context.ItemStoreMaps
                    .Where(x => itemStoreIds.Contains(x.Id))
                    .Select(x => x.ItemId)
                    .ToListAsync();

                var itemStoreMaps = await _context.ItemStoreMaps
                    .Where(x => itemStoreIds.Contains(x.Id))
                    .ToListAsync();

                var itemCosts = await InventoryHelper.GetUnitCostAsync(_context, itemIds);

                foreach (var dt in payload.TransferVarianceDetails)
                {
                    var itemStoreMap = itemStoreMaps.FirstOrDefault(x => x.Id == dt.ItemStoreId);
                    if (itemStoreMap == null)
                    {
                        throw new NotFoundException(
                            $"Item Store Map ID {dt.ItemStoreId} not found.");
                    }

                    if (!itemCosts.TryGetValue(dt.ItemId, out var currentCost))
                    {
                        throw new ValidationException(
                            $"Current cost not found for ItemId {dt.ItemId}"
                        );
                    }

                

                    if (dt.ToTransferStoreQty > 0)
                    {

                        await _context.Database.ExecuteSqlRawAsync(
                            @"SELECT public.fn_inventory_movement(
                                            @p_transaction_date,
                                            @p_company_id,
                                            @p_store_id,
                                            @p_item_id,
                                            @p_qty,
                                            @p_unit_cost,
                                            @p_transaction_type,
                                            @p_reference_type,
                                            @p_reference_id,
                                            @p_line_reference_id,
                                            @p_batch_id,
                                            @p_batch_no,
                                            @p_expiry_date,
                                            @p_stock_type
                                        );",

                            new NpgsqlParameter("p_transaction_date", payload.UpdatedAt ?? payload.CreatedAt),
                            new NpgsqlParameter("p_company_id", payload.Transfer.CompanyId),
                            new NpgsqlParameter("p_store_id", payload.Transfer.FromStoreId),
                            new NpgsqlParameter("p_item_id", dt.ItemId),
                            new NpgsqlParameter("p_qty", dt.ToTransferStoreQty),
                            new NpgsqlParameter("p_unit_cost", currentCost),
                            new NpgsqlParameter("p_transaction_type", "OUT"),
                            new NpgsqlParameter("p_reference_type", "TRANSFER_OUT"),
                            new NpgsqlParameter("p_reference_id", payload.Id),
                            new NpgsqlParameter("p_line_reference_id", dt.Id),
                            new NpgsqlParameter("p_batch_id", (object?)dt.TransferDetail.InventoryBatchId ?? DBNull.Value),
                            new NpgsqlParameter("p_batch_no", (object?)dt.TransferDetail.BatchNo ?? DBNull.Value),
                            new NpgsqlParameter("p_expiry_date", (object?)dt.TransferDetail.ExpiryDate ?? DBNull.Value),
                            new NpgsqlParameter("p_stock_type", "QTY_ON_ALLOCATED")
                        );




                        await _context.Database.ExecuteSqlRawAsync(
                             @"SELECT public.fn_inventory_movement(
                                        @p_transaction_date,
                                        @p_company_id,
                                        @p_store_id,
                                        @p_item_id,
                                        @p_qty,
                                        @p_unit_cost,
                                        @p_transaction_type,
                                        @p_reference_type,
                                        @p_reference_id,
                                        @p_line_reference_id,
                                        @p_batch_id,
                                        @p_batch_no,
                                        @p_expiry_date,
                                        @p_stock_type
                                    );",

                             new NpgsqlParameter("p_transaction_date", payload.UpdatedAt ?? payload.CreatedAt),
                             new NpgsqlParameter("p_company_id", payload.Transfer.CompanyId),
                             new NpgsqlParameter("p_store_id", payload.Transfer.FromStoreId),
                             new NpgsqlParameter("p_item_id", dt.ItemId),
                             new NpgsqlParameter("p_qty", dt.ToTransferStoreQty),
                             new NpgsqlParameter("p_unit_cost", currentCost),
                             new NpgsqlParameter("p_transaction_type", "IN"),
                             new NpgsqlParameter("p_reference_type", "TRANSFER_VARIANCE"),
                             new NpgsqlParameter("p_reference_id", payload.Id),
                             new NpgsqlParameter("p_line_reference_id", dt.Id),
                             new NpgsqlParameter("p_batch_id", (object?)dt.TransferDetail.InventoryBatchId ?? DBNull.Value),
                             new NpgsqlParameter("p_batch_no", (object?)dt.TransferDetail.BatchNo ?? DBNull.Value),
                             new NpgsqlParameter("p_expiry_date", (object?)dt.TransferDetail.ExpiryDate ?? DBNull.Value),
                             new NpgsqlParameter("p_stock_type", "QTY_ON_HAND")
                         );




                    }

                    if (dt.ToReceiverStoreQty > 0)
                    {
                        await _context.Database.ExecuteSqlRawAsync(
                           @"SELECT public.fn_inventory_movement(
                                            @p_transaction_date,
                                            @p_company_id,
                                            @p_store_id,
                                            @p_item_id,
                                            @p_qty,
                                            @p_unit_cost,
                                            @p_transaction_type,
                                            @p_reference_type,
                                            @p_reference_id,
                                            @p_line_reference_id,
                                            @p_batch_id,
                                            @p_batch_no,
                                            @p_expiry_date,
                                            @p_stock_type
                                        );",

                           new NpgsqlParameter("p_transaction_date", payload.UpdatedAt ?? payload.CreatedAt),
                           new NpgsqlParameter("p_company_id", payload.Transfer.CompanyId),
                           new NpgsqlParameter("p_store_id", payload.Transfer.FromStoreId),
                           new NpgsqlParameter("p_item_id", dt.ItemId),
                           new NpgsqlParameter("p_qty", dt.ToReceiverStoreQty),
                           new NpgsqlParameter("p_unit_cost", currentCost),
                           new NpgsqlParameter("p_transaction_type", "OUT"),
                           new NpgsqlParameter("p_reference_type", "TRANSFER_OUT"),
                           new NpgsqlParameter("p_reference_id", payload.Id),
                           new NpgsqlParameter("p_line_reference_id", dt.Id),
                           new NpgsqlParameter("p_batch_id", (object?)dt.TransferDetail.InventoryBatchId ?? DBNull.Value),
                           new NpgsqlParameter("p_batch_no", (object?)dt.TransferDetail.BatchNo ?? DBNull.Value),
                           new NpgsqlParameter("p_expiry_date", (object?)dt.TransferDetail.ExpiryDate ?? DBNull.Value),
                           new NpgsqlParameter("p_stock_type", "QTY_ON_ALLOCATED")
                       );


                        await _context.Database.ExecuteSqlRawAsync(
                             @"SELECT public.fn_inventory_movement(
                                        @p_transaction_date,
                                        @p_company_id,
                                        @p_store_id,
                                        @p_item_id,
                                        @p_qty,
                                        @p_unit_cost,
                                        @p_transaction_type,
                                        @p_reference_type,
                                        @p_reference_id,
                                        @p_line_reference_id,
                                        @p_batch_id,
                                        @p_batch_no,
                                        @p_expiry_date,
                                        @p_stock_type
                                    );",

                             new NpgsqlParameter("p_transaction_date", payload.UpdatedAt ?? payload.CreatedAt),
                             new NpgsqlParameter("p_company_id", payload.Transfer.CompanyId),
                             new NpgsqlParameter("p_store_id", payload.Transfer.ToStoreId),
                             new NpgsqlParameter("p_item_id", dt.ItemId),
                             new NpgsqlParameter("p_qty", dt.ToReceiverStoreQty),
                             new NpgsqlParameter("p_unit_cost", currentCost),
                             new NpgsqlParameter("p_transaction_type", "IN"),
                             new NpgsqlParameter("p_reference_type", "TRANSFER_VARIANCE"),
                             new NpgsqlParameter("p_reference_id", payload.Id),
                             new NpgsqlParameter("p_line_reference_id", dt.Id),
                             new NpgsqlParameter("p_batch_id", (object?)dt.TransferDetail.InventoryBatchId ?? DBNull.Value),
                             new NpgsqlParameter("p_batch_no", (object?)dt.TransferDetail.BatchNo ?? DBNull.Value),
                             new NpgsqlParameter("p_expiry_date", (object?)dt.TransferDetail.ExpiryDate ?? DBNull.Value),
                             new NpgsqlParameter("p_stock_type", "QTY_ON_HAND")
                         );





                    }


                }

                // SAVE ONCE
                await _context.SaveChangesAsync();

                await _cacheService.DeleteByPrefixAsync("store_transfer_variance:list:*");

                // Clear cache
            });

            return await GetByIdAsync(id);
        }
    }
}