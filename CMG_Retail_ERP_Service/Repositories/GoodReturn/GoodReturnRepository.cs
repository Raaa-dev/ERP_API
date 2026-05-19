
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
using CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.FileLocation.Dto;
using CMG_Retail_ERP_Service.Repositories.GoodReturn;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;

using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using TL;


namespace CMG_Retail_ERP_Service.Repositories.GoodReturn
{
    public class GoodReturnRepository : BaseRepository, IGoodReturnRepository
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

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public GoodReturnRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
            IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository,
            IRedisCacheService cacheService, IWebHostEnvironment webHostEnvironment,
            IFileLocationRepository fileLocationRepository,
            ICurrentUserService currentUserService)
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
        }

        private string CreateCacheKey(
            string? search,
            PaginationFilter pageFilter,
            GoodReturnFilterDto filter,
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

            return $"good_return:list:{Convert.ToHexString(hashBytes)}";
        }



        public async Task<PagedResponse<IEnumerable<GoodReturnReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, GoodReturnFilterDto filter)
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
                        .GetObjectAsync<PagedResponse<IEnumerable<GoodReturnReadDto>>>(cacheKey);

                    if (cachedResponse != null)
                        return cachedResponse;
                }


                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.GoodsReturnHeaders
                    .Include(x => x.Company)
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.Store)
                    .Include(x => x.ReasonCode)
                    .Include(x => x.Division)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.ReturnNumber).ToLower().Contains(val));
                }

                if (filter.ReturnNumber != null)
                {

                    queryable = queryable.Where(x => (x.ReturnNumber).ToLower().Contains(filter.ReturnNumber));
                }


                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.StoreId != null)
                {
                    queryable = queryable.Where(x => x.StoreId == filter.StoreId);
                }



                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }


                if (filter.SupplierId != null)
                {
                    queryable = queryable.Where(x => x.SupplierId == filter.SupplierId);
                }


                if (filter.SupplierContractId != null)
                {
                    queryable = queryable.Where(x => x.SupplierContractId == filter.SupplierContractId);
                }

                if (filter.ReasonCodeId != null)
                {
                    queryable = queryable.Where(x => x.ReasonCodeId == filter.ReasonCodeId);

                }

                if (filter.ApprovedByUserId != null)
                {
                    queryable = queryable.Where(x => x.ApprovedByUserId == filter.ApprovedByUserId);
                }

                if (filter.CreatedById != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedById);
                }

                if (filter.CollectedByUserId != null)
                {
                    queryable = queryable.Where(x => x.CollectedByUserId == filter.CollectedByUserId);
                }

                if (filter.DivisionId != null)
                {
                    queryable = queryable.Where(x => x.DivisionId == filter.DivisionId);
                }

                if (filter.CollectedDateStart.HasValue || filter.CollectedDateEnd.HasValue)
                {
                    var start = filter.CollectedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.CollectedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.CollectedDate >= start) &&
                        (!end.HasValue || x.CollectedDate <= end)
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
                                wi.ModuleCode == "GOODS_RETURN" &&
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
                var result = _mapper.Map<IEnumerable<GoodReturnReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<GoodReturnReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<GoodReturnReadDto> GetByIdAsync(int id)
        {
            var readDto = new GoodReturnReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "GOODS_RETURN"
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

            var entity = await _context.GoodsReturnHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.Store)
                    .Include(x => x.Company)
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.ReasonCode)
                    .Include(x => x.Division)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.GoodsReturnDetails)
                        .ThenInclude(x => x.ItemStore)
                            .ThenInclude(x => x.Item)
                                 .ThenInclude(x => x.ItemBarcodePrimary)
                    .Include(x => x.GoodsReturnDetails)
                        .ThenInclude(x => x.Item)
                           .ThenInclude(x => x.Uom)

                    .Include(x => x.GoodsReturnDetails)
                        .ThenInclude(x => x.InventoryBatch)
                .FirstOrDefaultAsync(c => c.Id == id);


        


            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Good Return with ID {id} not found.");
            }

           
            try
            {
              
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<GoodReturnReadDto>(entity);
                readDto.WorkflowStatusHistories = histories;


                var itemIds = readDto.GoodsReturnDetails
                     .Where(x => x.ItemId != null)
                     .Select(x => x.ItemId)
                     .Distinct()
                     .ToList();

                            var qtyOnHandDict = await InventoryHelper.GetRemainingStockQtyAsync(
                                _context,
                                itemIds,
                                entity.StoreId
                            );

                            foreach (var detail in readDto.GoodsReturnDetails)
                            {
                                var itemId = detail.ItemStore?.ItemId;

                                detail.QtyOnHand = itemId != null &&
                                                   qtyOnHandDict.TryGetValue(itemId.Value, out var qtyOnHand)
                                    ? qtyOnHand
                                    : 0;
                            }



            }
            catch (Exception e)
            {

                throw;
            }



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(GoodReturnWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");

            if (!await _context.SupplierMasters.AnyAsync(x => x.Id == dto.SupplierId))
                throw new NotFoundException($"Supplier with ID {dto.SupplierId} not found.");

            if (!await _context.SupplierContractMasters.AnyAsync(x => x.Id == dto.SupplierContractId))
                throw new NotFoundException($"Supplier Contract with ID {dto.SupplierContractId} not found.");

            if (!await _context.ItemDivisions.AnyAsync(x => x.Id == dto.DivisionId))
                throw new NotFoundException($"Division with ID {dto.DivisionId} not found.");

            if (dto.ReasonCodeId != null)
            {
                if (!await _context.ReasonCodeMasters.AnyAsync(x => x.Id == dto.ReasonCodeId))
                    throw new NotFoundException($"Reason Code with ID {dto.ReasonCodeId} not found.");


                var reasonCode = await _context.ReasonCodeMasters.FirstOrDefaultAsync(x => x.Id == dto.ReasonCodeId);

                if(reasonCode.ReasonGroup != "GOODS_RETURN")
                {
                    throw new ValidationException(
                                      $"Reason Code Group GOODS_RETURN required. ' {reasonCode.ReasonCodeDescription}' is not GOODS_RETURN."
                                  );
                }
            }


            var requestedStoreIds = dto.GoodsReturnDetails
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

            if (dto.GoodsReturnDetails != null && dto.GoodsReturnDetails.Any())
            {
                foreach (var prd in dto.GoodsReturnDetails)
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

                    if (item?.ItemDivisionId != dto.DivisionId)
                    {
                        throw new ValidationException(
                            $"This item {item?.ItemDescriptionEn} does not belong to the selected division."
                        );
                    }

                }
            }






        }



        public async Task<GoodReturnReadDto> CreateAsync(GoodReturnWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // Map DTO → entity
            var payload = _mapper.Map<Models.GoodsReturnHeader>(dto);



            await ExecuteInTransactionAsync(async () =>
            {
                var storeMaster = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.StoreId);
                if (storeMaster != null)
                {
                    payload.CompanyId = storeMaster.CompanyId;
                }

                // Add header, EF tracks it but does not save yet
                _context.GoodsReturnHeaders.Add(payload);


                if (dto.GoodsReturnDetails != null && dto.GoodsReturnDetails.Any())
                {
                    var requestedStoreIds = dto.GoodsReturnDetails.Select(x => x.ItemStoreId).Distinct().ToList();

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

                  

                    foreach (var dt in payload.GoodsReturnDetails)
                    {
                        var itemStore = itemStores.First(x => x.Id == dt.ItemStoreId);
                        var itemMaster = itemMasters.First(x => x.Id == itemStore.ItemId);
                        var itemUom = itemUoms.First(x => x.Id == itemMaster.UomId);

                        dt.ItemId = itemStore.ItemId;


                       


                    }

                }

                // Save everything at once
                await _context.SaveChangesAsync();

                // Clear cache & optionally cache the entity
                await _cacheService.DeleteByPrefixAsync("good_return:list:*");
                await _cacheService.SetObjectAsync(
                    $"good_return:{payload.Id}",
                    _mapper.Map<GoodReturnReadDto>(payload),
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




        private async Task ValidateUpdateDto(int id, GoodReturnUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================
            //if (!await _context.ItemSubCategories.AnyAsync(x => x.Id == dto.ItemSubCategoryId))
            //    throw new NotFoundException($"Sub Category with ID {dto.ItemSubCategoryId} not found.");

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");

            if (!await _context.SupplierMasters.AnyAsync(x => x.Id == dto.SupplierId))
                throw new NotFoundException($"Supplier with ID {dto.SupplierId} not found.");

            if (!await _context.SupplierContractMasters.AnyAsync(x => x.Id == dto.SupplierContractId))
                throw new NotFoundException($"Supplier Contract with ID {dto.SupplierContractId} not found.");

            if (!await _context.ItemDivisions.AnyAsync(x => x.Id == dto.DivisionId))
                throw new NotFoundException($"Division with ID {dto.DivisionId} not found.");

            if (dto.ReasonCodeId != null)
            {
                if (!await _context.ReasonCodeMasters.AnyAsync(x => x.Id == dto.ReasonCodeId))
                    throw new NotFoundException($"Reason Code with ID {dto.ReasonCodeId} not found.");


                var reasonCode = await _context.ReasonCodeMasters.FirstOrDefaultAsync(x => x.Id == dto.ReasonCodeId);

                if (reasonCode.ReasonGroup != "GOODS_RETURN")
                {
                    throw new ValidationException(
                                      $"Reason Code Group GOODS_RETURN required. ' {reasonCode.ReasonCodeDescription}' is not GOODS_RETURN."
                                  );
                }
            }



            var requestedStoreIds = dto.GoodsReturnDetails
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

            if (dto.GoodsReturnDetails != null && dto.GoodsReturnDetails.Any())
            {
                foreach (var prd in dto.GoodsReturnDetails)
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

                    if (item?.ItemDivisionId != dto.DivisionId)
                    {
                        throw new ValidationException(
                            $"This item {item?.ItemDescriptionEn} does not belong to the selected division."
                        );
                    }

                }
            }



        }

        public async Task<GoodReturnReadDto> UpdateAsync(int id, GoodReturnUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.GoodsReturnHeaders
                    .Include(x => x.GoodsReturnDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Good Return with ID {id} not found");

                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================

                // DTO is the source of truth
                var dtoStoreIds = dto.GoodsReturnDetails
                    .Select(x => x.ItemStoreId)
                    .ToHashSet();

                // Get tracked children from payload
                var toRemove = payload.GoodsReturnDetails
                    .Where(x => !dtoStoreIds.Contains(x.ItemStoreId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.GoodsReturnDetails.RemoveRange(toRemove);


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


                // ============================
                // 5️⃣ UPDATE / INSERT
                // ============================

                foreach (var dtoDetail in dto.GoodsReturnDetails)
                {
                    var existing = payload.GoodsReturnDetails
                        .FirstOrDefault(x => x.ItemStoreId == dtoDetail.ItemStoreId);

                    var itemStore = itemStores[dtoDetail.ItemStoreId];
                    var itemMaster = itemMasters[itemStore.ItemId];
                                     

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
                        payload.GoodsReturnDetails.Add(new GoodsReturnDetail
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
                await _cacheService.DeleteByPrefixAsync("good_return:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<GoodReturnReadDto> SubmitStatusAsync(int id, GoodReturnStatusUpdateDto dto)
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
                var payload = await _context.GoodsReturnHeaders
                    .Include(x => x.GoodsReturnDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Good Return with ID {id} not found");

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException($"Good Return {payload.ReturnNumber} is already submitted.");

                }

                payload.Status = "SUBMITTED";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "GOODS_RETURN",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "SUBMIT",
                    remark: $"Good Return with number {payload.ReturnNumber} has been submitted by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

                /////////////////////STOCK ON GOOD RETURN////////////
               
                
                var itemIds = payload.GoodsReturnDetails.Select(x => x.ItemId).Distinct().ToList();

                var itemCosts = await InventoryHelper.GetUnitCostAsync(_context, itemIds);

                foreach (var dt in payload.GoodsReturnDetails)
                {




                    if (!itemCosts.TryGetValue(dt.ItemId, out var currentCost))
                    {
                        throw new ValidationException(
                            $"Current cost not found for ItemId {dt.ItemId}"
                        );
                    }

                    //var cambodiaTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
                    //                DateTime.UtcNow,
                    //                "SE Asia Standard Time"
                    //            );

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

                        new NpgsqlParameter("p_transaction_date", payload.UpdatedAt?? payload.CreatedAt),
                        new NpgsqlParameter("p_company_id", payload.CompanyId),
                        new NpgsqlParameter("p_store_id", payload.StoreId),
                        new NpgsqlParameter("p_item_id", dt.ItemId),
                        new NpgsqlParameter("p_qty", dt.Qty),
                        new NpgsqlParameter("p_unit_cost", currentCost),
                        new NpgsqlParameter("p_transaction_type", "IN"),
                        new NpgsqlParameter("p_reference_type", "GOODS_RETURN"),
                        new NpgsqlParameter("p_reference_id", payload.Id),
                        new NpgsqlParameter("p_line_reference_id", dt.Id),
                        new NpgsqlParameter("p_batch_id", (object?)dt.InventoryBatchId ?? DBNull.Value),
                        new NpgsqlParameter("p_batch_no", (object?)dt.BatchNo ?? DBNull.Value),
                        new NpgsqlParameter("p_expiry_date", (object?)dt.ExpiryDate ?? DBNull.Value),
                        new NpgsqlParameter("p_stock_type", "QTY_ON_ALLOCATED")
                    );
                }



                // SAVE ONCE
                await _context.SaveChangesAsync();


                await _context.Database.ExecuteSqlRawAsync(
                    "SELECT fn_workflow_create(@module, @id, @userId, @remark)",
                    new NpgsqlParameter("module", "GOODS_RETURN"),
                    new NpgsqlParameter("id", payload.Id),
                    new NpgsqlParameter("userId", dbUserId),
                    new NpgsqlParameter("remark", dto.Remark)
                );


                // Clear cache
                await _cacheService.DeleteByPrefixAsync("good_return:list:*");
            });

            return await GetByIdAsync(id);


        }

        public async Task<GoodReturnReadDto> ApproveStatusAsync(int id, GoodReturnStatusUpdateDto dto)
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
                var payload = await _context.GoodsReturnHeaders
                    .Include(x => x.GoodsReturnDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Good Return with ID {id} not found");

                if (payload.Status != "SUBMITTED")
                {
                    throw new ValidationException(
                        $"Good Return {payload.ReturnNumber} has already been approved or has not been submitted yet.");
                }

                // 2️⃣ Call workflow approve
                bool isFinal;
                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_approve(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "GOODS_RETURN"));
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
                        entityType: "GOODS_RETURN",
                        entityId: payload.Id,
                        status: "SUBMITTED",
                        action: "APPROVE",
                        remark: $"Good Return {payload.ReturnNumber} has been approved by {userMaster.Username} (step approval){(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                    );

                    await _context.SaveChangesAsync();

                }

                if (isFinal)
                {

                    payload.Status = "APPROVED";


                    var requestedItemIds = payload.GoodsReturnDetails
                      .Select(x => x.ItemId)
                      .Distinct()
                      .ToList();

                    var itemMasters = await _context.ItemMasters
                        .Where(x => requestedItemIds.Contains(x.Id))
                        .ToListAsync();

                    var remainingQty = await InventoryHelper.GetRemainingStockQtyAsync(
                        _context,
                        requestedItemIds,
                        payload.StoreId
                    );
                    foreach (var detail in payload.GoodsReturnDetails)
                    {
                        
                        var itemQtyOnHand = remainingQty.TryGetValue(detail.ItemId, out var qty) ? qty : 0;

                        if (itemQtyOnHand <= 0)
                        {
                            var itemMaster = itemMasters.FirstOrDefault(x => x.Id == detail.ItemId);

                            var itemName = itemMaster?.ItemDescriptionEn ?? "Unknown Item";

                            throw new ValidationException(
                                $"Item '{itemName}' does not have sufficient stock. Current stock on hand: {itemQtyOnHand}."
                            );
                        }
                    }

                    await WorkflowHistoryHelper.AddAsync(
                        _context,
                        _httpContextAccessor,
                        entityType: "GOODS_RETURN",
                        entityId: payload.Id,
                        status: "SUBMITTED",
                        action: "APPROVE",
                        remark: $"Good Return {payload.ReturnNumber} has been approved by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                    );



                    // SAVE ONCE
                    await _context.SaveChangesAsync();
                   


                    await _cacheService.DeleteByPrefixAsync("good_return:list:*");

                }

                // Clear cache
            });

            return await GetByIdAsync(id);


        }
       



        public async Task<GoodReturnReadDto> RejectStatusAsync(int id, GoodReturnStatusUpdateDto dto)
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
                var payload = await _context.GoodsReturnHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Good Return with ID {id} not found");

                if (payload.Status != "SUBMITTED")
                {
                    throw new ValidationException(
                        $"Good Return {payload.ReturnNumber} has already been approved or has not been submitted yet.");
                }

                payload.Status = "REJECTED";

                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_reject(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "GOODS_RETURN"));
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
                    entityType: "GOODS_RETURN",
                    entityId: payload.Id,
                    status: "REJECTED",
                    action: "REJECT",
                    remark: $"Good Return with number {payload.ReturnNumber} has been rejected by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("good_return:list:*");
            });

            return await GetByIdAsync(id);


        }

    }
}

