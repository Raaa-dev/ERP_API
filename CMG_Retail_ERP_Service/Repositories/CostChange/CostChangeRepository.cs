
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using Azure.Core;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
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


namespace CMG_Retail_ERP_Service.Repositories.CostChange
{
    public class CostChangeRepository : BaseRepository, ICostChangeRepository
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

        public CostChangeRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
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

        private string CreateCacheKey(string search, PaginationFilter pageFilter, CostChangeFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"cost_change:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "cost_change:list:" + Convert.ToHexString(hashBytes);
            }
        }


        public async Task<PagedResponse<IEnumerable<CostChangeReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, CostChangeFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<CostChangeReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.CostChangeHeaders
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.Company)
                    .Include(x => x.CreatedByUser)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.CostChangeName).ToLower().Contains(val));
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }

                if (filter.StoreId != null)
                {
                    var costChangeStoreMap = await _context.CostChangeStoreMaps.Where(x => x.StoreId == filter.StoreId).Select(x => x.CostChangeId).ToListAsync();

                    queryable = queryable.Where(x => costChangeStoreMap.Contains(x.Id));

                }

                if (filter.CostChangeCode != null)
                {

                    queryable = queryable.Where(x => (x.CostChangeCode).ToLower().Contains(filter.CostChangeCode));

                }


                if (filter.CostChangeName != null)
                {

                    queryable = queryable.Where(x => (x.CostChangeName).ToLower().Contains(filter.CostChangeName));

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

                if (filter.TransactionType != null)
                {
                    queryable = queryable.Where(x => x.TransactionType == filter.TransactionType);
                }

                if (filter.SupplierId != null)
                {
                    queryable = queryable.Where(x => x.SupplierId == filter.SupplierId);
                }

                if (filter.SupplierContractId != null)
                {
                    queryable = queryable.Where(x => x.SupplierContractId == filter.SupplierContractId);
                }

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.TransactionType != null)
                {
                    queryable = queryable.Where(x => x.TransactionType == filter.TransactionType);
                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<CostChangeReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<CostChangeReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<CostChangeReadDto> GetByIdAsync(int id)
        {
            var readDto = new CostChangeReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "COST_CHANGE"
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

            var entity = await _context.CostChangeHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.Company)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.CostChangeStoreMaps)
                        .ThenInclude(x => x.Store)
                    .Include(x => x.CostChangeDetails)
                        .ThenInclude(x => x.Item)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Cost Change with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<CostChangeReadDto>(entity);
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
        private async Task ValidateCreateDto(CostChangeWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================


            if (!await _context.SupplierContractMasters.AnyAsync(x => x.Id == dto.SupplierContractId))
                throw new NotFoundException($"Supplier Contract with ID {dto.SupplierContractId} not found.");



            // ==========================
            // STORE MAP VALIDATION
            // ==========================
            if (dto.CostChangeStoreMaps == null || !dto.CostChangeStoreMaps.Any())
            {
                throw new ValidationException("At least one store mapping is required.");
            }


            var requestedStoreIds = dto.CostChangeStoreMaps
                .Select(x => x.StoreId)
                .Distinct()
                .ToList();


            var stores = await _context.StoreMasters
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();


            if (!stores.Any())
                throw new NotFoundException("Store not found.");

            if (dto.CostChangeStoreMaps != null && dto.CostChangeStoreMaps.Any())
            {
                foreach (var ccs in dto.CostChangeStoreMaps)
                {
                    var store = stores.FirstOrDefault(x => x.Id == ccs.StoreId);

                    if (store == null)
                        throw new NotFoundException($"Store with ID {ccs.StoreId} not found.");
                }

            }

            // ==========================
            // COST CHANGE DETAIL VALIDATION
            // ==========================
            if (dto.CostChangeDetails == null || !dto.CostChangeDetails.Any())
            {
                throw new ValidationException("At least one detail is required.");
            }

            var requestedItemIds = dto.CostChangeDetails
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

            if (dto.CostChangeDetails != null && dto.CostChangeDetails.Any())
            {
                foreach (var ccd in dto.CostChangeDetails)
                {
                    var item = itemMasters.FirstOrDefault(x => x.Id == ccd.ItemId);

                    if (item == null)
                        throw new NotFoundException($"Item with ID {ccd.ItemId} not found.");

                  


                }
            }







        }



        public async Task<CostChangeReadDto> CreateAsync(CostChangeWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // Map DTO → entity
            var payload = _mapper.Map<Models.CostChangeHeader>(dto);



            await ExecuteInTransactionAsync(async () =>
            {
                if (dto.CostChangeStoreMaps == null || !dto.CostChangeStoreMaps.Any())
                {
                    throw new ValidationException("At least one store mapping is required.");
                }

                //FIND COMPANY ID
                var requestedStoreIds = dto.CostChangeStoreMaps
                    .Select(x => x.StoreId)
                    .Distinct()
                    .ToList();
                var stores = await _context.StoreMasters
                        .Where(x => requestedStoreIds.Contains(x.Id))
                        .ToListAsync();

                var storeMaster = stores.FirstOrDefault();
                if (storeMaster != null)
                {
                    payload.CompanyId = storeMaster.CompanyId;
                }

                var contract = await _context.SupplierContractMasters.FirstOrDefaultAsync(x => x.Id == dto.SupplierContractId);
                if (contract == null)
                {
                    throw new NotFoundException($"Supplier with Contract ID {dto.SupplierContractId} not found.");
                }

                payload.SupplierId = contract.SupplierId;
              
                // Add header, EF tracks it but does not save yet
                _context.CostChangeHeaders.Add(payload);

                if (dto.CostChangeStoreMaps != null && dto.CostChangeStoreMaps.Any())
                {
                    

                    foreach (var ccsm in payload.CostChangeStoreMaps)
                    {
                        var store = stores.FirstOrDefault(x => x.Id == ccsm.StoreId);
                        if(store == null)
                        {
                            throw new NotFoundException($"Store with ID {ccsm.StoreId} not found.");

                        }

                        ccsm.StoreId = store.Id;


                    }

                }


                // Prepare details using navigation property

                if (dto.CostChangeDetails != null && dto.CostChangeDetails.Any())
                {
                    var requestedItemIds = dto.CostChangeDetails.Select(x => x.ItemId).Distinct().ToList();

                    var itemMasters = await _context.ItemMasters.Include(x => x.ItemSupplierPrimary).Where(x => requestedItemIds.Contains(x.Id)).ToListAsync();

            

                    var costs = await InventoryHelper.GetUnitCostAsync(_context, requestedItemIds);


                    foreach (var ccd in payload.CostChangeDetails)
                    {
                        var itemMaster = itemMasters.FirstOrDefault(x => x.Id == ccd.ItemId);
                        if (itemMaster == null)
                        {
                            throw new NotFoundException($"Item Master with ID {ccd.ItemId} not found.");

                        }

                        if (itemMaster.ItemSupplierPrimary != null)
                        {
                            if(itemMaster.ItemSupplierPrimary?.SupplierContractId != dto.SupplierContractId)
                            {
                                throw new ValidationException(
                                     $"Item ID {ccd.ItemId} does not have an active supplier contract {contract.ContractCode}."
                                 );


                            }
                        }

                        //if (!costs.TryGetValue(ccd.ItemId, out var currentCost))
                        //{
                        //    throw new ValidationException(
                        //        $"Current cost not found for ItemId {ccd.ItemId}"
                        //    );
                        //}

                        decimal currentCost = itemMaster.ItemSupplierPrimary?.UnitCostExclTax ?? 0 ;

                        if (ccd.NewCost == currentCost)
                        {
                            throw new ValidationException(
                               $"New cost can not be the same current cost! {ccd.NewCost}"
                           );
                        }



                        ccd.ItemId = ccd.ItemId;
                        ccd.NewCost = ccd.NewCost;
                        ccd.CurrentCost = currentCost;


                    }

                }


                if(payload.CostChangeDetails.Count() <= 0)
                {
                    throw new NotFoundException($"Cost change details is required.");
                }

                if (payload.CostChangeStoreMaps.Count() <= 0)
                {
                    throw new NotFoundException($"Cost change store map is required.");
                }


                // Save everything at once
                await _context.SaveChangesAsync();

                // Clear cache & optionally cache the entity
                await _cacheService.DeleteByPrefixAsync("cost_change:list:*");
                await _cacheService.SetObjectAsync(
                    $"cost_change:{payload.Id}",
                    _mapper.Map<CostChangeReadDto>(payload),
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




        private async Task ValidateUpdateDto(int id, CostChangeUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================


            if (!await _context.SupplierContractMasters.AnyAsync(x => x.Id == dto.SupplierContractId))
                throw new NotFoundException($"Supplier Contract with ID {dto.SupplierContractId} not found.");



            // ==========================
            // STORE MAP VALIDATION
            // ==========================
            if (dto.CostChangeStoreMaps == null || !dto.CostChangeStoreMaps.Any())
            {
                throw new ValidationException("At least one store mapping is required.");
            }


            var requestedStoreIds = dto.CostChangeStoreMaps
                .Select(x => x.StoreId)
                .Distinct()
                .ToList();


            var stores = await _context.StoreMasters
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();


            if (!stores.Any())
                throw new NotFoundException("Store not found.");

            if (dto.CostChangeStoreMaps != null && dto.CostChangeStoreMaps.Any())
            {
                foreach (var ccs in dto.CostChangeStoreMaps)
                {
                    var store = stores.FirstOrDefault(x => x.Id == ccs.StoreId);

                    if (store == null)
                        throw new NotFoundException($"Store with ID {ccs.StoreId} not found.");
                }

            }

            // ==========================
            // COST CHANGE DETAIL VALIDATION
            // ==========================
            if (dto.CostChangeDetails == null || !dto.CostChangeDetails.Any())
            {
                throw new ValidationException("At least one detail is required.");
            }

            var requestedItemIds = dto.CostChangeDetails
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

            if (dto.CostChangeDetails != null && dto.CostChangeDetails.Any())
            {
                foreach (var ccd in dto.CostChangeDetails)
                {
                    var item = itemMasters.FirstOrDefault(x => x.Id == ccd.ItemId);

                    if (item == null)
                        throw new NotFoundException($"Item with ID {ccd.ItemId} not found.");




                }
            }






        }

        public async Task<CostChangeReadDto> UpdateAsync(int id, CostChangeUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.CostChangeHeaders
                    .Include(x => x.CostChangeDetails)
                    .Include(x => x.CostChangeStoreMaps)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Cost Change with ID {id} not found");

                if (payload.Status == "COMPLETED")
                    throw new ValidationException(
                        $"Cost Change {payload.CostChangeCode} has already been completed and cannot be edited."
                    );

                var contract = await _context.SupplierContractMasters.FirstOrDefaultAsync(x => x.Id == payload.SupplierContractId);
                if (contract == null)
                {
                    throw new NotFoundException($"Supplier with Contract ID {payload.SupplierContractId} not found.");
                }

                

                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================
                if (dto.CostChangeDetails == null || !dto.CostChangeDetails.Any())
                {
                    throw new ValidationException("At least one detail is required.");
                }

                if (dto.CostChangeStoreMaps == null || !dto.CostChangeStoreMaps.Any())
                {
                    throw new ValidationException("At least one store map is required.");
                }

                // DTO is the source of truth
                var dtoItemIds = dto.CostChangeDetails
                    .Select(x => x.ItemId)
                    .ToHashSet();


                var dtoStoreIds = dto.CostChangeStoreMaps
                   .Select(x => x.StoreId)
                   .ToHashSet();

                // Get tracked children from payload
                var toRemoveDetail = payload.CostChangeDetails
                    .Where(x => !dtoItemIds.Contains(x.ItemId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.CostChangeDetails.RemoveRange(toRemoveDetail);

                //var toRemoveMaps = payload.CostChangeStoreMaps
                //    .Where(x => !dtoStoreIds.Contains(x.StoreId))
                //    .ToList();

               // var toRemoveStoreMaps = payload.CostChangeStoreMaps
               //.Where(x => !dtoStoreIds.Contains(x.StoreId))
               //.ToList();

                //_context.CostChangeStoreMaps.RemoveRange(toRemoveStoreMaps);
                // Get tracked children from payload
                var toRemoveStoreMaps = _context.CostChangeStoreMaps
                    .Where(x => x.CostChangeId == id)
                    .Where(x => !dtoStoreIds.Contains(x.StoreId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.CostChangeStoreMaps.RemoveRange(toRemoveStoreMaps);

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

                foreach (var dtoMap in dto.CostChangeStoreMaps)
                {

                    var existing = payload.CostChangeStoreMaps.FirstOrDefault(x => x.StoreId == dtoMap.StoreId);

                    if (existing == null)
                    {
                        payload.CostChangeStoreMaps.Add(new CostChangeStoreMap
                        {
                            StoreId = dtoMap.StoreId
                        });
                    }
                }



                var requestedItemIds = dto.CostChangeDetails.Select(x => x.ItemId).Distinct().ToList();

                var costs = await InventoryHelper.GetUnitCostAsync(_context, requestedItemIds);




                foreach (var dtoDetail in dto.CostChangeDetails)
                {
                    var itemMaster = itemMasters.FirstOrDefault(x => x.Id == dtoDetail.ItemId);
                    if (itemMaster == null)
                    {
                        throw new NotFoundException($"Item Master with ID {dtoDetail.ItemId} not found.");

                    }

                    if (itemMaster.ItemSupplierPrimary != null)
                    {
                        if (itemMaster.ItemSupplierPrimary?.SupplierContractId != dto.SupplierContractId)
                        {
                            throw new ValidationException(
                                 $"Item ID {dtoDetail.ItemId} does not have an active supplier contract {contract.ContractCode}."
                             );


                        }
                    }

                    var existing = payload.CostChangeDetails
                        .FirstOrDefault(x => x.ItemId == dtoDetail.ItemId);


                    //if (!costs.TryGetValue(dtoDetail.ItemId, out var currentCost))
                    //{
                    //    throw new ValidationException(
                    //        $"Current cost not found for ItemId {dtoDetail.ItemId}"
                    //    );
                    //}
                    decimal currentCost = itemMaster.ItemSupplierPrimary?.UnitCostExclTax ?? 0;

                    if (dtoDetail.NewCost == currentCost)
                    {
                        throw new ValidationException(
                           $"New cost can not be the same current cost! {dtoDetail.NewCost}"
                       );
                    }

                    if (existing != null)
                    {
                        existing.CurrentCost = currentCost; ;
                        existing.NewCost = dtoDetail.NewCost;

                    }
                    else
                    {
                        // INSERT
                        payload.CostChangeDetails.Add(new CostChangeDetail
                        {
                            CurrentCost = currentCost,
                            ItemId = dtoDetail.ItemId,
                            NewCost = dtoDetail.NewCost

                        });
                    }
                }

                if (payload.CostChangeDetails.Count() <= 0)
                {
                    throw new NotFoundException($"Cost change details is required.");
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
                await _cacheService.DeleteByPrefixAsync("cost_change:list:*");
            });

            return await GetByIdAsync(id);
        }


        public async Task<CostChangeReadDto> EffectStatusAsync(int id, CostChangeStatusUpdateDto dto)
        {

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.CostChangeHeaders
                    .Include(x => x.CostChangeDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Cost Change with ID {id} not found");

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException(
                        $"Cost Change {payload.CostChangeCode} has already been effected.");
                }

                payload.Status = "EFFECTED";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "COST_CHANGE",
                    entityId: payload.Id,
                    status: "EFFECTED",
                    action: "APPROVE",
                    remark: $"Cost Change with number {payload.CostChangeCode} has been effected{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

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
                await _cacheService.DeleteByPrefixAsync("cost_change:list:*");
            });

            return await GetByIdAsync(id);


        }



      
    }
}

