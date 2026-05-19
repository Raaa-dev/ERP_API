using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StoreTransfer.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace CMG_Retail_ERP_Service.Repositories.Transfer
{
    public class StoreTransferRepository : BaseRepository, IStoreTransferRepository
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

        public StoreTransferRepository(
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

        private string CreateCacheKey(string search, PaginationFilter pageFilter, StoreTransferFilterDto filter)
        {
            // Changed prefix to 'store_transfer' to avoid overwriting Credit Term cache
            var input =
                $"store_transfer:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "store_transfer:list:" + Convert.ToHexString(hashBytes);
            }
        }


        public async Task<PagedResponse<IEnumerable<StoreTransferReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            StoreTransferFilterDto filter)
        {
            var userId = _currentUserService.UserId ?? "anonymous";
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse =
                    await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<StoreTransferReadDto>>>(cacheKey);

                if (cachedResponse != null)
                    return cachedResponse;

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

                var queryable = RelationalQueryableExtensions
                    .AsSplitQuery<TransferHeader>(_context.TransferHeaders) // Recommended for heavy includes
                    .Include(x => x.FromStore)
                    .Include(x => x.ToStore)
                    .Include(x => x.Company)
                    .Include(x => x.Division)
                    .Include(x => x.TransferDetails)
                    .ThenInclude(x => x.ItemStore)
                    .ThenInclude(x => x.Item)
                    .ThenInclude(x => x.Uom)
                    .AsNoTracking().AsQueryable();

                // ✅ SEARCH
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.Trim().ToLower();

                    queryable = queryable.Where(x =>
                        x.TransferNumber.ToLower().Contains(search));
                }

                if (filter.TransferNumber != null)
                {
                    queryable = queryable.Where(x => x.TransferNumber.ToLower().Contains(filter.TransferNumber));
                }


                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.FromStoreId != null)
                {
                    queryable = queryable.Where(x => x.FromStoreId == filter.FromStoreId);
                }
                
                if (filter.ToStoreId != null)
                {
                    queryable = queryable.Where(x => x.ToStoreId == filter.ToStoreId);
                }



                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }

                if (filter.ReasonCodeId != null)
                {
                    queryable = queryable.Where(x => x.ReasonCodeId == filter.ReasonCodeId);
                }

                if (filter.CreatedById != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedById);
                }
                
               

                if (filter.DivisionId != null)
                {
                    queryable = queryable.Where(x => x.DivisionId == filter.DivisionId);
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

                if (filter.IsAwaitingApproval != null)
                {
                    if (filter.IsAwaitingApproval == true)
                    {
                        var userMaster = await Queryable
                            .Where<UserMaster>(_context.UserMasters, u => u.EmployeeId == userId)
                            .Select(u => new { u.Id, u.EmployeeId, u.Username })
                            .FirstOrDefaultAsync();

                        if (userMaster == null)
                        {
                            throw new ValidationException($"Employee {userId} not found.");
                        }

                        int dbUserId = userMaster.Id;


                        // ✅ roles via UserMasters → Roles
                        var userRoleIds = Queryable
                            .Where<UserMaster>(_context.UserMasters, u => u.Id == dbUserId)
                            .SelectMany(u => u.Roles)
                            .Select(r => r.Id);

                        queryable = Queryable.Where(queryable, pr =>
                            Queryable.Any<WorkflowInstance>(_context.WorkflowInstances, wi =>
                                wi.ModuleCode == "STORE_TRANSFER_OUT" &&
                                wi.ReferenceId == pr.Id &&
                                wi.Status == "SUBMITTED" &&
                                Queryable.Any<WorkflowPending>(_context.WorkflowPendings, wp =>
                                        wp.WorkflowInstanceId == wi.Id &&
                                        wp.IsCompleted == false && // 🔥 awaiting approval
                                        userRoleIds.Contains(wp.RoleId) // 🔥 role-based access
                                )
                            )
                        );
                    }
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

                var result = _mapper.Map<IEnumerable<StoreTransferReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<StoreTransferReadDto>(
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

        public async Task<StoreTransferReadDto> GetByIdAsync(int id)
        {
            // 1. Fetch Workflow History specific to STORE_TRANSFER_OUT
            var histories = await EntityFrameworkQueryableExtensions
                .Include<Models.WorkflowStatusHistory, UserMaster>(_context.WorkflowStatusHistories,
                    x => x.CreatedByUser)
                .Where(x => x.EntityType == "STORE_TRANSFER_OUT" && x.EntityId == id)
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
            var entity = await EntityFrameworkQueryableExtensions
                .AsNoTracking<TransferHeader>(_context.TransferHeaders)
                .AsSplitQuery() // Recommended for heavy includes
                .Include(x => x.FromStore)
                .Include(x => x.ToStore)
                .Include(x => x.Company)
                .Include(x => x.Division)
                .Include(x => x.TransferDetails)
                    .ThenInclude(x => x.ItemStore)
                .Include(x => x.TransferDetails)
                    .ThenInclude(x => x.Item)
                    .ThenInclude(x => x.Uom)
                .Include(x => x.TransferDetails)
                    .ThenInclude(x => x.InventoryBatch)
                .FirstOrDefaultAsync(c => c.Id == id);

            // 3. Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Transfer record with ID {id} not found.");
            }

            // 4. Map Entity to DTO
            try
            {
                var readDto = _mapper.Map<StoreTransferReadDto>(entity);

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

        // Private Validation Method
        private async Task ValidateCreateDto(StoreTransferWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.FromStoreId))
                if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.FromStoreId))
                    throw new NotFoundException($"From Store with ID {dto.FromStoreId} not found.");

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.ToStoreId))
                if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.ToStoreId))
                    throw new NotFoundException($"To Store with ID {dto.ToStoreId} not found.");

            if (!await _context.ItemDivisions.AnyAsync(x => x.Id == dto.DivisionId))
                throw new NotFoundException($"Division with ID {dto.DivisionId} not found.");

            if (dto.ReasonCodeId != null)
            {
                var reasonCode = await _context.ReasonCodeMasters
                    .FirstOrDefaultAsync(x => x.Id == dto.ReasonCodeId);

                if (reasonCode == null)
                    throw new NotFoundException($"Reason Code with ID {dto.ReasonCodeId} not found.");

                // Specific business logic for store_transfer group
                if (reasonCode.ReasonGroup != "STORE_TRANSFER_OUT")
                {
                    throw new ValidationException(
                        $"Reason Code Group STORE_TRANSFER_OUT required. '{reasonCode.ReasonCodeDescription}' is for {reasonCode.ReasonGroup}."
                    );
                }
            }

            // ==========================
            // DETAIL VALIDATION
            // ==========================
            if (dto.TransferDetails.Any())
            {
                var requestedItemStoreIds = dto.TransferDetails
                    .Select(x => x.ItemStoreId)
                    .Distinct()
                    .ToList();

                var itemStores = await _context.ItemStoreMaps
                    .Include(x => x.Item)
                    .Where(x => requestedItemStoreIds.Contains(x.Id))
                    .ToListAsync();

                foreach (var detail in dto.TransferDetails)
                {
                    var itemStore = itemStores.FirstOrDefault(x => x.Id == detail.ItemStoreId);

                    if (itemStore == null)
                        throw new NotFoundException($"Item Store Mapping with ID {detail.ItemStoreId} not found.");

                    // Ensure item belongs to the header's store
                    if (itemStore.StoreId != dto.FromStoreId)
                    {
                        throw new ValidationException(
                            $"Item {itemStore.Item?.ItemDescriptionEn} does not belong to the selected store."
                        );
                    }
                }
            }
        }


        public async Task<StoreTransferReadDto> CreateAsync(StoreTransferWriteDto dto)
        {
            // 1. Validate Business Rules & Master Data
            await ValidateCreateDto(dto);

            // 2. Map DTO → Entity
            var payload = _mapper.Map<Models.TransferHeader>(dto);

            // 3. Set Audit & Default Fields
            payload.CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            payload.Status = "DRAFTED";

            // 4. Execute Database Transaction
            await ExecuteInTransactionAsync(async () =>
            {
                // Add header (EF tracks the TransferDetails collection automatically)
                _context.TransferHeaders.Add(payload);

                // Link ItemIds from ItemStoreMaps if necessary (similar to your Transfer logic)
                if (dto.TransferDetails.Any())
                {
                    var itemStoreIds = dto.TransferDetails.Select(x => x.ItemStoreId).ToList();
                    var itemStoreMaps = await Queryable
                        .Where<ItemStoreMap>(_context.ItemStoreMaps, x => itemStoreIds.Contains(x.Id))
                        .ToListAsync();

                    foreach (var detail in payload.TransferDetails)
                    {
                        var map = itemStoreMaps.FirstOrDefault(x => x.Id == detail.ItemStoreId);
                        if (map != null)
                        {
                            detail.ItemId = map.ItemId;
                        }
                    }
                }

                // 5. Save to Database
                await _context.SaveChangesAsync();

                // 6. Cache Management
                await _cacheService.DeleteByPrefixAsync("store_transfer:list:*");
                var readDto = _mapper.Map<StoreTransferReadDto>(payload);
                await _cacheService.SetObjectAsync($"store_transfer:{payload.Id}", readDto, TimeSpan.FromMinutes(10));
            });

            // 7. Return the single created record
            // Using GetByIdAsync ensures all navigation properties are loaded for the final response
            return await GetByIdAsync(payload.Id);
        }

        // Private Validation Method
        private async Task ValidateUpdateDto(int id, StoreTransferUpdateDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.FromStoreId))
                if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.FromStoreId))
                    throw new NotFoundException($"From Store with ID {dto.FromStoreId} not found.");

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.ToStoreId))
                if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.ToStoreId))
                    throw new NotFoundException($"To Store with ID {dto.ToStoreId} not found.");

            if (!await _context.ItemDivisions.AnyAsync(x => x.Id == dto.DivisionId))
                throw new NotFoundException($"Division with ID {dto.DivisionId} not found.");

            if (dto.ReasonCodeId != null)
            {
                var reasonCode = await _context.ReasonCodeMasters
                    .FirstOrDefaultAsync(x => x.Id == dto.ReasonCodeId);

                if (reasonCode == null)
                    throw new NotFoundException($"Reason Code with ID {dto.ReasonCodeId} not found.");

                // Specific business logic for store_transfer group
                if (reasonCode.ReasonGroup != "STORE_TRANSFER_OUT")
                {
                    throw new ValidationException(
                        $"Reason Code Group STORE_TRANSFER_OUT required. '{reasonCode.ReasonCodeDescription}' is for {reasonCode.ReasonGroup}."
                    );
                }
            }

            // ==========================
            // DETAIL VALIDATION
            // ==========================
            if (dto.TransferDetails.Any())
            {
                var requestedItemStoreIds = dto.TransferDetails
                    .Select(x => x.ItemStoreId)
                    .Distinct()
                    .ToList();

                var itemStores = await _context.ItemStoreMaps
                    .Include(x => x.Item)
                    .Where(x => requestedItemStoreIds.Contains(x.Id))
                    .ToListAsync();

                foreach (var detail in dto.TransferDetails)
                {
                    var itemStore = itemStores.FirstOrDefault(x => x.Id == detail.ItemStoreId);

                    if (itemStore == null)
                        throw new NotFoundException($"Item Store Mapping with ID {detail.ItemStoreId} not found.");

                    // Ensure item belongs to the header's store
                    if (itemStore.StoreId != dto.FromStoreId)
                    {
                        throw new ValidationException(
                            $"Item {itemStore.Item?.ItemDescriptionEn} does not belong to the selected store."
                        );
                    }
                }
            }
        }

        public async Task<StoreTransferReadDto> UpdateAsync(int id, StoreTransferUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await EntityFrameworkQueryableExtensions
                    .Include<TransferHeader, ICollection<TransferDetail>>(_context.TransferHeaders,
                        x => x.TransferDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Good Return with ID {id} not found");

                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================

                // DTO is the source of truth
                var dtoStoreIds = dto.TransferDetails
                    .Select(x => x.ItemStoreId)
                    .ToHashSet();

                // Get tracked children from payload
                var toRemove = payload.TransferDetails
                    .Where(x => !dtoStoreIds.Contains(x.ItemStoreId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.TransferDetails.RemoveRange(toRemove);


                // ============================
                // 4️⃣ Lookup data
                // ============================

                var requestedStoreIds = dtoStoreIds.ToList();

                var itemStores = await Queryable
                    .Where<ItemStoreMap>(_context.ItemStoreMaps, x => requestedStoreIds.Contains(x.Id))
                    .ToDictionaryAsync(x => x.Id);


                // ============================
                // 5️⃣ UPDATE / INSERT
                // ============================

                foreach (var dtoDetail in dto.TransferDetails)
                {
                    var existing = payload.TransferDetails
                        .FirstOrDefault(x => x.ItemStoreId == dtoDetail.ItemStoreId);

                    var itemStore = itemStores[dtoDetail.ItemStoreId];


                    if (existing != null)
                    {
                        // UPDATE
                        existing.Qty = dtoDetail.Qty;
                        existing.BatchNo = dtoDetail.BatchNo;
                        existing.ExpiryDate = dtoDetail.ExpiryDate;
                    }
                    else
                    {
                        // INSERT
                        payload.TransferDetails.Add(new TransferDetail()
                        {
                            ItemStoreId = dtoDetail.ItemStoreId,
                            Qty = dtoDetail.Qty,
                            ItemId = itemStore.ItemId,
                            BatchNo = dtoDetail.BatchNo,
                            ExpiryDate = dtoDetail.ExpiryDate
                        });
                    }
                }

                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("store_transfer:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<StoreTransferReadDto> SubmitStatusAsync(int id, StoreTransferStatusUpdateDto dto)
        {
            var userId = _currentUserService.UserId ?? null; // get authenticated user as int
            var userMaster = await Queryable
                .Where<UserMaster>(_context.UserMasters, u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
            {
                throw new ValidationException($"Employee {userId} not found.");
            }

            int dbUserId = userMaster.Id;


            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.TransferHeaders.Include(x => x.TransferDetails).FirstOrDefaultAsync();

                if (payload == null)
                    throw new NotFoundException($"Transfer with ID {id} not found");

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException($"Transfer {payload.TransferNumber} is already submitted.");
                }

                payload.Status = "SUBMITTED";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "STORE_TRANSFER_OUT",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "SUBMIT",
                    remark:
                    $"Transfer with number {payload.TransferNumber} has been submitted by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                );

            /////////////////////STOCK ON DISPOSAL ALLOCATION////////////


            var itemIds = payload.TransferDetails.Select(x => x.ItemId).Distinct().ToList();

            var itemCosts = await InventoryHelper.GetUnitCostAsync(_context, itemIds);

            foreach (var dt in payload.TransferDetails)
            {
                    if (!itemCosts.TryGetValue(dt.ItemId, out var currentCost))
                    {
                        throw new ValidationException(
                            $"Current cost not found for ItemId {dt.ItemId}"
                        );
                    }


                    await _context.Database.ExecuteSqlRawAsync (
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
                      new NpgsqlParameter("p_company_id", payload.CompanyId),
                      new NpgsqlParameter("p_store_id", payload.FromStoreId),
                      new NpgsqlParameter("p_item_id", dt.ItemId),
                      new NpgsqlParameter("p_qty", dt.Qty),
                      new NpgsqlParameter("p_unit_cost", currentCost),
                      new NpgsqlParameter("p_transaction_type", "IN"),
                      new NpgsqlParameter("p_reference_type", "TRANSFER_OUT"),
                      new NpgsqlParameter("p_reference_id", payload.Id),
                      new NpgsqlParameter("p_line_reference_id", dt.Id),
                      new NpgsqlParameter("p_batch_id", (object?)dt.InventoryBatchId ?? DBNull.Value),
                      new NpgsqlParameter("p_batch_no", (object?)dt.BatchNo ?? DBNull.Value),
                      new NpgsqlParameter("p_expiry_date", (object?)dt.ExpiryDate ?? DBNull.Value),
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
                         new NpgsqlParameter("p_company_id", payload.CompanyId),
                         new NpgsqlParameter("p_store_id", payload.FromStoreId),
                         new NpgsqlParameter("p_item_id", dt.ItemId),
                         new NpgsqlParameter("p_qty", dt.Qty),
                         new NpgsqlParameter("p_unit_cost", currentCost),
                         new NpgsqlParameter("p_transaction_type", "OUT"),
                         new NpgsqlParameter("p_reference_type", "TRANSFER_OUT"),
                         new NpgsqlParameter("p_reference_id", payload.Id),
                         new NpgsqlParameter("p_line_reference_id", dt.Id),
                         new NpgsqlParameter("p_batch_id", (object?)dt.InventoryBatchId ?? DBNull.Value),
                         new NpgsqlParameter("p_batch_no", (object?)dt.BatchNo ?? DBNull.Value),
                         new NpgsqlParameter("p_expiry_date", (object?)dt.ExpiryDate ?? DBNull.Value),
                         new NpgsqlParameter("p_stock_type", "QTY_ON_HAND")
                     );





                }

            // SAVE ONCE
            await _context.SaveChangesAsync();


            await RelationalDatabaseFacadeExtensions.ExecuteSqlRawAsync(_context.Database,
                "SELECT fn_workflow_create(@module, @id, @userId, @remark)",
                new NpgsqlParameter("module", "STORE_TRANSFER_OUT"),
                new NpgsqlParameter("id", payload.Id),
                new NpgsqlParameter("userId", dbUserId),
                new NpgsqlParameter("remark", dto.Remark)
            );


                // Clear cache
                await _cacheService.DeleteByPrefixAsync("store_transfer:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<StoreTransferReadDto> ApproveStatusAsync(int id, StoreTransferStatusUpdateDto dto)
        {
            await ExecuteInTransactionAsync(async () =>
            {
                var userId = _currentUserService.UserId ?? null; // get authenticated user as int
                // This will hold the internal DB ID (int) if found.
                var userMaster = await Queryable
                    .Where<UserMaster>(_context.UserMasters, u => u.EmployeeId == userId)
                    .Select(u => new { u.Id, u.EmployeeId, u.Username })
                    .FirstOrDefaultAsync();

                if (userMaster == null)
                {
                    throw new ValidationException($"Employee {userId} not found.");
                }

                int dbUserId = userMaster.Id;


                // 1️⃣ Load header WITH details
                var payload = await EntityFrameworkQueryableExtensions
                    .Include<TransferHeader, ICollection<TransferDetail>>(_context.TransferHeaders,
                        x => x.TransferDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Transfer with ID {id} not found");

                if (payload.Status != "SUBMITTED")
                {
                    throw new ValidationException(
                        $"Transfer {payload.TransferNumber} has already been approved or has not been submitted yet.");
                }

                // 2️⃣ Call workflow approve
                bool isFinal;
                await using (var command = RelationalDatabaseFacadeExtensions.GetDbConnection(_context.Database)
                                 .CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_approve(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "STORE_TRANSFER_OUT"));
                    command.Parameters.Add(new NpgsqlParameter("id", id));
                    command.Parameters.Add(new NpgsqlParameter("userId", dbUserId));
                    command.Parameters.Add(new NpgsqlParameter("remark", dto.Remark));
                    if (command.Connection.State != ConnectionState.Open)
                        await command.Connection.OpenAsync();

                    isFinal = (bool)await command.ExecuteScalarAsync();
                }

                // 3️⃣ NOT FINAL → STOP HERE
                if (!isFinal)
                {
                    await WorkflowHistoryHelper.AddAsync(
                        _context,
                        _httpContextAccessor,
                        entityType: "STORE_TRANSFER_OUT",
                        entityId: payload.Id,
                        status: "SUBMITTED",
                        action: "APPROVE",
                        remark:
                        $"Transfer {payload.TransferNumber} has been approved by {userMaster.Username} (step approval){(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                    );

                    await _context.SaveChangesAsync();
                }

                if (isFinal)
                {
                    payload.Status = "APPROVED";

                    var itemStoreIds = payload.TransferDetails
                        .Select(x => x.ItemStoreId)
                        .ToHashSet();

                    var itemIds = await Queryable
                        .Where<ItemStoreMap>(_context.ItemStoreMaps, x => itemStoreIds.Contains(x.Id))
                        .Select(x => x.ItemId)
                        .ToListAsync();

                    var itemStoreMaps = await Queryable
                        .Where<ItemStoreMap>(_context.ItemStoreMaps, x => itemStoreIds.Contains(x.Id))
                        .ToListAsync();

                    var costs = await InventoryHelper.GetUnitCostAsync(_context, itemIds);

                    foreach (var dt in payload.TransferDetails)
                    {
                        var itemStoreMap = itemStoreMaps.FirstOrDefault(x => x.Id == dt.ItemStoreId);
                        if (itemStoreMap == null)
                        {
                            throw new NotFoundException(
                                $"Item Store Map ID {dt.ItemStoreId} not found.");
                        }

                        if (!costs.TryGetValue(itemStoreMap.ItemId, out var currentCost))
                        {
                            throw new ValidationException(
                                $"Current cost not found for ItemId {itemStoreMap.ItemId}"
                            );
                        }


                        bool batchNumberIsLong = long.TryParse(dt.BatchNo, out long batchNumber);

                      
                    }

                    await WorkflowHistoryHelper.AddAsync(
                        _context,
                        _httpContextAccessor,
                        entityType: "STORE_TRANSFER_OUT",
                        entityId: payload.Id,
                        status: "SUBMITTED",
                        action: "APPROVE",
                        remark:
                        $"Transfer {payload.TransferNumber} has been approved by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                    );

                    // SAVE ONCE
                    await _context.SaveChangesAsync();


                    await _cacheService.DeleteByPrefixAsync("store_transfer:list:*");
                }

                // Clear cache
            });

            return await GetByIdAsync(id);
        }

        public async Task<StoreTransferReadDto> RejectStatusAsync(int id, StoreTransferStatusUpdateDto dto)
        {
            await ExecuteInTransactionAsync(async () =>
            {
                var userId = _currentUserService.UserId ?? null; // get authenticated user as int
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
                var payload = await _context.TransferHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Transfer with ID {id} not found");

                if (payload.Status != "SUBMITTED")
                {
                    throw new ValidationException(
                        $"Transfer {payload.TransferNumber} has already been approved or has not been submitted yet.");
                }

                payload.Status = "REJECTED";

                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_reject(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "STORE_TRANSFER_OUT"));
                    command.Parameters.Add(new NpgsqlParameter("id", id));
                    command.Parameters.Add(new NpgsqlParameter("userId", dbUserId));
                    command.Parameters.Add(new NpgsqlParameter("remark", dto.Remark));

                    if (command.Connection.State != ConnectionState.Open)
                        await command.Connection.OpenAsync();

                    await command.ExecuteScalarAsync(); // returns TRUE, not needed
                }

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "STORE_TRANSFER_OUT",
                    entityId: payload.Id,
                    status: "REJECTED",
                    action: "REJECT",
                    remark:
                    $"Transfer with number {payload.TransferNumber} has been rejected by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                );

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("store_transfer:list:*");
            });

            return await GetByIdAsync(id);
        }
    }
}