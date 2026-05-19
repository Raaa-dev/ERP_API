


using System.Data;
using System.Security.Claims;
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using Azure.Core;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.InventoryAdjustment;
using CMG_Retail_ERP_Service.Repositories.InventoryAdjustment.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Permission;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using TL;


namespace CMG_Retail_ERP_Service.Repositories.PurchaseRequest
{
    public class InventoryAdjustmentRepository : BaseRepository, IInventoryAdjustmentRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IFileLocationRepository _fileLocationRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IPermissionService _permissionService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public InventoryAdjustmentRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
            IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository,
            IRedisCacheService cacheService, IWebHostEnvironment webHostEnvironment,
            IFileLocationRepository fileLocationRepository,
            ICurrentUserService currentUserService, IPermissionService permissionService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _webHostEnvironment = webHostEnvironment;
            _fileLocationRepository = fileLocationRepository;
            _currentUserService = currentUserService;
            _permissionService = permissionService;
        }

        private string CreateCacheKey(
            string? search,
            PaginationFilter pageFilter,
            InventoryAdjustmentFilterDto filter,
            string userId
        )
        {
            var input = JsonSerializer.Serialize(new
            {
                userId, // 🔥 USER-AWARE CACHE
                pageFilter.PageNo,
                pageFilter.PageSize,
                search = search?.ToLower(),
                filter
            });

            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

            return $"inventory_adjustment:list:{Convert.ToHexString(hashBytes)}";
        }



        public async Task<PagedResponse<IEnumerable<InventoryAdjustmentReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, InventoryAdjustmentFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            var userId = _currentUserService.UserId ?? "anonymous";

            string cacheKey = CreateCacheKey(search, pageFilter, filter, userId);

            try
            {

                bool skipCache = filter.IsAwaitingApproval == true;

                if (!skipCache)
                {
                    var cachedResponse = await _cacheService
                        .GetObjectAsync<PagedResponse<IEnumerable<InventoryAdjustmentReadDto>>>(cacheKey);

                    if (cachedResponse != null)
                        return cachedResponse;
                }


                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.InventoryAdjustmentHeaders
                    .Include(x => x.Company)
                    .Include(x => x.Store)
                    .Include(x => x.Division)
                    .Include(x => x.CreatedByUser)
                    .AsQueryable();

                var canReadAll = await _permissionService.HasPermissionAsync("Inventory Adjustment", "Read All");

                if (!canReadAll)
                {
                    if (!string.IsNullOrEmpty(userId))
                    {
                        var userMaster = await _context.UserMasters
                            .Where(u => u.EmployeeId == userId)
                            .Select(u => new
                            {
                                u.Id
                            })
                            .FirstOrDefaultAsync();

                        if (userMaster != null)
                        {
                            queryable = queryable.Where(x => x.CreatedByUserId == userMaster.Id);

                        }
                    }

                }


                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.AdjustmentNumber).ToLower().Contains(val));
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }

                if (filter.StoreId != null)
                {
                    queryable = queryable.Where(x => x.StoreId == filter.StoreId);
                }


                if (!string.IsNullOrEmpty(filter.AdjustmentNumber))
                {
                    var val = filter.AdjustmentNumber.ToLower();
                    queryable = queryable.Where(x => (x.AdjustmentNumber).ToLower().Contains(val));
                }



                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

              


                if (filter.DivisionId != null)
                {
                    queryable = queryable.Where(x => x.DivisionId == filter.DivisionId);
                }


                if (filter.ApprovedDateStart.HasValue || filter.ApprovedDateEnd.HasValue)
                {
                    var start = filter.ApprovedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.ApprovedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.ApprovedDate >= start) &&
                        (!end.HasValue || x.ApprovedDate <= end)
                    );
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

                if (filter.CreatedByUserId != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedByUserId);
                }


                if (filter.IsAwaitingApproval != null)
                {
                    if (filter.IsAwaitingApproval == true)
                    {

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


                        // ✅ roles via UserMasters → Roles
                        var userRoleIds = _context.UserMasters
                            .Where(u => u.Id == dbUserId)
                            .SelectMany(u => u.Roles)
                            .Select(r => r.Id);

                        queryable = queryable.Where(pr =>
                            _context.WorkflowInstances.Any(wi =>
                                wi.ModuleCode == "INVENTORY_ADJUSTMENT" &&
                                wi.ReferenceId == pr.Id &&
                                wi.Status == "SUBMITTED" &&

                                _context.WorkflowPendings.Any(wp =>
                                    wp.WorkflowInstanceId == wi.Id &&
                                    wp.IsCompleted == false &&            // 🔥 awaiting approval
                                    userRoleIds.Contains(wp.RoleId)       // 🔥 role-based access
                                )
                            )
                        );


                    }





                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<InventoryAdjustmentReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<InventoryAdjustmentReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<InventoryAdjustmentReadDto> GetByIdAsync(int id)
        {
            var userId = _currentUserService.UserId;

            bool isCanApprove = false;

            if (!string.IsNullOrEmpty(userId))
            {
                var userMaster = await _context.UserMasters
                    .Where(u => u.EmployeeId == userId)
                    .Select(u => new
                    {
                        u.Id
                    })
                    .FirstOrDefaultAsync();

                if (userMaster != null)
                {
                    var dbUserId = userMaster.Id;

                    var userRoleIds = await _context.UserMasters
                        .Where(u => u.Id == dbUserId)
                        .SelectMany(u => u.Roles)
                        .Select(r => r.Id)
                        .ToListAsync();

                    isCanApprove = await _context.WorkflowInstances
                        .AnyAsync(wi =>
                            wi.ModuleCode == "INVENTORY_ADJUSTMENT" &&
                            wi.ReferenceId == id &&
                            wi.Status == "SUBMITTED" &&

                            _context.WorkflowPendings.Any(wp =>
                                wp.WorkflowInstanceId == wi.Id &&
                                wp.IsCompleted == false &&
                                userRoleIds.Contains(wp.RoleId)
                            )
                        );

                }


            }


            var readDto = new InventoryAdjustmentReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "INVENTORY_ADJUSTMENT"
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
                                // map only what you need
                            }
                    })
                    .ToListAsync();

            var entity = await _context.InventoryAdjustmentHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.Store)
                    .Include(x => x.Company)
                    .Include(x => x.Division)
                    .Include(x => x.ReasonCode)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.InventoryAdjustmentDetails)
                        .ThenInclude(x => x.ItemStore)
                            .ThenInclude(x => x.Item)
                    .Include(x => x.InventoryAdjustmentDetails)
                        .ThenInclude(x => x.Item)
                           .ThenInclude(x => x.ItemBarcodePrimary)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Inventory Adjustment with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<InventoryAdjustmentReadDto>(entity);
                readDto.WorkflowStatusHistories = histories;
                readDto.IsCanApprove = isCanApprove;

            }
            catch (Exception e)
            {

                throw;
            }



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(InventoryAdjustmentWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================


            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");

            if (!await _context.ItemDivisions.AnyAsync(x => x.Id == dto.DivisionId))
                throw new NotFoundException($"Item Division with ID {dto.DivisionId} not found.");

            if (!await _context.ReasonCodeMasters.AnyAsync(x => x.Id == dto.ReasonCodeId))
                throw new NotFoundException($"Reason Code with ID {dto.ReasonCodeId} not found.");

            if (dto.ReasonCodeId != null)
            {
                var reason = await _context.ReasonCodeMasters.FirstOrDefaultAsync(x => x.Id == dto.ReasonCodeId);
                if (reason.ReasonGroup != "ADJUSTMENT")
                {
                    throw new ValidationException("Only reason codes in the ADJUSTMENT group are allowed.");
                }
            }

            var requestedStoreIds = dto.InventoryAdjustmentDetails
                .Select(x => x.ItemStoreId)
                .Distinct()
                .ToList();


            var itemStores = await _context.ItemStoreMaps
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();

            // ==========================
            // DETAIL VALIDATION
            // ==========================


            if (!itemStores.Any())
                throw new NotFoundException("Item store mapping not found.");


            var itemIds = itemStores
                    .Select(x => x.ItemId)
                    .Distinct()
                    .ToList();

            var itemMasters = await _context.ItemMasters
                    .Where(x => itemIds.Contains(x.Id))
                    .ToListAsync();

            if (!itemMasters.Any())
            {
                throw new NotFoundException("Item master not found.");
            }

            if (dto.InventoryAdjustmentDetails != null && dto.InventoryAdjustmentDetails.Any())
            {
                foreach (var prd in dto.InventoryAdjustmentDetails)
                {
                    var itemStore = itemStores.FirstOrDefault(x => x.Id == prd.ItemStoreId);

                    if (itemStore == null)
                        throw new NotFoundException($"Item Store with ID {prd.ItemStoreId} not found.");

                    var item = itemMasters.FirstOrDefault(x => x.Id == itemStore.ItemId);

                    if (itemStore.StoreId != dto.StoreId)
                    {
                        throw new ValidationException(
                            $"This item {item?.ItemDescriptionEn} does not belong to the selected store."
                        );
                    }

                    if (item.ItemDivisionId != dto.DivisionId)
                    {
                        throw new ValidationException(
                            $"This item {item?.ItemDescriptionEn} does not belong to the selected division."
                        );
                    }


                }
            }






        }



        public async Task<InventoryAdjustmentReadDto> CreateAsync(InventoryAdjustmentWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // Map DTO → entity
            var payload = _mapper.Map<Models.InventoryAdjustmentHeader>(dto);



            await ExecuteInTransactionAsync(async () =>
            {
                var storeMaster = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.StoreId);
                if (storeMaster != null)
                {
                    payload.CompanyId = storeMaster.CompanyId;
                }

                // Add header, EF tracks it but does not save yet
                _context.InventoryAdjustmentHeaders.Add(payload);

                // Prepare details using navigation property
                var detailToInsert = new List<InventoryAdjustmentDetail>();

                if (dto.InventoryAdjustmentDetails != null && dto.InventoryAdjustmentDetails.Any())
                {
                    var requestedStoreIds = dto.InventoryAdjustmentDetails.Select(x => x.ItemStoreId).Distinct().ToList();

                    var itemStores = await _context.ItemStoreMaps
                        .Where(x => requestedStoreIds.Contains(x.Id))
                        .ToListAsync();

                    var itemIds = itemStores.Select(x => x.ItemId).Distinct().ToList();

                    var itemMasters = await _context.ItemMasters
                        .Where(x => itemIds.Contains(x.Id))
                        .ToListAsync();

                    var itemUoms = await _context.UomMasters
                        .Where(x => itemMasters.Select(x => x.UomId).Distinct().Contains(x.Id))
                        .ToListAsync();

                    var requestedItemIds = await _context.ItemMasters
                         .Where(x => itemStores.Select(s => s.ItemId).Contains(x.Id))
                         .Select(x => x.Id)
                         .Distinct()
                         .ToListAsync();

                    var avgCost = await InventoryHelper.GetAvgCostAsync(_context, requestedItemIds, dto.StoreId);
                    var remainingQty = await InventoryHelper.GetRemainingStockQtyAsync(_context, requestedItemIds, dto.StoreId);

                    foreach (var prd in payload.InventoryAdjustmentDetails)
                    {
                        var itemStore = itemStores.First(x => x.Id == prd.ItemStoreId);
                        var itemMaster = itemMasters.First(x => x.Id == itemStore.ItemId);
                        var itemUom = itemUoms.First(x => x.Id == itemMaster.UomId);
                      
                    
                        var itemCost = avgCost.TryGetValue(itemStore.ItemId, out var cost) ? cost : 0;
                        var itemQty = remainingQty.TryGetValue(itemStore.ItemId, out var qty) ? qty : 0;


                        prd.ItemId = itemStore.ItemId;

                        prd.CurrentItemCost = itemCost;
                        prd.RemainingQty = itemQty;

                    }

                }

                // Save everything at once
                await _context.SaveChangesAsync();

                // Clear cache & optionally cache the entity
                await _cacheService.DeleteByPrefixAsync("inventory_adjustment:list:*");
                await _cacheService.SetObjectAsync(
                    $"inventory_adjustment:{payload.Id}",
                    _mapper.Map<InventoryAdjustmentReadDto>(payload),
                    TimeSpan.FromSeconds(1)
                );
            });


            //
            // ============================================
            // 8. RETURN CREATED DETAIL
            // ============================================
            //
            return await GetByIdAsync(payload.Id);
        }




        private async Task ValidateUpdateDto(int id, InventoryAdjustmentUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================
            //if (!await _context.ItemSubCategories.AnyAsync(x => x.Id == dto.ItemSubCategoryId))
            //    throw new NotFoundException($"Sub Category with ID {dto.ItemSubCategoryId} not found.");

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");

            if (!await _context.ItemDivisions.AnyAsync(x => x.Id == dto.DivisionId))
                throw new NotFoundException($"Item Division with ID {dto.DivisionId} not found.");

            if (!await _context.ReasonCodeMasters.AnyAsync(x => x.Id == dto.ReasonCodeId))
                throw new NotFoundException($"Reason Code with ID {dto.ReasonCodeId} not found.");

            if (dto.ReasonCodeId != null)
            {
                var reason = await _context.ReasonCodeMasters.FirstOrDefaultAsync(x => x.Id == dto.ReasonCodeId);
                if (reason.ReasonGroup != "ADJUSTMENT")
                {
                    throw new ValidationException("Only reason codes in the ADJUSTMENT group are allowed.");
                }
            }

            var requestedStoreIds = dto.InventoryAdjustmentDetails
                .Select(x => x.ItemStoreId)
                .Distinct()
                .ToList();


            var itemStores = await _context.ItemStoreMaps
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();

            // ==========================
            // DETAIL VALIDATION
            // ==========================


            if (!itemStores.Any())
                throw new NotFoundException("Item store mapping not found.");


            var itemIds = itemStores
                    .Select(x => x.ItemId)
                    .Distinct()
                    .ToList();

            var itemMasters = await _context.ItemMasters
                    .Where(x => itemIds.Contains(x.Id))
                    .ToListAsync();

            if (!itemMasters.Any())
            {
                throw new NotFoundException("Item master not found.");
            }

            if (dto.InventoryAdjustmentDetails != null && dto.InventoryAdjustmentDetails.Any())
            {
                foreach (var prd in dto.InventoryAdjustmentDetails)
                {
                    var itemStore = itemStores.FirstOrDefault(x => x.Id == prd.ItemStoreId);

                    if (itemStore == null)
                        throw new NotFoundException($"Item Store with ID {prd.ItemStoreId} not found.");

                    var item = itemMasters.FirstOrDefault(x => x.Id == itemStore.ItemId);

                    if (itemStore.StoreId != dto.StoreId)
                    {
                        throw new ValidationException(
                            $"This item {item?.ItemDescriptionEn} does not belong to the selected store."
                        );
                    }

                    if (item.ItemDivisionId != dto.DivisionId)
                    {
                        throw new ValidationException(
                            $"This item {item?.ItemDescriptionEn} does not belong to the selected division."
                        );
                    }
                }
            }




        }

        public async Task<InventoryAdjustmentReadDto> UpdateAsync(int id, InventoryAdjustmentUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.InventoryAdjustmentHeaders
                    .Include(x => x.InventoryAdjustmentDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Inventory Adjustment with ID {id} not found");

                if (payload.Status != "DRAFTED")
                    throw new ValidationException(
                        $"Inventory Adjustment {payload.AdjustmentNumber} has already been submitted and cannot be edited."
                    );

                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================

                // DTO is the source of truth
                var dtoStoreIds = dto.InventoryAdjustmentDetails
                    .Select(x => x.ItemStoreId)
                    .ToHashSet();

                // Get tracked children from payload
                var toRemove = payload.InventoryAdjustmentDetails
                    .Where(x => !dtoStoreIds.Contains(x.ItemStoreId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.InventoryAdjustmentDetails.RemoveRange(toRemove);


                // ============================
                // 4️⃣ Lookup data
                // ============================

                var requestedStoreIds = dtoStoreIds.ToList();

                var itemStores = await _context.ItemStoreMaps
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToDictionaryAsync(x => x.Id);

                var itemMasters = await _context.ItemMasters
                    .Where(x => itemStores.Values.Select(s => s.ItemId).Contains(x.Id))
                    .ToDictionaryAsync(x => x.Id);

                var itemUoms = await _context.UomMasters
                    .Where(x => itemMasters.Values.Select(m => m.UomId).Contains(x.Id))
                    .ToDictionaryAsync(x => x.Id);

                // ============================
                // 5️⃣ UPDATE / INSERT
                // ============================

                var requestedItemIds = await _context.ItemMasters
                    .Where(x => itemStores.Values.Select(s => s.ItemId).Contains(x.Id))
                    .Select(x => x.Id)
                    .Distinct()
                    .ToListAsync();

                var avgCost = await InventoryHelper.GetAvgCostAsync(_context, requestedItemIds, dto.StoreId);
                var remainingQty = await InventoryHelper.GetRemainingStockQtyAsync(_context, requestedItemIds, dto.StoreId);


                foreach (var dtoDetail in dto.InventoryAdjustmentDetails)
                {
                    var existing = payload.InventoryAdjustmentDetails
                        .FirstOrDefault(x => x.ItemStoreId == dtoDetail.ItemStoreId);

                    var itemStore = itemStores[dtoDetail.ItemStoreId];
                    var itemMaster = itemMasters[itemStore.ItemId];
                    var itemUom = itemUoms[itemMaster.UomId];

                    if (itemUom.Id <= 0)
                        throw new ValidationException($"Invalid UOM for ItemId {itemMaster.Id}");



                    var itemCost = avgCost[itemMaster.Id];
                    var itemQty = remainingQty[itemMaster.Id];

                    if (existing != null)
                    {
 
                        existing.CurrentItemCost = itemCost;
                        existing.RemainingQty = itemQty;
                    }
                    else
                    {
                        // INSERT
                        payload.InventoryAdjustmentDetails.Add(new InventoryAdjustmentDetail
                        {
                            ItemStoreId = dtoDetail.ItemStoreId,
                            ItemId = itemStore.ItemId,
                            QtyToAdjust = dtoDetail.QtyToAdjust ?? 0,
                            CostToAdjust = dtoDetail.CostToAdjust ?? 0,
                            BatchNumber = dtoDetail.BatchNumber,
                            ExpiryDate = dtoDetail.ExpiryDate,
                            CurrentItemCost = itemCost,
                            RemainingQty = itemQty
                        });
                    }
                }

                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("inventory_adjustment:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<InventoryAdjustmentReadDto> SubmitStatusAsync(int id, InventoryAdjustmentStatusDto dto)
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


            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.InventoryAdjustmentHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Inventory Adjustment with ID {id} not found");

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException($"Inventory Adjustment {payload.AdjustmentNumber} is already submitted.");

                }

                payload.Status = "SUBMITTED";

                payload.SubmittedByUserId = dbUserId;

                var datetime = DateTime.UtcNow.AddHours(7);
                payload.SubmittedDate = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "INVENTORY_ADJUSTMENT",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "SUBMIT",
                    remark: $"Inventory Adjustment with number {payload.AdjustmentNumber} has been submitted by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );



                // SAVE ONCE
                await _context.SaveChangesAsync();


                await _context.Database.ExecuteSqlRawAsync(
                    "SELECT fn_workflow_create(@module, @id, @userId, @remark)",
                    new NpgsqlParameter("module", "INVENTORY_ADJUSTMENT"),
                    new NpgsqlParameter("id", payload.Id),
                    new NpgsqlParameter("userId", dbUserId),
                    new NpgsqlParameter("remark", dto.Remark)
                );


                // Clear cache
                await _cacheService.DeleteByPrefixAsync("inventory_adjustment:list:*");
            });

            return await GetByIdAsync(id);


        }

        public async Task<InventoryAdjustmentReadDto> ApproveStatusAsync(int id, InventoryAdjustmentStatusDto dto)
        {


            await ExecuteInTransactionAsync(async () =>
            {

                var userId = _currentUserService.UserId ?? null; // get authenticated user as int
                                                                 // This will hold the internal DB ID (int) if found.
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
                var payload = await _context.InventoryAdjustmentHeaders
                    .Include(x => x.InventoryAdjustmentDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Inventory Adjustment with ID {id} not found");

                if (payload.Status != "SUBMITTED")
                {
                    throw new ValidationException(
                        $"Inventory Adjustment {payload.AdjustmentNumber} has already been approved or has not been submitted yet.");
                }

                var datetime = DateTime.UtcNow.AddHours(7);
                payload.SubmittedDate = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);
                payload.ApprovedByUserId = dbUserId;

                // 2️⃣ Call workflow approve
                bool isFinal;
                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_approve(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "INVENTORY_ADJUSTMENT"));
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
                        entityType: "INVENTORY_ADJUSTMENT",
                        entityId: payload.Id,
                        status: "SUBMITTED",
                        action: "APPROVE",
                        remark: $"Inventory Adjustment {payload.AdjustmentNumber} has been approved by {userMaster.Username} (step approval){(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                    );

                    await _context.SaveChangesAsync();

                }

                if (isFinal)
                {

                    payload.Status = "APPROVED";




                    await WorkflowHistoryHelper.AddAsync(
                        _context,
                        _httpContextAccessor,
                        entityType: "INVENTORY_ADJUSTMENT",
                        entityId: payload.Id,
                        status: "SUBMITTED",
                        action: "APPROVE",
                        remark: $"Inventory Adjustment {payload.AdjustmentNumber} has been approved by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                    );



                    // SAVE ONCE
                    await _context.SaveChangesAsync();
                   


                    await _cacheService.DeleteByPrefixAsync("inventory_adjustment:list:*");

                }

                // Clear cache
            });

            return await GetByIdAsync(id);


        }



        public async Task<InventoryAdjustmentReadDto> RejectStatusAsync(int id, InventoryAdjustmentStatusDto dto)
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
                var payload = await _context.InventoryAdjustmentHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Inventory Adjustment with ID {id} not found");

                if (payload.Status != "SUBMITTED")
                {
                    throw new ValidationException(
                        $"Inventory Adjustment  {payload.AdjustmentNumber} has already been approved or has not been submitted yet.");
                }

                payload.Status = "REJECTED";
                var datetime = DateTime.UtcNow.AddHours(7);
                payload.RejectedDate = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);
                payload.RejectedByUserId = dbUserId;


                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_reject(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "INVENTORY_ADJUSTMENT"));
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
                    entityType: "INVENTORY_ADJUSTMENT",
                    entityId: payload.Id,
                    status: "REJECTED",
                    action: "REJECT",
                    remark: $"Inventory Adjustment  {payload.AdjustmentNumber} has been rejected by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("inventory_adjustment:list:*");
            });

            return await GetByIdAsync(id);


        }

    }
}

