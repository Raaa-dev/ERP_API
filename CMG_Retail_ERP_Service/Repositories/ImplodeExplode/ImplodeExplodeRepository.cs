
using System.Data;
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ImplodeExplode.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;



namespace CMG_Retail_ERP_Service.Repositories.ImplodeExplode
{
    public class ImplodeExplodeRepository : BaseRepository, IImplodeExplodeRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ICurrentUserService _currentUserService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public ImplodeExplodeRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor,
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

        private string CreateCacheKey(string search, PaginationFilter pageFilter, ImplodeExplodeFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"implode_explode:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "implode_explode:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<ImplodeExplodeReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ImplodeExplodeFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<ImplodeExplodeReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.ImplodeExplodeHeaders
                    .Include(x => x.Store)
                    .Include(x => x.Company)
                    .Include(x => x.ReasonCode)
                    .Include(x => x.BomItem)
                    .Include(x => x.CreatedByUser)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.DocumentNumber).ToLower().Contains(val));
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }


                if (filter.StoreId != null)
                {
                    queryable = queryable.Where(x => x.StoreId == filter.StoreId);
                }

                if (filter.ReasonCodeId != null)
                {
                    queryable = queryable.Where(x => x.ReasonCodeId == filter.ReasonCodeId);
                }

                if (filter.DocumentNumber != null)
                {
                    queryable = queryable.Where(x => x.DocumentNumber == filter.DocumentNumber);
                }

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.PrepackItem != null)
                {
                    var itemMaster = await _context.ItemMasters.Where(x => x.ItemType == "BOM").Where(x => (x.ItemDescriptionEn).ToLower().Contains(filter.PrepackItem)).Select(x => x.Id).ToListAsync();

                    queryable = queryable.Where(x => itemMaster.Contains(x.BomItemId));
                }

                if (filter.CreatedByUserId != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedByUserId);
                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<ImplodeExplodeReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<ImplodeExplodeReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<ImplodeExplodeReadDto> GetByIdAsync(int id)
        {
            var histories = await _context.WorkflowStatusHistories
                .Include(x => x.CreatedByUser)
                .Where(x => x.EntityType == "IMPLODE_EXPLODE"
                         && x.EntityId == id)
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

            var entity = await _context.ImplodeExplodeHeaders
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.Company)
                .Include(x => x.Store)
                .Include(x => x.ReasonCode)
                .Include(x => x.ImplodeExplodeDetails)
                    .ThenInclude(x => x.InnerItem)
                .Include(x => x.ImplodeExplodeDetails)
                    .ThenInclude(x => x.InventoryBatch)
                .Include(x => x.BomItemStore)
                .Include(x => x.BomItem)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
                throw new NotFoundException($"Implode Explode with ID {id} not found.");

            var readDto = _mapper.Map<ImplodeExplodeReadDto>(entity);

            readDto.WorkflowStatusHistories = histories;

            // ✅ Add stock on hand for edit/view details
            var itemIds = entity.ImplodeExplodeDetails
                .Where(x => x.InnerItemId != null)
                .Select(x => x.InnerItemId)
                .Distinct()
                .ToList();

            if (entity.StoreId != null && itemIds.Any())
            {
                var stockDict = await InventoryHelper.GetRemainingStockQtyAsync(
                    _context,
                    itemIds,
                    entity.StoreId
                );

                foreach (var detail in readDto.ImplodeExplodeDetails)
                {
                    if (detail.InnerItemId != null)
                    {
                        detail.QtyOnHand = stockDict.TryGetValue(detail.InnerItemId, out var qty)
                            ? qty
                            : 0;
                    }

                    if (detail.InnerItem != null)
                    {
                        detail.InnerItem.QtyOnHand = stockDict.TryGetValue(detail.InnerItem.Id, out var qty)
                            ? qty
                            : 0;
                    }
                }
            }

            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(ImplodeExplodeWriteDto dto)
        {
            //if (!await _context.CompanyMasters.AnyAsync(x => x.Id == dto.CompanyId))
            //    throw new NotFoundException($"Company with ID {dto.CompanyId} not found.");

            var itemStoreMap = await _context.ItemStoreMaps.FirstOrDefaultAsync(x => x.Id == dto.BomItemStoreId);

            if(itemStoreMap == null)
            {
                throw new NotFoundException($"Item Store Map with id {dto.BomItemStoreId} not found.");

            }

            var itemMaster = await _context.ItemMasters.FirstOrDefaultAsync(x => x.Id == itemStoreMap.ItemId);

            if (itemMaster == null)
            {
                throw new NotFoundException($"Item Master with store map id {itemStoreMap.ItemId} not found.");

            }


            if (itemMaster.ItemType != "BOM")
            {
                throw new ValidationException(
                    $"BOM item required. '{itemMaster.ItemDescriptionEn}' is not BOM."
                );
            }


            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");

            var reasonCodeMaster = await _context.ReasonCodeMasters.FirstOrDefaultAsync(x => x.Id == dto.ReasonCodeId);

            if (reasonCodeMaster == null)
                throw new NotFoundException($"Reason Code with ID {dto.ReasonCodeId} not found.");

            if(reasonCodeMaster.ReasonGroup != "IMPLODE_EXPLODE")
            {
                throw new ValidationException(
                   $"Reason Code Group IMPLODE_EXPLODE required. ' {reasonCodeMaster.ReasonCodeDescription}' is not IMPLODE_EXPLODE."
               );
            }

        }


        public async Task<ImplodeExplodeReadDto> CreateAsync(ImplodeExplodeWriteDto dto)
        {
            await ValidateCreateDto(dto);

            Models.ImplodeExplodeHeader payload = null!;

            await ExecuteInTransactionAsync(async () =>
            {
                var storeMaster = await _context.StoreMasters
                    .FirstOrDefaultAsync(x => x.Id == dto.StoreId);

                if (storeMaster == null)
                    throw new NotFoundException($"Store master with id {dto.StoreId} not found.");

                var bomItemStore = await _context.ItemStoreMaps
                    .FirstOrDefaultAsync(x => x.Id == dto.BomItemStoreId);

                if (bomItemStore == null)
                    throw new NotFoundException($"Item Store Map not found for ID {dto.BomItemStoreId}.");

                var itemGeneral = await _context.ItemComponentMaps
                    .Where(x => x.ItemId == bomItemStore.ItemId)
                    .ToListAsync();

                if (!itemGeneral.Any())
                    throw new ValidationException("Implode Explode general item is required.");

                var componentItemIds = itemGeneral
                    .Select(x => x.ComponentItemId)
                    .Distinct()
                    .ToList();

                var itemStores = await _context.ItemStoreMaps
                    .Where(x => x.StoreId == dto.StoreId)
                    .Where(x => componentItemIds.Contains(x.ItemId))
                    .ToListAsync();

                var itemMasters = await _context.ItemMasters
                    .Where(x => componentItemIds.Contains(x.Id))
                    .ToListAsync();

                var costs = await InventoryHelper.GetUnitCostAsync(_context, componentItemIds);

                var detailDtos = dto.ImplodeExplodeDetails ?? new List<ImplodeExplodeDetailWriteDto>();

                payload = new Models.ImplodeExplodeHeader
                {
                    StoreId = dto.StoreId,
                    CompanyId = storeMaster.CompanyId,
                    BomItemStoreId = bomItemStore.Id,
                    BomItemId = bomItemStore.ItemId,
                    BomQty = dto.BomQty,
                    ReasonCodeId = dto.ReasonCodeId,
                    Remark = dto.Remark,
                    BatchNo = dto.BatchNo,
                    ExpiryDate = dto.ExpiryDate,
                };

                await _context.ImplodeExplodeHeaders.AddAsync(payload);
                await _context.SaveChangesAsync();

                var toInsert = new List<ImplodeExplodeDetail>();

                foreach (var ig in itemGeneral)
                {
                    var generalItemStore = itemStores
                        .FirstOrDefault(x => x.ItemId == ig.ComponentItemId);

                    if (generalItemStore == null)
                        throw new NotFoundException($"Item Store Map not found for inner Item ID {ig.ComponentItemId}.");

                    var itemMaster = itemMasters
                        .FirstOrDefault(x => x.Id == ig.ComponentItemId);

                    if (itemMaster == null)
                        throw new NotFoundException($"Item Master not found for inner Item ID {ig.ComponentItemId}.");

                    if (!costs.TryGetValue(ig.ComponentItemId, out var currentCost))
                        throw new ValidationException($"Current cost not found for ItemId {ig.ComponentItemId}");

                    var detailDto = detailDtos
                        .FirstOrDefault(x => x.InnerItemId == ig.ComponentItemId);

                    var innerQty = Math.Ceiling((ig.RequiredQty * dto.BomQty) * 100m) / 100m;

                    if (itemMaster.BatchControlItem == "BATCH_CONTROL")
                    {
                        if (detailDto == null || detailDto.InventoryBatchId == null)
                            throw new ValidationException($"Batch is required for item {itemMaster.ItemCode}.");

                        var inventoryBatch = await _context.InventoryBatches
                            .FirstOrDefaultAsync(x =>
                                x.Id == detailDto.InventoryBatchId &&
                                x.ItemId == ig.ComponentItemId &&
                                x.StoreId == dto.StoreId);

                        if (inventoryBatch == null)
                            throw new ValidationException($"Invalid batch selected for item {itemMaster.ItemCode}.");

                        toInsert.Add(new ImplodeExplodeDetail
                        {
                            ImplodeExplodeId = payload.Id,
                            GeneralItemStoreId = generalItemStore.Id,
                            MasterQty = ig.RequiredQty,
                            InnerQty = innerQty,
                            InnerItemId = ig.ComponentItemId,
                            UnitCost = currentCost,
                            TotalCost = currentCost * innerQty,
                            InventoryBatchId = inventoryBatch.Id,
                            BatchNo = inventoryBatch.BatchNo,
                            ExpiryDate = inventoryBatch.ExpiryDate,
                        });
                    }
                    else
                    {
                        toInsert.Add(new ImplodeExplodeDetail
                        {
                            ImplodeExplodeId = payload.Id,
                            GeneralItemStoreId = generalItemStore.Id,
                            MasterQty = ig.RequiredQty,
                            InnerQty = innerQty,
                            InnerItemId = ig.ComponentItemId,
                            UnitCost = currentCost,
                            TotalCost = currentCost * innerQty,
                            InventoryBatchId = null,
                            BatchNo = null,
                            ExpiryDate = null,
                        });
                    }
                }

                await _context.ImplodeExplodeDetails.AddRangeAsync(toInsert);
                await _context.SaveChangesAsync();

                const string ListCachePrefix = "implode_explode:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

            if (payload == null)
                throw new InternalServerException("Internal error: object was not created after commit.");

            return await GetByIdAsync(payload.Id);
        }

        private async Task ValidateUpdateDto(ImplodeExplodeUpdateDto dto)
        {
            //if (!await _context.CompanyMasters.AnyAsync(x => x.Id == dto.CompanyId))
            //    throw new NotFoundException($"Company with ID {dto.CompanyId} not found.");

            var itemStoreMap = await _context.ItemStoreMaps.FirstOrDefaultAsync(x => x.Id == dto.BomItemStoreId);

            if (itemStoreMap == null)
            {
                throw new NotFoundException($"Item Store Map with id {dto.BomItemStoreId} not found.");

            }

            var itemMaster = await _context.ItemMasters.FirstOrDefaultAsync(x => x.Id == itemStoreMap.ItemId);

            if (itemMaster == null)
            {
                throw new NotFoundException($"Item Master with store map id {itemStoreMap.ItemId} not found.");

            }


            if (itemMaster.ItemType != "BOM")
            {
                throw new ValidationException(
                    $"BOM item required. '{itemMaster.ItemDescriptionEn}' is not BOM."
                );
            }


            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");

            var reasonCodeMaster = await _context.ReasonCodeMasters.FirstOrDefaultAsync(x => x.Id == dto.ReasonCodeId);

            if (reasonCodeMaster == null)
                throw new NotFoundException($"Reason Code with ID {dto.ReasonCodeId} not found.");

            if (reasonCodeMaster.ReasonGroup != "IMPLODE_EXPLODE")
            {
                throw new ValidationException(
                   $"Reason Code Group IMPLODE_EXPLODE required. ' {reasonCodeMaster.ReasonCodeDescription}' is not IMPLODE_EXPLODE."
               );
            }

        }

        public async Task<ImplodeExplodeReadDto> UpdateAsync(int id, ImplodeExplodeUpdateDto dto)
        {
            await ValidateUpdateDto(dto);

            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.ImplodeExplodeHeaders
                    .Include(x => x.ImplodeExplodeDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Implode Explode with ID {id} not found");

                if (payload.Status != "DRAFTED")
                    throw new ValidationException(
                        $"Implode Explode {payload.DocumentNumber} has already been effected and cannot be edited."
                    );

                var storeMaster = await _context.StoreMasters
                    .FirstOrDefaultAsync(x => x.Id == dto.StoreId);

                if (storeMaster == null)
                    throw new NotFoundException($"Store master with id {dto.StoreId} not found.");

                var bomItemStore = await _context.ItemStoreMaps
                    .FirstOrDefaultAsync(x => x.Id == dto.BomItemStoreId);

                if (bomItemStore == null)
                    throw new NotFoundException($"Item Store Map not found for ID {dto.BomItemStoreId}.");

                var itemGeneral = await _context.ItemComponentMaps
                    .Where(x => x.ItemId == bomItemStore.ItemId)
                    .ToListAsync();

                if (!itemGeneral.Any())
                    throw new ValidationException("Implode Explode general item is required.");

                var componentItemIds = itemGeneral
                    .Select(x => x.ComponentItemId)
                    .Distinct()
                    .ToList();

                var itemStores = await _context.ItemStoreMaps
                    .Where(x => x.StoreId == dto.StoreId)
                    .Where(x => componentItemIds.Contains(x.ItemId))
                    .ToListAsync();

                var itemMasters = await _context.ItemMasters
                    .Where(x => componentItemIds.Contains(x.Id))
                    .ToListAsync();

                var costs = await InventoryHelper.GetUnitCostAsync(_context, componentItemIds);

                var detailDtos = dto.ImplodeExplodeDetails ?? new List<ImplodeExplodeDetailWriteDto>();

                // ✅ update header only
                payload.StoreId = dto.StoreId;
                payload.CompanyId = storeMaster.CompanyId;
                payload.BomItemStoreId = bomItemStore.Id;
                payload.BomItemId = bomItemStore.ItemId;
                payload.BomQty = dto.BomQty;
                payload.ReasonCodeId = dto.ReasonCodeId;
                payload.Remark = dto.Remark;
                payload.BatchNo = dto.BatchNo;
                payload.ExpiryDate = dto.ExpiryDate;

                // ✅ remove old details and recreate from current BOM setup
                if (payload.ImplodeExplodeDetails.Any())
                {
                    _context.ImplodeExplodeDetails.RemoveRange(payload.ImplodeExplodeDetails);
                    await _context.SaveChangesAsync();
                }

                var toInsert = new List<ImplodeExplodeDetail>();

                foreach (var ig in itemGeneral)
                {
                    var generalItemStore = itemStores
                        .FirstOrDefault(x => x.ItemId == ig.ComponentItemId);

                    if (generalItemStore == null)
                        throw new NotFoundException($"General Item Store Map not found for inner Item ID {ig.ComponentItemId}.");

                    var itemMaster = itemMasters
                        .FirstOrDefault(x => x.Id == ig.ComponentItemId);

                    if (itemMaster == null)
                        throw new NotFoundException($"Item Master not found for inner Item ID {ig.ComponentItemId}.");

                    if (!costs.TryGetValue(ig.ComponentItemId, out var currentCost))
                        throw new ValidationException($"Current cost not found for ItemId {ig.ComponentItemId}");

                    var detailDto = detailDtos
                        .FirstOrDefault(x => x.InnerItemId == ig.ComponentItemId);

                    var innerQty = Math.Ceiling((ig.RequiredQty * dto.BomQty) * 100m) / 100m;

                    if (itemMaster.BatchControlItem == "BATCH_CONTROL")
                    {
                        if (detailDto == null || detailDto.InventoryBatchId == null)
                            throw new ValidationException($"Batch is required for item {itemMaster.ItemCode}.");

                        var inventoryBatch = await _context.InventoryBatches
                            .FirstOrDefaultAsync(x =>
                                x.Id == detailDto.InventoryBatchId &&
                                x.ItemId == ig.ComponentItemId &&
                                x.StoreId == dto.StoreId);

                        if (inventoryBatch == null)
                            throw new ValidationException($"Invalid batch selected for item {itemMaster.ItemCode}.");

                        toInsert.Add(new ImplodeExplodeDetail
                        {
                            ImplodeExplodeId = payload.Id,
                            GeneralItemStoreId = generalItemStore.Id,
                            MasterQty = ig.RequiredQty,
                            InnerQty = innerQty,
                            InnerItemId = ig.ComponentItemId,
                            UnitCost = currentCost,
                            TotalCost = currentCost * innerQty,
                            InventoryBatchId = inventoryBatch.Id,
                            BatchNo = inventoryBatch.BatchNo,
                            ExpiryDate = inventoryBatch.ExpiryDate,
                        });
                    }
                    else
                    {
                        toInsert.Add(new ImplodeExplodeDetail
                        {
                            ImplodeExplodeId = payload.Id,
                            GeneralItemStoreId = generalItemStore.Id,
                            MasterQty = ig.RequiredQty,
                            InnerQty = innerQty,
                            InnerItemId = ig.ComponentItemId,
                            UnitCost = currentCost,
                            TotalCost = currentCost * innerQty,
                            InventoryBatchId = null,
                            BatchNo = null,
                            ExpiryDate = null,
                        });
                    }
                }

                await _context.ImplodeExplodeDetails.AddRangeAsync(toInsert);
                await _context.SaveChangesAsync();

                const string ListCachePrefix = "implode_explode:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

            return await GetByIdAsync(id);
        }
        public async Task<ImplodeExplodeReadDto> ImplodeStatusAsync(int id, ImplodeExplodeUpdateStatusDto dto)
        {

            await ExecuteInTransactionAsync(async () =>
            {
                var userId = _currentUserService.UserId ?? null; // get authenticated user as int
                var userMaster = await _context.UserMasters
                   .Where(u => u.EmployeeId == userId)
                   .Select(u => new
                   {
                       u.Id,
                       u.EmployeeId,
                       u.Username
                   })
                   .FirstOrDefaultAsync();

                if (userMaster == null)
                {
                    throw new ValidationException($"Employee {userId} not found.");
                }

                int dbUserId = userMaster.Id;


                // 1️⃣ Load header WITH details
                var payload = await _context.ImplodeExplodeHeaders
                    .Include(x => x.ImplodeExplodeDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Implode Explode with ID {id} not found");

                if (payload.Status == "IMPLODED")
                {
                    throw new ValidationException(
                        $"Implode Explode {payload.DocumentNumber} has already been IMPLODED.");
                }

                payload.Status = "IMPLODED";


                await WorkflowHistoryHelper.AddAsync(
                   _context,
                    _httpContextAccessor,
                    entityType: "IMPLODE_EXPLODE",
                    entityId: payload.Id,
                    status: "IMPLODED",
                    action: "APPROVE",
                    remark: $"Implode Explode with number {payload.DocumentNumber} has been IMPLODED by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );


                //STOCK CONTROL//


                //UPDATE STOCK FOR LOCAL SUPPLIER
                //ADD TO STOCK MOVEMENT


                var itemIds = payload.ImplodeExplodeDetails
                  .Select(x => x.InnerItemId)
                  .ToList();

                var innerItemcosts = await InventoryHelper.GetUnitCostAsync(_context, itemIds);


                ///Deduct stock from inner item

              

                foreach (var ied in payload.ImplodeExplodeDetails)
                {
                    if (!innerItemcosts.TryGetValue(ied.InnerItemId, out var currentCost))
                    {
                        throw new ValidationException(
                            $"Current cost not found for ItemId {ied.InnerItemId}"
                        );
                    }

                    /////DEDUCT STOCK FROM STOCK ON HAND/////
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
                       new NpgsqlParameter("p_store_id", payload.StoreId),
                       new NpgsqlParameter("p_item_id", ied.InnerItemId),
                       new NpgsqlParameter("p_qty", ied.InnerQty),
                       new NpgsqlParameter("p_unit_cost", currentCost),
                       new NpgsqlParameter("p_transaction_type", "OUT"),
                       new NpgsqlParameter("p_reference_type", "IMPLODE"),
                       new NpgsqlParameter("p_reference_id", payload.Id),
                       new NpgsqlParameter("p_line_reference_id", ied.Id),
                       new NpgsqlParameter("p_batch_id", (object?)ied.InventoryBatchId ?? DBNull.Value),
                       new NpgsqlParameter("p_batch_no", (object?)ied.BatchNo ?? DBNull.Value),
                       new NpgsqlParameter("p_expiry_date", (object?)ied.ExpiryDate ?? DBNull.Value),
                       new NpgsqlParameter("p_stock_type", "QTY_ON_HAND")
                   );


                    


                }


                ///Add stock to BOM Item
                var bomIds = new List<int> { payload.BomItemId };

                var bomItemCosts = await InventoryHelper.GetUnitCostAsync(_context, bomIds);

                var itemCost = bomItemCosts[payload.BomItemId];

                /////ADD BOM STOCK ON HAND/////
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
                   new NpgsqlParameter("p_store_id", payload.StoreId),
                   new NpgsqlParameter("p_item_id", payload.BomItemId),
                   new NpgsqlParameter("p_qty", payload.BomQty),
                   new NpgsqlParameter("p_unit_cost", itemCost),
                   new NpgsqlParameter("p_transaction_type", "IN"),
                   new NpgsqlParameter("p_reference_type", "BOM"),
                   new NpgsqlParameter("p_reference_id", payload.Id),
                   new NpgsqlParameter("p_line_reference_id", payload.Id),
                   new NpgsqlParameter("p_batch_id", DBNull.Value),
                   new NpgsqlParameter("p_batch_no", (object?)payload.BatchNo ?? DBNull.Value),
                   new NpgsqlParameter("p_expiry_date", (object?)payload.ExpiryDate ?? DBNull.Value),
                   new NpgsqlParameter("p_stock_type", "QTY_ON_HAND")
               );

                


                // SAVE ONCE
            await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("implode_explode:list:*");
            });

            return await GetByIdAsync(id);


        }

        public async Task<ImplodeExplodeReadDto> ExplodeStatusAsync(int id, ImplodeExplodeUpdateStatusDto dto)
        {

            await ExecuteInTransactionAsync(async () =>
            {
                var userId = _currentUserService.UserId ?? null; // get authenticated user as int
                var userMaster = await _context.UserMasters
                   .Where(u => u.EmployeeId == userId)
                   .Select(u => new
                   {
                       u.Id,
                       u.EmployeeId,
                       u.Username
                   })
                   .FirstOrDefaultAsync();

                if (userMaster == null)
                {
                    throw new ValidationException($"Employee {userId} not found.");
                }

                int dbUserId = userMaster.Id;


                // 1️⃣ Load header WITH details
                var payload = await _context.ImplodeExplodeHeaders
                    .Include(x => x.BomItem)
                    .Include(x => x.ImplodeExplodeDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Implode Explode with ID {id} not found");

                if (payload.Status == "EXPLODED")
                {
                    throw new ValidationException(
                        $"Implode Explode {payload.DocumentNumber} has already been EXPLODED.");
                }

                payload.Status = "EXPLODED";


                await WorkflowHistoryHelper.AddAsync(
                   _context,
                    _httpContextAccessor,
                    entityType: "IMPLODE_EXPLODE",
                    entityId: payload.Id,
                    status: "EXPLODED",
                    action: "APPROVE",
                    remark: $"Implode Explode with number {payload.DocumentNumber} has been EXPLODED by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );


                //UPDATE STOCK FOR LOCAL SUPPLIER
                //ADD TO STOCK MOVEMENT


                var itemIds = payload.ImplodeExplodeDetails
                  .Select(x => x.InnerItemId)
                  .ToList();

                var innerItemcosts = await InventoryHelper.GetUnitCostAsync(_context, itemIds);


                ///Add stock back to inner item
                foreach (var ied in payload.ImplodeExplodeDetails)
                {


                    if (!innerItemcosts.TryGetValue(ied.InnerItemId, out var currentCost))
                    {
                        throw new ValidationException(
                            $"Current cost not found for ItemId {ied.InnerItemId}"
                        );
                    }

                    /////ADD STOCK ON HAND BACK TO INNER ITEM/////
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
                       new NpgsqlParameter("p_store_id", payload.StoreId),
                       new NpgsqlParameter("p_item_id", ied.InnerItemId),
                       new NpgsqlParameter("p_qty", ied.InnerQty),
                       new NpgsqlParameter("p_unit_cost", currentCost),
                       new NpgsqlParameter("p_transaction_type", "IN"),
                       new NpgsqlParameter("p_reference_type", "IMPLODE"),
                       new NpgsqlParameter("p_reference_id", payload.Id),
                       new NpgsqlParameter("p_line_reference_id", ied.Id),
                       new NpgsqlParameter("p_batch_id", (object?)ied.InventoryBatchId ?? DBNull.Value),
                       new NpgsqlParameter("p_batch_no", (object?)ied.BatchNo ?? DBNull.Value),
                       new NpgsqlParameter("p_expiry_date", (object?)ied.ExpiryDate ?? DBNull.Value),
                       new NpgsqlParameter("p_stock_type", "QTY_ON_HAND")
                   );


                    

                }


                ///Deduct stock from BOM Item
                var bomIds = new List<int> { payload.BomItemId };

                var bomItemCosts = await InventoryHelper.GetUnitCostAsync(_context, bomIds);

                var itemCost = bomItemCosts[payload.BomItemId];

                long? batchId = null;
                if (payload.BomItem.BatchControlItem == "BATCH_CONTROL")
                {
                    var batch = await _context.InventoryBatches.FirstOrDefaultAsync(x => x.BatchNo == payload.BatchNo);

                    if (batch != null)
                    {
                        batchId = batch?.Id ?? null;
                    }
                 
                }

                /////DEDUCT STOCK FROM STOCK ON HAND BOM/////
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
                   new NpgsqlParameter("p_store_id", payload.StoreId),
                   new NpgsqlParameter("p_item_id", payload.BomItemId),
                   new NpgsqlParameter("p_qty", payload.BomQty),
                   new NpgsqlParameter("p_unit_cost", itemCost),
                   new NpgsqlParameter("p_transaction_type", "OUT"),
                   new NpgsqlParameter("p_reference_type", "BOM"),
                   new NpgsqlParameter("p_reference_id", payload.Id),
                   new NpgsqlParameter("p_line_reference_id", payload.Id),
                   new NpgsqlParameter("p_batch_id", batchId.HasValue ? batchId.Value : DBNull.Value),
                   new NpgsqlParameter("p_batch_no", (object?)payload.BatchNo ?? DBNull.Value),
                   new NpgsqlParameter("p_expiry_date", (object?)payload.ExpiryDate ?? DBNull.Value),
                   new NpgsqlParameter("p_stock_type", "QTY_ON_HAND")
               );

                

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("implode_explode:list:*");
            });

            return await GetByIdAsync(id);


        }

    }
}

