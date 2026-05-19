using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StoreTransfer.Dto;
using CMG_Retail_ERP_Service.Repositories.StoreTransferVerifyIn.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransferVerifyIn
{
    public class StoreTransferVerifyInRepository : BaseRepository, IStoreTransferVerifyInRepository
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

        public StoreTransferVerifyInRepository(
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

        private string CreateCacheKey(string search, PaginationFilter pageFilter, StoreTransferVerifyInFilterDto filter)
        {
            // Changed prefix to 'store_transfer_verify_in' to avoid overwriting Credit Term cache
            var input =
                $"store_transfer_verify_in:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "store_transfer_verify_in:list:" + Convert.ToHexString(hashBytes);
            }
        }


        public async Task<PagedResponse<IEnumerable<StoreTransferVerifyInReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            StoreTransferVerifyInFilterDto filter)
        {
            var userId = _currentUserService.UserId ?? "anonymous";
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse =
                    await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<StoreTransferVerifyInReadDto>>>(
                        cacheKey);

                if (cachedResponse != null)
                    return cachedResponse;

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

                var queryable = RelationalQueryableExtensions
                    .AsSplitQuery<
                        TransferVerifyInHeader>(_context.TransferVerifyInHeaders) // Recommended for heavy includes
                    .Include(x => x.Transfer)
                    .ThenInclude(x => x.FromStore)
                    .Include(x => x.Transfer)
                    .ThenInclude(x => x.ToStore)
                    .Include(x => x.Transfer)
                    .ThenInclude(x => x.Company)
                    .Include(x => x.Transfer)
                    .ThenInclude(x => x.Division)
                    .Include(x => x.TransferVerifyInDetails)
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

                if (filter.VerifiedById != null)
                {
                    queryable = queryable.Where(x => x.VerifiedByUserId == filter.VerifiedById);
                }

                if (filter.VerifiedDateStart.HasValue || filter.VerifiedDateEnd.HasValue)
                {
                    var start = filter.VerifiedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.VerifiedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.VerifiedAt >= start) &&
                        (!end.HasValue || x.VerifiedAt <= end)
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

                var result = _mapper.Map<IEnumerable<StoreTransferVerifyInReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<StoreTransferVerifyInReadDto>(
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

        public async Task<StoreTransferVerifyInReadDto> GetByIdAsync(int id)
        {
            // 1. Fetch Workflow History specific to STORE_TRANSFER_VERIFY_IN
            var histories = await EntityFrameworkQueryableExtensions
                .Include<Models.WorkflowStatusHistory, UserMaster>(_context.WorkflowStatusHistories,
                    x => x.CreatedByUser)
                .Where(x => x.EntityType == "STORE_TRANSFER_VERIFY_IN" && x.EntityId == id)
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
                    TransferVerifyInHeader>(_context.TransferVerifyInHeaders) // Recommended for heavy includes
                .Include(x => x.Transfer)
                .ThenInclude(x => x.FromStore)
                .Include(x => x.Transfer)
                .ThenInclude(x => x.ToStore)
                .Include(x => x.Transfer)
                .ThenInclude(x => x.Company)
                .Include(x => x.Transfer)
                .ThenInclude(x => x.Division)
                .Include(x => x.TransferVerifyInDetails)
                .ThenInclude(x => x.TransferDetail)
                .ThenInclude(x => x.ItemStore)
                .ThenInclude(x => x.Item)
                .ThenInclude(x => x.Uom)
                .FirstOrDefaultAsync(c => c.Id == id);

            // 3. Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Transfer Verification record with ID {id} not found.");
            }

            // 4. Map Entity to DTO
            try
            {
                var readDto = _mapper.Map<StoreTransferVerifyInReadDto>(entity);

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

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(StoreTransferVerifyInWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.TransferHeaders.AnyAsync(x => x.Id == dto.TransferId))
                throw new NotFoundException($"Transfer with ID {dto.TransferId} not found.");


            var transfer = await _context.TransferHeaders.FirstOrDefaultAsync(x => x.Id == dto.TransferId);

            if (transfer.Status != "APPROVED")
            {
                throw new ValidationException("The transfer has already been verified or has not been submitted yet.");
            }

            var requestedTransferDetailId = dto.TransferVerifyInDetails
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


            if (dto.TransferVerifyInDetails != null && dto.TransferVerifyInDetails.Any())
            {
                foreach (var transferDetail in dto.TransferVerifyInDetails)
                {
                    var transferDetailEntity =
                        transferDetails.FirstOrDefault(x => x.Id == transferDetail.TransferDetailId);

                    if (transferDetailEntity == null)
                        throw new NotFoundException(
                            $"Transfer detail with ID {transferDetail.TransferDetailId} not found.");

                    if (transferDetail.ReceivedQty <= 0)
                    {
                        throw new ValidationException($"Received Qty field is required");
                    }

                    if (transferDetail.ReceivedQty > transferDetailEntity.Qty)
                    {
                        throw new ValidationException(
                            $"Received quantity exceeds the transfer quantity ({transferDetailEntity.Qty}) for Transfer Detail ID {transferDetail.TransferDetailId}."
                        );
                    }
                }
            }
        }


        public async Task<StoreTransferVerifyInReadDto> CreateAsync(StoreTransferVerifyInWriteDto dto)
        {
            await ValidateCreateDto(dto);

            try
            {
                var payload = _mapper.Map<Models.TransferVerifyInHeader>(dto);

                await ExecuteInTransactionAsync(async () =>
                {
                    // Add header, EF tracks it but does not save yet
                    _context.TransferVerifyInHeaders.Add(payload);

                    var requestedTransferDetailId = dto.TransferVerifyInDetails
                        .Select(x => x.TransferDetailId)
                        .Distinct()
                        .ToList();


                    var transferDetails = await _context.TransferDetails
                        .Where(x => requestedTransferDetailId.Contains(x.Id))
                        .ToListAsync();


                    if (dto.TransferVerifyInDetails != null && dto.TransferVerifyInDetails.Any())
                    {
                        foreach (var transferDetailItem in dto.TransferVerifyInDetails)
                        {
                            var transferDetail =
                                payload.TransferVerifyInDetails.FirstOrDefault(x =>
                                    x.TransferDetailId == transferDetailItem.TransferDetailId);
                            var transferDetailEntity =
                                transferDetails.FirstOrDefault(x => x.Id == transferDetailItem.TransferDetailId);
                            transferDetail.ItemStoreId = transferDetailEntity.ItemStoreId;
                            transferDetail.ItemId = transferDetailEntity.ItemId;
                        }
                    }

                    // Save everything at once
                    await _context.SaveChangesAsync();

                    // Clear cache & optionally cache the entity
                    await _cacheService.DeleteByPrefixAsync("store_transfer_verify_in:list:*");
                });

                //
                // ============================================
                // 8. RETURN CREATED DETAIL
                // ============================================
                //
                return await GetByIdAsync(payload.Id);
            }
            catch (Exception e)
            {
                throw;
            }
        }

        private async Task ValidateUpdateDto(int id, StoreTransferVerifyInUpdateDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.TransferHeaders.AnyAsync(x => x.Id == dto.TransferId))
                throw new NotFoundException($"Transfer with ID {dto.TransferId} not found.");
        }

        public async Task<StoreTransferVerifyInReadDto> UpdateAsync(int id, StoreTransferVerifyInUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.TransferVerifyInHeaders
                    .Include(x => x.TransferVerifyInDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Transfer with ID {id} not found");

                var requestedTransferDetailId = dto.TransferVerifyInDetails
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


                if (dto.TransferVerifyInDetails != null && dto.TransferVerifyInDetails.Any())
                {
                    foreach (var transferDetailItem in dto.TransferVerifyInDetails)
                    {
                        var transferDetail =
                            transferDetails.FirstOrDefault(x => x.Id == transferDetailItem.TransferDetailId);

                        if (transferDetail == null)
                            throw new NotFoundException(
                                $"Transfer detail with ID {transferDetailItem.TransferDetailId} not found.");

                        if (transferDetailItem.ReceivedQty > transferDetail.Qty)
                        {
                            throw new ValidationException(
                                $"Received quantity exceeds the transfer quantity ({transferDetail.Qty}) for Transfer Detail ID {transferDetailItem.TransferDetailId}."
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
                var dtoTransferVerifyInDetails = dto.TransferVerifyInDetails
                    .Select(x => x.TransferDetailId)
                    .ToHashSet();

                // Get tracked children from payload
                var toRemove = payload.TransferVerifyInDetails
                    .Where(x => !dtoTransferVerifyInDetails.Contains(x.TransferDetailId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.TransferVerifyInDetails.RemoveRange(toRemove);


                // ============================
                // 5️⃣ UPDATE / INSERT
                // ============================

                foreach (var dtoDetail in dto.TransferVerifyInDetails)
                {
                    var existing = payload.TransferVerifyInDetails
                        .FirstOrDefault(x => x.TransferDetailId == dtoDetail.TransferDetailId);


                    if (existing != null)
                    {
                        existing.ReceivedQty = dtoDetail.ReceivedQty;
                    }
                    else
                    {
                        var transferDetail = transferDetails.FirstOrDefault(x => x.Id == dtoDetail.TransferDetailId);


                        // INSERT
                        payload.TransferVerifyInDetails.Add(new TransferVerifyInDetail()
                        {
                            TransferVerifyInId = payload.Id,
                            TransferDetailId = dtoDetail.TransferDetailId,
                            ItemStoreId = transferDetail.ItemStoreId,
                            ReceivedQty = dtoDetail.ReceivedQty,
                            ItemId = transferDetail.ItemId,
                        });
                    }
                }

                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("store_transfer_verify_in:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<StoreTransferVerifyInReadDto> UpdateStatusAsync(int id,
            StoreTransferVerifyInStatusUpdateDto dto)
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
                var payload = await _context.TransferVerifyInHeaders
                    .Include(x => x.TransferVerifyInDetails)
                        .ThenInclude(x => x.TransferDetail)
                    .Include(x => x.Transfer)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Transfer with ID {id} not found");

                if (payload.Transfer.Status != "APPROVED")
                {
                    throw new ValidationException(
                        $"Transfer {payload.Transfer.TransferNumber} has already been updated.");
                }

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException(
                        $"Transfer Verification {payload.Transfer.TransferNumber} has already been updated.");
                }

                payload.Transfer.Status = "VERIFIED";

                var datetime = DateTime.UtcNow.AddHours(7);
                payload.Transfer.VerifiedAt = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);
                payload.Transfer.VerifiedByUserId = dbUserId;

                payload.Status = "APPROVED";
                payload.VerifiedAt = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);
                payload.VerifiedByUserId = dbUserId;

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "STORE_TRANSFER_VERIFY_IN",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "APPROVE",
                    remark:
                    $"Transfer Verification {payload.Transfer.TransferNumber} has been updated by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                );

                var hasVariance = payload.TransferVerifyInDetails.Any(x => x.TransferDetail.Qty != x.ReceivedQty);

                if (hasVariance)
                {
                    payload.Transfer.TransferVarianceHeaders.Add(new TransferVarianceHeader()
                    {
                        TransferVarianceDetails = payload.TransferVerifyInDetails.Select(x =>
                            new TransferVarianceDetail()
                            {
                                VarianceQty = x.TransferDetail.Qty - x.ReceivedQty,
                                ItemId = x.ItemId,
                                ItemStoreId = x.ItemStoreId,
                                TransferDetailId = x.TransferDetailId,
                            }).ToList(),
                    });
                }
                else
                {
                    payload.Transfer.Status = "COMPLETED";
                }

                var itemStoreIds = payload.TransferVerifyInDetails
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

                foreach (var dt in payload.TransferVerifyInDetails)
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
                        new NpgsqlParameter("p_qty", dt.ReceivedQty),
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
                         new NpgsqlParameter("p_qty", dt.ReceivedQty),
                         new NpgsqlParameter("p_unit_cost", currentCost),
                         new NpgsqlParameter("p_transaction_type", "IN"),
                         new NpgsqlParameter("p_reference_type", "TRANSFER_IN"),
                         new NpgsqlParameter("p_reference_id", payload.Id),
                         new NpgsqlParameter("p_line_reference_id", dt.Id),
                         new NpgsqlParameter("p_batch_id", (object?)dt.TransferDetail.InventoryBatchId ?? DBNull.Value),
                         new NpgsqlParameter("p_batch_no", (object?)dt.TransferDetail.BatchNo ?? DBNull.Value),
                         new NpgsqlParameter("p_expiry_date", (object?)dt.TransferDetail.ExpiryDate ?? DBNull.Value),
                         new NpgsqlParameter("p_stock_type", "QTY_ON_HAND")
                     );





                }

                // SAVE ONCE
                await _context.SaveChangesAsync();

                await _cacheService.DeleteByPrefixAsync("store_transfer_verify_in:list:*");
                if (hasVariance)
                {
                    await _cacheService.DeleteByPrefixAsync("store_transfer_variance:list:*");
                }

                // Clear cache
            });

            return await GetByIdAsync(id);
        }
    }
}