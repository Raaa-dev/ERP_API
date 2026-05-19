using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using Azure.Core;
using ClosedXML.Excel;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.PriceChange.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Office;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml.Style;
using OfficeOpenXml;


namespace CMG_Retail_ERP_Service.Repositories.PriceChange
{
    public class PriceChangeRepository : BaseRepository, IPriceChangeRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IFileLocationRepository _fileLocationRepository;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public PriceChangeRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
            IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository,
            IRedisCacheService cacheService, IWebHostEnvironment webHostEnvironment,
            IFileLocationRepository fileLocationRepository)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _webHostEnvironment = webHostEnvironment;
            _fileLocationRepository = fileLocationRepository;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, PriceChangeHeaderFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"price_change:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "price_change:list:" + Convert.ToHexString(hashBytes);
            }
        }


        public async Task<PagedResponse<IEnumerable<PriceChangeHeaderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PriceChangeHeaderFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<PriceChangeHeaderReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.PriceChangeHeaders
                    .Include(x => x.Company)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.PriceChangeDetails)
                        .ThenInclude( x=> x.Item)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.PriceChangeName).ToLower().Contains(val));
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }

                

                if (filter.PriceChangeId != null)
                {

                    queryable = queryable.Where(x => (x.PriceChangeId).ToLower().Contains(filter.PriceChangeId));

                }


                if (filter.PriceChangeName != null)
                {

                    queryable = queryable.Where(x => (x.PriceChangeName).ToLower().Contains(filter.PriceChangeName));

                }


                if (filter.StartDate.HasValue)
                {
                    var start = filter.StartDate?
                        .ToDateTime(TimeOnly.MinValue);

                    queryable = queryable.Where(x =>
                       (!start.HasValue || x.StartDate >= start)
                   );
                }

                if (filter.EndDate.HasValue)
                {
                    var end = filter.EndDate?
                    .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                       (!end.HasValue || x.EndDate <= end)
                   );
                }

                if (filter.DiscountType != null)
                {
                    queryable = queryable.Where(x => x.DiscountType == filter.DiscountType);
                }

               
                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.TransactionType != null)
                {
                    queryable = queryable.Where(x => x.TransactionType == filter.TransactionType);
                }

                if (filter.CreatedByUserId != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedByUserId);
                }

                if (filter.StoreCode != null)
                {
                    var findStoreByCode = await _context.StoreMasters.FirstOrDefaultAsync(x => x.StoreCode == filter.StoreCode.Trim());

                    var storeId = 0;
                    if (findStoreByCode != null)
                    {
                        storeId = findStoreByCode.Id;
                    }

                    queryable = queryable
                        .Include(x => x.PriceChangeStoreMaps
                            .Where(m => m.StoreId == storeId))
                        .Where(x => x.PriceChangeStoreMaps.Any(m => m.StoreId == storeId));
                }

                if (filter.IsNotSyncPos != null)
                {
                    if (filter.IsNotSyncPos == true)
                    {
                        queryable = queryable.Where(x => x.Status == "EFFECTED");

                        var ffindStoreByCode = await _context.StoreMasters.FirstOrDefaultAsync(x => x.StoreCode == filter.StoreCode);

                        var sstoreId = 0;
                        if (ffindStoreByCode != null)
                        {
                            sstoreId = ffindStoreByCode.Id;
                        }

                        queryable = queryable.Where(x => x.PriceChangeStoreMaps.Any(m => m.StoreId == sstoreId && m.IsSyncPos == false));

                    }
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

                if (filter.CreatedDate.HasValue)
                {
                    var start = filter.CreatedDate?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.CreatedDate?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.CreatedAt >= start) &&
                        (!end.HasValue || x.CreatedAt <= end)
                    );
                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<PriceChangeHeaderReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<PriceChangeHeaderReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<PriceChangeHeaderReadDto> GetByIdAsync(int id)
        {
            var readDto = new PriceChangeHeaderReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "PRICE_CHANGE"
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

            var entity = await _context.PriceChangeHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.Company)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.PriceChangeStoreMaps)
                        .ThenInclude(x => x.Store)
                    .Include(x => x.PriceChangeDetails)
                        .ThenInclude(x => x.Item)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Price Change with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<PriceChangeHeaderReadDto>(entity);
                readDto.WorkflowStatusHistories = histories;

            }
            catch (Exception e)
            {

                throw;
            }



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(PriceChangeHeaderWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================



            // ==========================
            // STORE MAP VALIDATION
            // ==========================
            if (dto.PriceChangeStoreMaps == null || !dto.PriceChangeStoreMaps.Any())
            {
                throw new ValidationException("At least one store mapping is required.");
            }


            var requestedStoreIds = dto.PriceChangeStoreMaps
                .Select(x => x.StoreId)
                .Distinct()
                .ToList();


            var stores = await _context.StoreMasters
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();


            if (!stores.Any())
                throw new NotFoundException("Store not found.");

            if (dto.PriceChangeStoreMaps != null && dto.PriceChangeStoreMaps.Any())
            {
                foreach (var ccs in dto.PriceChangeStoreMaps)
                {
                    var store = stores.FirstOrDefault(x => x.Id == ccs.StoreId);

                    if (store == null)
                        throw new NotFoundException($"Store with ID {ccs.StoreId} not found.");
                }

            }

            // ==========================
            // COST CHANGE DETAIL VALIDATION
            // ==========================
            if (dto.PriceChangeDetails == null || !dto.PriceChangeDetails.Any())
            {
                throw new ValidationException("At least one detail is required.");
            }

            var requestedItemIds = dto.PriceChangeDetails
                .Select(x => x.ItemId)
                .Distinct()
                .ToList();


            var itemMasters = await _context.ItemMasters
                    .Where(x => requestedItemIds.Contains(x.Id))
                    .ToListAsync();

            if (!itemMasters.Any())
            {
                throw new NotFoundException("Item master not found.");
            }

            if (dto.PriceChangeDetails != null && dto.PriceChangeDetails.Any())
            {
                foreach (var ccd in dto.PriceChangeDetails)
                {
                    var item = itemMasters.FirstOrDefault(x => x.Id == ccd.ItemId);

                    if (item == null)
                        throw new NotFoundException($"Item with ID {ccd.ItemId} not found.");




                }
            }







        }



        public async Task<PriceChangeHeaderReadDto> CreateAsync(PriceChangeHeaderWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // ✅ Map OUTSIDE transaction (fix CS0165 + cleaner)
            var payload = _mapper.Map<Models.PriceChangeHeader>(dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // ===============================
                // VALIDATION
                // ===============================
                if (dto.PriceChangeStoreMaps == null || !dto.PriceChangeStoreMaps.Any())
                {
                    throw new ValidationException("At least one store mapping is required.");
                }

                if (dto.PriceChangeDetails == null || !dto.PriceChangeDetails.Any())
                {
                    throw new ValidationException("Price change details are required.");
                }

                // ===============================
                // STORE → COMPANY
                // ===============================
                var requestedStoreIds = dto.PriceChangeStoreMaps
                    .Select(x => x.StoreId)
                    .Distinct()
                    .ToList();

                var stores = await _context.StoreMasters
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();

                var storeMaster = stores.FirstOrDefault();
                if (storeMaster == null)
                {
                    throw new NotFoundException("Store not found.");
                }

                payload.CompanyId = storeMaster.CompanyId;

                // ===============================
                // ADD HEADER
                // ===============================
                _context.PriceChangeHeaders.Add(payload);

                // ===============================
                // STORE MAP (MANUAL SAFE WAY)
                // ===============================
                payload.PriceChangeStoreMaps = dto.PriceChangeStoreMaps
                    .Select(x =>
                    {
                        var store = stores.FirstOrDefault(s => s.Id == x.StoreId);
                        if (store == null)
                            throw new NotFoundException($"Store with ID {x.StoreId} not found.");

                        return new PriceChangeStoreMap
                        {
                            StoreId = store.Id
                        };
                    }).ToList();

                // ===============================
                // DETAILS
                // ===============================
                var requestedItemIds = dto.PriceChangeDetails
                    .Select(x => x.ItemId)
                    .Distinct()
                    .ToList();

                var itemMasters = await _context.ItemMasters
                    .Include(x => x.OutletPrice)
                    .Include(x => x.WholesalePrice)
                    .Include(x => x.DeliveryMartPrice)
                    .Where(x => requestedItemIds.Contains(x.Id))
                    .ToListAsync();

                var costs = await InventoryHelper.GetUnitCostAsync(_context, requestedItemIds);

                payload.PriceChangeDetails = dto.PriceChangeDetails
                    .Select(x =>
                    {
                        var item = itemMasters.FirstOrDefault(i => i.Id == x.ItemId);
                        if (item == null)
                            throw new NotFoundException($"Item Master with ID {x.ItemId} not found.");

                        return new PriceChangeDetail
                        {
                            ItemId = x.ItemId,

                            CurrentPrice = item.OutletPrice?.PriceExcTax2dp ?? 0,
                            NewPrice = x.NewPrice,

                            CurrentWholesalePrice = item.WholesalePrice?.PriceExcTax2dp ?? 0,
                            NewWholesalePrice = x.NewWholesalePrice,

                            CurrentDeliveryMartPrice = item.DeliveryMartPrice?.PriceExcTax2dp ?? 0,
                            NewDeliveryMartPrice = x.NewDeliveryMartPrice,
                        };
                    }).ToList();

                // ===============================
                // SAVE
                // ===============================
                await _context.SaveChangesAsync();

                // ===============================
                // CACHE
                // ===============================
                await _cacheService.DeleteByPrefixAsync("price_change:list:*");

                await _cacheService.SetObjectAsync(
                    $"price_change:{payload.Id}",
                    _mapper.Map<PriceChangeHeaderReadDto>(payload),
                    TimeSpan.FromSeconds(1)
                );
            });

            // ===============================
            // RETURN
            // ===============================
            return await GetByIdAsync(payload.Id);
        }




        private async Task ValidateUpdateDto(int id, PriceChangeHeaderUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================


            // ==========================
            // STORE MAP VALIDATION
            // ==========================
            if (dto.PriceChangeStoreMaps == null || !dto.PriceChangeStoreMaps.Any())
            {
                throw new ValidationException("At least one store mapping is required.");
            }


            var requestedStoreIds = dto.PriceChangeStoreMaps
                .Select(x => x.StoreId)
                .Distinct()
                .ToList();


            var stores = await _context.StoreMasters
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();


            if (!stores.Any())
                throw new NotFoundException("Store not found.");

            if (dto.PriceChangeStoreMaps != null && dto.PriceChangeStoreMaps.Any())
            {
                foreach (var ccs in dto.PriceChangeStoreMaps)
                {
                    var store = stores.FirstOrDefault(x => x.Id == ccs.StoreId);

                    if (store == null)
                        throw new NotFoundException($"Store with ID {ccs.StoreId} not found.");
                }

            }

            // ==========================
            // COST CHANGE DETAIL VALIDATION
            // ==========================
            if (dto.PriceChangeDetails == null || !dto.PriceChangeDetails.Any())
            {
                throw new ValidationException("At least one detail is required.");
            }

            var requestedItemIds = dto.PriceChangeDetails
                .Select(x => x.ItemId)
                .Distinct()
                .ToList();


            var itemMasters = await _context.ItemMasters
                    .Where(x => requestedItemIds.Contains(x.Id))
                    .ToListAsync();

            if (!itemMasters.Any())
            {
                throw new NotFoundException("Item master not found.");
            }

            if (dto.PriceChangeDetails != null && dto.PriceChangeDetails.Any())
            {
                foreach (var ccd in dto.PriceChangeDetails)
                {
                    var item = itemMasters.FirstOrDefault(x => x.Id == ccd.ItemId);

                    if (item == null)
                        throw new NotFoundException($"Item with ID {ccd.ItemId} not found.");




                }
            }






        }

        public async Task<PriceChangeHeaderReadDto> UpdateAsync(int id, PriceChangeHeaderUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.PriceChangeHeaders
                    .Include(x => x.PriceChangeDetails)
                    .Include(x => x.PriceChangeStoreMaps)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Price Change with ID {id} not found");

                if (payload.Status != "DRAFTED")
                    throw new ValidationException(
                        $"Price Change {payload.PriceChangeId} has already been effected and cannot be edited."
                    );


                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================
                if (dto.PriceChangeDetails == null || !dto.PriceChangeDetails.Any())
                {
                    throw new ValidationException("At least one detail is required.");
                }

                if (dto.PriceChangeStoreMaps == null || !dto.PriceChangeStoreMaps.Any())
                {
                    throw new ValidationException("At least one store map is required.");
                }

                // DTO is the source of truth
                var dtoItemIds = dto.PriceChangeDetails
                    .Select(x => x.ItemId)
                    .ToHashSet();


                var dtoStoreIds = dto.PriceChangeStoreMaps
                   .Select(x => x.StoreId)
                   .ToHashSet();

                // Get tracked children from payload
                var toRemoveDetail = payload.PriceChangeDetails
                    .Where(x => !dtoItemIds.Contains(x.ItemId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.PriceChangeDetails.RemoveRange(toRemoveDetail);

                //var toRemoveMaps = payload.CostChangeStoreMaps
                //    .Where(x => !dtoStoreIds.Contains(x.StoreId))
                //    .ToList();

                // var toRemoveStoreMaps = payload.CostChangeStoreMaps
                //.Where(x => !dtoStoreIds.Contains(x.StoreId))
                //.ToList();

                //_context.CostChangeStoreMaps.RemoveRange(toRemoveStoreMaps);
                // Get tracked children from payload
                var toRemoveStoreMaps = _context.PriceChangeStoreMaps
                    .Where(x => x.PriceChangeId == id)
                    .Where(x => !dtoStoreIds.Contains(x.StoreId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.PriceChangeStoreMaps.RemoveRange(toRemoveStoreMaps);

                // ============================
                // 4️⃣ Lookup data
                // ============================



                var itemMasters = await _context.ItemMasters
                    .Include(x => x.ItemSupplierPrimary)
                    .Where(x => dtoItemIds.Contains(x.Id))
                    .ToListAsync();



                var stores = await _context.StoreMasters
                        .Where(x => dtoStoreIds.Contains(x.Id))
                        .ToListAsync();

                // ============================
                // 5️⃣ UPDATE / INSERT
                // ============================

                //var existingStoreIds = payload.CostChangeStoreMaps
                //    .Select(x => x.StoreId)
                //    .ToHashSet();

                foreach (var dtoMap in dto.PriceChangeStoreMaps)
                {

                    var existing = payload.PriceChangeStoreMaps.FirstOrDefault(x => x.StoreId == dtoMap.StoreId);

                    if (existing == null)
                    {
                        payload.PriceChangeStoreMaps.Add(new PriceChangeStoreMap
                        {
                            StoreId = dtoMap.StoreId
                        });
                    }
                }



                var requestedItemIds = dto.PriceChangeDetails.Select(x => x.ItemId).Distinct().ToList();

                var costs = await InventoryHelper.GetUnitCostAsync(_context, requestedItemIds);




                foreach (var dtoDetail in dto.PriceChangeDetails)
                {
                    var itemMaster = itemMasters.FirstOrDefault(x => x.Id == dtoDetail.ItemId);
                    if (itemMaster == null)
                    {
                        throw new NotFoundException($"Item Master with ID {dtoDetail.ItemId} not found.");

                    }


                    var existing = payload.PriceChangeDetails
                        .FirstOrDefault(x => x.ItemId == dtoDetail.ItemId);


                    
                    decimal currentPrice = itemMaster.OutletPrice?.PriceExcTax2dp ?? 0;
                    decimal wholesalePrice = itemMaster.WholesalePrice?.PriceExcTax2dp ?? 0;
                    decimal deliveryMartPrice = itemMaster.DeliveryMartPrice?.PriceExcTax2dp ?? 0;

                 

                    if (existing != null)
                    {

                        existing.CurrentPrice = currentPrice;
                        existing.NewPrice = dtoDetail.NewPrice;
                        existing.CurrentWholesalePrice = wholesalePrice;
                        existing.NewWholesalePrice = dtoDetail.NewWholesalePrice;
                        existing.CurrentDeliveryMartPrice = deliveryMartPrice;
                        existing.NewDeliveryMartPrice = dtoDetail.NewDeliveryMartPrice;
                    }
                    else
                    {
                        // INSERT
                        payload.PriceChangeDetails.Add(new PriceChangeDetail
                        {
                            ItemId = dtoDetail.ItemId,

                            CurrentPrice = currentPrice,
                            NewPrice = dtoDetail.NewPrice,
                            CurrentWholesalePrice = wholesalePrice,
                            NewWholesalePrice = dtoDetail.NewWholesalePrice,
                            CurrentDeliveryMartPrice = deliveryMartPrice,
                            NewDeliveryMartPrice = dtoDetail.NewDeliveryMartPrice

                        });
                    }
                }

                if (payload.PriceChangeDetails.Count() <= 0)
                {
                    throw new NotFoundException($"Price change details is required.");
                }

                //if (payload.CostChangeStoreMaps.Count() <= 0)
                //{
                //    throw new NotFoundException($"Cost change store map is required.");
                //}

                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("price_change:list:*");
            });

            return await GetByIdAsync(id);
        }


        public async Task<PriceChangeHeaderReadDto> EffectStatusAsync(int id, PriceChangeHeaderStatus dto)
        {

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.PriceChangeHeaders
                    .Include(x => x.PriceChangeDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Price Change with ID {id} not found");

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException(
                        $"Price Change {payload.PriceChangeId} has already been effected.");
                }

                payload.Status = "EFFECTED";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "PRICE_CHANGE",
                    entityId: payload.Id,
                    status: "EFFECTED",
                    action: "APPROVE",
                    remark: $"Price Change with number {payload.PriceChangeId} has been effected{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

                //var supplierContractMaster = await _context.SupplierContractMasters.Include(x => x.PurchaseTaxRate).ToListAsync();

                //foreach(var detail in payload.CostChangeDetails)
                //{
                //    var supplierContract = supplierContractMaster.FirstOrDefault(x => x.Id == sm.SupplierContractId);
                //    var newSupplierMap = new ItemSupplierMap
                //    {
                //        ItemId = newItemId,
                //        SupplierId = sm.SupplierId,
                //        SupplierContractId = sm.SupplierContractId,
                //        UnitCostExclTax = sm.UnitCostExclTax,
                //        IsPrimary = sm.IsPrimary,
                //        PurchaseTaxRatePercentage = supplierContract?.PurchaseTaxRate?.TaxRatePercentage ?? 0,
                //        PurchaseTaxId = supplierContract?.PurchaseTaxRateId ?? 0,
                //        IsActive = true
                //    };

                //    _ = _cacheService.CreateQueueCostChangeAsync(newSupplierMap);
                //}

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("price_change:list:*");
            });

            return await GetByIdAsync(id);


        }



        public async Task<Stream> DownloadPriceChangeTemplate()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Files", "Template", "PriceChangeTemplate.xlsx");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage(new FileInfo(filePath));
            var worksheet = package.Workbook.Worksheets[0];
            if (worksheet == null)
                throw new InvalidOperationException("The required worksheet was not found.");
            const int maxRows = 5000;

            if (worksheet.Dimension != null)
                worksheet.Cells.Clear();

            // Headers
            worksheet.Cells[1, 1].Value = "Item Code";
            worksheet.Cells[1, 1].Style.Font.Bold = true;
            worksheet.Cells[1, 2].Value = "New Price";
            worksheet.Cells[1, 2].Style.Font.Bold = true;
            worksheet.Cells[1, 3].Value = "New Whole Sale Price";
            worksheet.Cells[1, 3].Style.Font.Bold = true;
            worksheet.Cells[1, 4].Value = "New Delivery Mart Price";
            worksheet.Cells[1, 4].Style.Font.Bold = true;

            // Lock all cells first
            worksheet.Cells.Style.Locked = true;

            // unlock input area only
            worksheet.Cells[$"A2:A{maxRows}"].Style.Locked = false;
            worksheet.Cells[$"B2:B{maxRows}"].Style.Locked = false;
            worksheet.Cells[$"C2:C{maxRows}"].Style.Locked = false;
            worksheet.Cells[$"D2:D{maxRows}"].Style.Locked = false;

            // Force text format for Item Code only
            worksheet.Cells[$"A2:A{maxRows}"].Style.Numberformat.Format = "@";

            //  Number format for price columns
            worksheet.Cells[$"B2:D{maxRows}"].Style.Numberformat.Format = "#,##0.00";

            // ✅ Border for all 4 columns
            using (var range = worksheet.Cells[$"A1:D{maxRows}"])
            {
                range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }

            // Validation for Item Code
            worksheet.DataValidations.Clear();
            var validation = worksheet.DataValidations.AddCustomValidation($"A2:A{maxRows}");
            validation.ShowErrorMessage = true;
            validation.ErrorTitle = "Invalid Item Code";
            validation.Error = "Item Code must not contain spaces and must be ≤ 100 characters.";
            validation.ShowInputMessage = true;
            validation.PromptTitle = "Item Code";
            validation.Prompt = "Enter Item Code without spaces. Max 100 characters.";
            validation.Formula.ExcelFormula = @"AND(LEN(A2)<=100,ISERROR(FIND("" "",A2)))";

            // Hide only unused columns (5 onwards)
            for (int col = 5; col <= 20; col++)
                worksheet.Column(col).Hidden = true;

            // Protect sheet
            worksheet.Protection.SetPassword("123");
            worksheet.Protection.AllowSelectLockedCells = false;
            worksheet.Protection.AllowSelectUnlockedCells = true;
            worksheet.Protection.IsProtected = true;

            worksheet.Cells.AutoFitColumns();
            worksheet.View.FreezePanes(2, 1);

            var stream = new MemoryStream();
            await package.SaveAsAsync(stream);
            stream.Position = 0;
            return stream;
        }


        private string GenerateErrorExcel(List<ImportPriceChangeErrorRow> errors, string folderPath)
        {
            var fileName = $"error_stocktake_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            var fullPath = Path.Combine(folderPath, fileName);

            using var workbook = new XLWorkbook();
            var ws = workbook.AddWorksheet("Errors");

            ws.Cell(1, 1).Value = "Row";
            ws.Cell(1, 2).Value = "Item Code";
            ws.Cell(1, 3).Value = "New Price";
            ws.Cell(1, 4).Value = "New Whole Sale Price";
            ws.Cell(1, 5).Value = "New Delivery Mart Price";
            ws.Cell(1, 4).Value = "Error";

            int row = 2;

            foreach (var e in errors)
            {
                ws.Cell(row, 1).Value = e.RowNumber;
                ws.Cell(row, 2).Value = e.ItemCode;
                ws.Cell(row, 3).Value = e.NewPrice;
                ws.Cell(row, 4).Value = e.NewWholeSalePrice;
                ws.Cell(row, 5).Value = e.NewDeliveryMartPrice;
                ws.Cell(row, 6).Value = e.ErrorMessage;

                ws.Range(row, 1, row, 6)
                  .Style.Fill.BackgroundColor = XLColor.LightPink;

                row++;
            }

            ws.Columns().AdjustToContents();

            workbook.SaveAs(fullPath);

            return fullPath;
        }

        public async Task<string> UploadPriceChangeExcel(int priceChangeId, IFormFile file)
        {
            var importData = new List<UploadPriceChangeDto>();
            var errorRows = new List<ImportPriceChangeErrorRow>();

            var folderPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "Files",
                    "ImportLogs",
                    "PriceChange"
                    );

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{file.FileName}";
            var fullPath = Path.Combine(folderPath, fileName);

            using (var fileStream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            // ✅ DB log only, no disk saving
            var importLog = new Models.ImportLog
            {
                FileName = file.FileName,
                ImportType = "PRICE_CHANGE",
                ImportStatus = false,
            };
            _context.ImportLogs.Add(importLog);

            try
            {
                // 1. Validate PriceChange exists
                var priceChange = await _context.PriceChangeHeaders
                    .FirstOrDefaultAsync(x => x.Id == priceChangeId);

                if (priceChange == null)
                    throw new NotFoundException($"Price Change with ID {priceChangeId} not found.");

                // 2. Read Excel from memory
                using var stream = file.OpenReadStream();
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed()?.RowsUsed().ToList();

                if (rows == null || rows.Count <= 1)
                    throw new ValidationException("Excel file contains no data.");

                importLog.TotalRows = rows.Count - 1;

                // 3. Collect ItemCodes for lookup
                var itemCodesFromExcel = new List<string>();
                for (int i = 1; i < rows.Count; i++)
                {
                    var itemCode = rows[i].Cell(1).GetString()?.Trim();
                    if (!string.IsNullOrWhiteSpace(itemCode))
                        itemCodesFromExcel.Add(itemCode);
                }

                if (!itemCodesFromExcel.Any())
                    throw new ValidationException("No valid Item Codes found in the file.");

                // 4. Lookup ItemMaster by ItemCode
                var distinctItemCodes = itemCodesFromExcel.Distinct().ToList();
                var itemMasterList = await _context.ItemMasters
                    .Where(x => distinctItemCodes.Contains(x.ItemCode))
                    .Select(x => new {
                        x.Id,
                        x.ItemCode,
                        CurrentPrice = x.OutletPrice != null ? x.OutletPrice.SellPrice : 0,
                        CurrentWholesalePrice = x.WholesalePrice != null ? x.WholesalePrice.SellPrice : 0,
                        CurrentDeliveryMartPrice = x.DeliveryMartPrice != null ? x.DeliveryMartPrice.SellPrice : 0,
                    })
                    .ToListAsync();

                var itemMasterLookup = itemMasterList.ToDictionary(x => x.ItemCode, x => x);

                // 5. Validate each row
                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];
                    var itemCode = row.Cell(1).GetString()?.Trim();

                    if (string.IsNullOrWhiteSpace(itemCode))
                        continue;

                    // Validate ItemCode exists
                    if (!itemMasterLookup.ContainsKey(itemCode))
                    {
                        errorRows.Add(new ImportPriceChangeErrorRow
                        {
                            RowNumber = i + 1,
                            ItemCode = itemCode,
                            ErrorMessage = $"Item Code '{itemCode}' not found in Item Master."
                        });
                        continue;
                    }

                    // Read price columns — all optional but must be valid decimal if provided
                    var newPriceStr = row.Cell(2).GetString()?.Trim();
                    var newWholeSalePriceStr = row.Cell(3).GetString()?.Trim();
                    var newDeliveryMartPriceStr = row.Cell(4).GetString()?.Trim();

                    // ✅ All required — check empty first
                    if (string.IsNullOrWhiteSpace(newPriceStr))
                    {
                        errorRows.Add(new ImportPriceChangeErrorRow
                        {
                            RowNumber = i + 1,
                            ItemCode = itemCode,
                            ErrorMessage = "New Price is required."
                        });
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(newWholeSalePriceStr))
                    {
                        errorRows.Add(new ImportPriceChangeErrorRow
                        {
                            RowNumber = i + 1,
                            ItemCode = itemCode,
                            ErrorMessage = "New Whole Sale Price is required."
                        });
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(newDeliveryMartPriceStr))
                    {
                        errorRows.Add(new ImportPriceChangeErrorRow
                        {
                            RowNumber = i + 1,
                            ItemCode = itemCode,
                            ErrorMessage = "New Delivery Mart Price is required."
                        });
                        continue;
                    }

                    // ✅ Validate decimal
                    if (!decimal.TryParse(newPriceStr, out var parsedPrice))
                    {
                        errorRows.Add(new ImportPriceChangeErrorRow
                        {
                            RowNumber = i + 1,
                            ItemCode = itemCode,
                            ErrorMessage = $"New Price '{newPriceStr}' is not a valid number."
                        });
                        continue;
                    }

                    if (!decimal.TryParse(newWholeSalePriceStr, out var parsedWholeSale))
                    {
                        errorRows.Add(new ImportPriceChangeErrorRow
                        {
                            RowNumber = i + 1,
                            ItemCode = itemCode,
                            ErrorMessage = $"New Whole Sale Price '{newWholeSalePriceStr}' is not a valid number."
                        });
                        continue;
                    }

                    if (!decimal.TryParse(newDeliveryMartPriceStr, out var parsedDeliveryMart))
                    {
                        errorRows.Add(new ImportPriceChangeErrorRow
                        {
                            RowNumber = i + 1,
                            ItemCode = itemCode,
                            ErrorMessage = $"New Delivery Mart Price '{newDeliveryMartPriceStr}' is not a valid number."
                        });
                        continue;
                    }

                    importData.Add(new UploadPriceChangeDto
                    {
                        ItemCode = itemCode,
                        NewPrice = parsedPrice,
                        NewWholeSalePrice = parsedWholeSale,
                        NewDeliveryMartPrice = parsedDeliveryMart
                    });
                }

                // 6. If any errors, stop
                // 6. If any errors, stop and return error file
                if (errorRows.Any())
                {
                    var errorFile = GenerateErrorExcel(errorRows, folderPath);
                    importLog.ImportStatus = false;
                    importLog.ErrorFilePath = errorFile;
                    await _context.SaveChangesAsync();
                    throw new ValidationException($"Import failed. {errorRows.Count} rows contain errors.");
                }

                // 7. Get existing PriceChange details
                var existingDetails = await _context.PriceChangeDetails
                    .Where(x => x.PriceChangeId == priceChangeId)
                    .ToListAsync();

                // 8. Remove details no longer in import
                var importedItemIds = importData
                    .Select(x => itemMasterLookup[x.ItemCode!].Id)
                    .Distinct()
                    .ToList();

                var toRemove = existingDetails
                    .Where(x => !importedItemIds.Contains(x.ItemId))
                    .ToList();

                if (toRemove.Any())
                    _context.PriceChangeDetails.RemoveRange(toRemove);

                // 9. Upsert — update existing, insert new
                var existingLookup = existingDetails.ToDictionary(x => x.ItemId);

                var toInsert = new List<Models.PriceChangeDetail>();

                foreach (var data in importData)
                {
                    var master = itemMasterLookup[data.ItemCode!];

                    if (existingLookup.TryGetValue(master.Id, out var existing))
                    {
                        // ✅ UPDATE — refresh current prices + update new prices
                        existing.CurrentPrice = master.CurrentPrice;
                        existing.NewPrice = data.NewPrice ?? 0;
                        existing.CurrentWholesalePrice = master.CurrentWholesalePrice;
                        existing.NewWholesalePrice = data.NewWholeSalePrice ?? 0;
                        existing.CurrentDeliveryMartPrice = master.CurrentDeliveryMartPrice;
                        existing.NewDeliveryMartPrice = data.NewDeliveryMartPrice ?? 0;
                    }
                    else
                    {
                        // ✅ INSERT — fetch current prices from ItemMaster
                        toInsert.Add(new Models.PriceChangeDetail
                        {
                            PriceChangeId = priceChangeId,
                            ItemId = master.Id,
                            CurrentPrice = master.CurrentPrice,
                            NewPrice = data.NewPrice ?? 0,
                            CurrentWholesalePrice = master.CurrentWholesalePrice,
                            NewWholesalePrice = data.NewWholeSalePrice ?? 0,
                            CurrentDeliveryMartPrice = master.CurrentDeliveryMartPrice,
                            NewDeliveryMartPrice = data.NewDeliveryMartPrice ?? 0
                        });
                    }
                }
                if (toInsert.Any())
                    await _context.PriceChangeDetails.AddRangeAsync(toInsert);

                await _context.SaveChangesAsync();

                importLog.ImportStatus = true;
                await _context.SaveChangesAsync();

                return "Price Change imported successfully.";
            }
            catch (Exception ex)
            {
                importLog.ImportStatus = false;
                importLog.ErrorFilePath = ex.Message;
                await _context.SaveChangesAsync();
                throw;
            }
        }
    }
}

