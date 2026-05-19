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
using CMG_Retail_ERP_Service.Repositories.MixMatchPromotion;
using CMG_Retail_ERP_Service.Repositories.MixMatchPromotion.Dto;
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


namespace CMG_Retail_ERP_Service.Repositories.MixMatchPromotion
{
    public class MixMatchPromotionRepository : BaseRepository, IMixMatchPromotionRepository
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

        public MixMatchPromotionRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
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

        private string CreateCacheKey(string search, PaginationFilter pageFilter, MixMatchHeaderFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"mix_match_promotion:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "mix_match_promotion:list:" + Convert.ToHexString(hashBytes);
            }
        }


        public async Task<PagedResponse<IEnumerable<MixMatchHeaderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, MixMatchHeaderFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<MixMatchHeaderReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.MixMatchHeaders
                    .Include(x => x.Company)
                    //.Include(x => x.CreatedByUser)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.MixMatchName).ToLower().Contains(val));
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }



                if (filter.MixMatchId != null)
                {

                    queryable = queryable.Where(x => (x.MixMatchId).ToLower().Contains(filter.MixMatchId));

                }


                if (filter.MixMatchName != null)
                {

                    queryable = queryable.Where(x => (x.MixMatchName).ToLower().Contains(filter.MixMatchName));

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

                if (filter.Type != null)
                {
                    queryable = queryable.Where(x => x.Type == filter.Type);
                }


                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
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
                        .Include(x => x.MixMatchStoreMaps
                            .Where(m => m.StoreId == storeId))
                        .Where(x => x.MixMatchStoreMaps.Any(m => m.StoreId == storeId));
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

                        queryable = queryable.Where(x => x.MixMatchStoreMaps.Any(m => m.StoreId == sstoreId && m.IsSyncPos == false));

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
                var result = _mapper.Map<IEnumerable<MixMatchHeaderReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<MixMatchHeaderReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<MixMatchHeaderReadDto> GetByIdAsync(int id)
        {
            var readDto = new MixMatchHeaderReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "MIX_AND_MATCH_PROMOTION"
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

            var entity = await _context.MixMatchHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.Company)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.MixMatchStoreMaps)
                        .ThenInclude(x => x.Store)
                    .Include(x => x.MixMatchDetails)
                        .ThenInclude(x => x.Item)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Mix and Match with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<MixMatchHeaderReadDto>(entity);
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
        private async Task ValidateCreateDto(MixMatchHeaderWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================



            // ==========================
            // STORE MAP VALIDATION
            // ==========================
            if (dto.MixMatchStoreMaps == null || !dto.MixMatchStoreMaps.Any())
            {
                throw new ValidationException("At least one store mapping is required.");
            }


            var requestedStoreIds = dto.MixMatchStoreMaps
                .Select(x => x.StoreId)
                .Distinct()
                .ToList();


            var stores = await _context.StoreMasters
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();


            if (!stores.Any())
                throw new NotFoundException("Store not found.");

            if (dto.MixMatchStoreMaps != null && dto.MixMatchStoreMaps.Any())
            {
                foreach (var ccs in dto.MixMatchStoreMaps)
                {
                    var store = stores.FirstOrDefault(x => x.Id == ccs.StoreId);

                    if (store == null)
                        throw new NotFoundException($"Store with ID {ccs.StoreId} not found.");
                }

            }

            // ==========================
            // COST CHANGE DETAIL VALIDATION
            // ==========================
            if (dto.MixMatchDetails == null || !dto.MixMatchDetails.Any())
            {
                throw new ValidationException("At least one detail is required.");
            }

            var requestedItemIds = dto.MixMatchDetails
                .Select(x => x.ItemId)
                .Distinct()
                .ToList();

            var requestedGroupIds = dto.MixMatchDetails
               .Select(x => x.ItemGroupId)
               .Distinct()
               .ToList();


            var itemMasters = await _context.ItemMasters
                    .Where(x => requestedItemIds.Contains(x.Id))
                    .ToListAsync();

            var itemGroups = await _context.ItemGroupDetails
                    .Where(x => requestedGroupIds.Contains(x.ItemGroupId))
                    .ToListAsync();

            if (!itemMasters.Any() && !itemGroups.Any())
            {
                throw new NotFoundException("Item master or item group not found.");
            }

            if (dto.MixMatchDetails != null && dto.MixMatchDetails.Any())
            {
                foreach (var mmd in dto.MixMatchDetails)
                {

                    if (dto.Type == "PURCHASE_AT_QUANTITY")
                    {
                        

                        if (mmd.EffectType == "NO_EFFECT")
                        {
                            if (mmd.TransactionCondition != "TOTAL_QUANTITY")
                            {
                                throw new ValidationException(
                                    "Transaction condition must be 'TOTAL_QUANTITY' when Effect Type is 'NO_EFFECT'."
                                );
                            }
                            else
                            {
                                if (mmd.TotalQty < 0)
                                {
                                    throw new ValidationException(
                                       "Total Qty field is required."
                                   );
                                }
                            }
                            

                        }
                        else
                        {
                            if (mmd.TransactionCondition != "NO_TOTAL_EFFECT")
                            {
                                throw new ValidationException(
                                    "Transaction condition must be 'NO_TOTAL_EFFECT' when Effect Type is 'FIXED_PRICE'."
                                );
                            }


                        }
                    }


                    if (dto.Type == "PURCHASE_AT_AMOUNT")
                    {
                        if (mmd.EffectType == "NO_EFFECT")
                        {
                            if (mmd.TransactionCondition != "TOTAL_AMOUNT")
                            {
                                throw new ValidationException(
                                    "Transaction condition must be 'TOTAL_AMOUNT' when Effect Type is 'NO_EFFECT'."
                                );
                            }else
                            {

                                if (mmd.TotalAmount < 0)
                                {
                                    throw new ValidationException(
                                       "Total Qty field is required."
                                   );
                                }
                            }
                            

                        }
                        else
                        {
                            if (mmd.TransactionCondition != "NO_TOTAL_EFFECT")
                            {
                                throw new ValidationException(
                                    "Transaction condition must be 'NO_TOTAL_EFFECT' when Effect Type is 'FIXED_PRICE'."
                                );
                            }


                        }
                    }

                    if (mmd.ItemId == null && mmd.ItemGroupId == null)
                    {
                        throw new ValidationException("Either Item or Item Group must be provided.");
                    }


                }
            }



        }



        public async Task<MixMatchHeaderReadDto> CreateAsync(MixMatchHeaderWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // ✅ Map OUTSIDE transaction (fix CS0165 + cleaner)
            var payload = _mapper.Map<Models.MixMatchHeader>(dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // ===============================
                // VALIDATION
                // ===============================
                if (dto.MixMatchStoreMaps == null || !dto.MixMatchStoreMaps.Any())
                {
                    throw new ValidationException("At least one store mapping is required.");
                }

                if (dto.MixMatchDetails == null || !dto.MixMatchDetails.Any())
                {
                    throw new ValidationException("Mix and match details are required.");
                }

                // ===============================
                // STORE → COMPANY
                // ===============================
                var requestedStoreIds = dto.MixMatchStoreMaps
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
                _context.MixMatchHeaders.Add(payload);

                // ===============================
                // STORE MAP (MANUAL SAFE WAY)
                // ===============================
                payload.MixMatchStoreMaps = dto.MixMatchStoreMaps
                    .Select(x =>
                    {
                        var store = stores.FirstOrDefault(s => s.Id == x.StoreId);
                        if (store == null)
                            throw new NotFoundException($"Store with ID {x.StoreId} not found.");

                        return new MixMatchStoreMap
                        {
                            StoreId = store.Id
                        };
                    }).ToList();

                // ===============================
                // DETAILS
                // ===============================
                var requestedItemIds = dto.MixMatchDetails
                    .Select(x => x.ItemId)
                    .Distinct()
                    .ToList();

                var itemMasters = await _context.ItemMasters
                    .Where(x => requestedItemIds.Contains(x.Id))
                    .ToListAsync();

                var requestedGroupIds = dto.MixMatchDetails
                   .Select(x => x.ItemGroupId)
                   .Distinct()
                   .ToList();

                var itemGroups = await _context.ItemGroupDetails
                        .Where(x => requestedGroupIds.Contains(x.ItemGroupId))
                        .ToListAsync();


                payload.MixMatchDetails = dto.MixMatchDetails
                    .Select(x =>
                    {
                        var item = itemMasters.FirstOrDefault(i => i.Id == x.ItemId);
                        var itemGroup = itemGroups.FirstOrDefault(x => x.ItemGroupId == x.ItemGroupId);

                        if (item == null && itemGroup == null)
                            throw new NotFoundException($"Item or Item Group with Item ID {x.ItemId}, Group Id {x.ItemGroupId} not found.");

                     
                        return new MixMatchDetail
                        {
                            ItemId = x.ItemId,
                            MixMatchId = payload.Id,
                            ItemGroupId = x.ItemGroupId,
                            EffectType = x.EffectType,
                            FixedPrice = x.FixedPrice,
                            TransactionCondition = x.TransactionCondition,
                            TotalQty = x.TotalQty,
                            TotalAmount = x.TotalAmount
                         
                        };
                    }).ToList();

                // ===============================
                // SAVE
                // ===============================
                await _context.SaveChangesAsync();

                // ===============================
                // CACHE
                // ===============================
                await _cacheService.DeleteByPrefixAsync("mix_match_promotion:list:*");

                await _cacheService.SetObjectAsync(
                    $"mix_match_promotion:{payload.Id}",
                    _mapper.Map<MixMatchHeaderReadDto>(payload),
                    TimeSpan.FromSeconds(1)
                );
            });

            // ===============================
            // RETURN
            // ===============================
            return await GetByIdAsync(payload.Id);
        }




        private async Task ValidateUpdateDto(int id, MixMatchHeaderUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================


            // ==========================
            // STORE MAP VALIDATION
            // ==========================
            if (dto.MixMatchStoreMaps == null || !dto.MixMatchStoreMaps.Any())
            {
                throw new ValidationException("At least one store mapping is required.");
            }


            var requestedStoreIds = dto.MixMatchStoreMaps
                .Select(x => x.StoreId)
                .Distinct()
                .ToList();


            var stores = await _context.StoreMasters
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();


            if (!stores.Any())
                throw new NotFoundException("Store not found.");

            if (dto.MixMatchStoreMaps != null && dto.MixMatchStoreMaps.Any())
            {
                foreach (var ccs in dto.MixMatchStoreMaps)
                {
                    var store = stores.FirstOrDefault(x => x.Id == ccs.StoreId);

                    if (store == null)
                        throw new NotFoundException($"Store with ID {ccs.StoreId} not found.");
                }

            }

            // ==========================
            // COST CHANGE DETAIL VALIDATION
            // ==========================
            if (dto.MixMatchDetails == null || !dto.MixMatchDetails.Any())
            {
                throw new ValidationException("At least one detail is required.");
            }

            var requestedItemIds = dto.MixMatchDetails
                .Select(x => x.ItemId)
                .Distinct()
                .ToList();


            var requestedGroupIds = dto.MixMatchDetails
               .Select(x => x.ItemGroupId)
               .Distinct()
               .ToList();


            var itemMasters = await _context.ItemMasters
                    .Where(x => requestedItemIds.Contains(x.Id))
                    .ToListAsync();

            var itemGroups = await _context.ItemGroupDetails
                    .Where(x => requestedGroupIds.Contains(x.ItemGroupId))
                    .ToListAsync();

            if (!itemMasters.Any() && !itemGroups.Any())
            {
                throw new NotFoundException("Item master or item group not found.");
            }

            if (dto.MixMatchDetails != null && dto.MixMatchDetails.Any())
            {
                foreach (var mmd in dto.MixMatchDetails)
                {
                    
                  

                    if (dto.Type == "PURCHASE_AT_QUANTITY")
                    {


                        if (mmd.EffectType == "NO_EFFECT")
                        {
                            if (mmd.TransactionCondition != "TOTAL_QUANTITY")
                            {
                                throw new ValidationException(
                                    "Transaction condition must be 'TOTAL_QUANTITY' when Effect Type is 'NO_EFFECT'."
                                );
                            }
                            else
                            {
                                if (mmd.TotalQty < 0)
                                {
                                    throw new ValidationException(
                                       "Total Qty field is required."
                                   );
                                }
                            }


                        }
                        else
                        {
                            if (mmd.TransactionCondition != "NO_TOTAL_EFFECT")
                            {
                                throw new ValidationException(
                                    "Transaction condition must be 'NO_TOTAL_EFFECT' when Effect Type is 'FIXED_PRICE'."
                                );
                            }


                        }
                    }


                    if (dto.Type == "PURCHASE_AT_AMOUNT")
                    {
                        if (mmd.EffectType == "NO_EFFECT")
                        {
                            if (mmd.TransactionCondition != "TOTAL_AMOUNT")
                            {
                                throw new ValidationException(
                                    "Transaction condition must be 'TOTAL_AMOUNT' when Effect Type is 'NO_EFFECT'."
                                );
                            }
                            else
                            {

                                if (mmd.TotalAmount < 0)
                                {
                                    throw new ValidationException(
                                       "Total Qty field is required."
                                   );
                                }
                            }


                        }
                        else
                        {
                            if (mmd.TransactionCondition != "NO_TOTAL_EFFECT")
                            {
                                throw new ValidationException(
                                    "Transaction condition must be 'NO_TOTAL_EFFECT' when Effect Type is 'FIXED_PRICE'."
                                );
                            }


                        }
                    }

                    if (mmd.ItemId == null && mmd.ItemGroupId == null)
                    {
                        throw new ValidationException("Either Item or Item Group must be provided.");
                    }


                }
            }






        }

        public async Task<MixMatchHeaderReadDto> UpdateAsync(int id, MixMatchHeaderUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.MixMatchHeaders
                    .Include(x => x.MixMatchDetails)
                    .Include(x => x.MixMatchStoreMaps)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Mix and Match with ID {id} not found");

                if (payload.Status != "DRAFTED")
                    throw new ValidationException(
                        $"Mix and Match {payload.MixMatchId} has already been effected and cannot be edited."
                    );


                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================
                if (dto.MixMatchDetails == null || !dto.MixMatchDetails.Any())
                {
                    throw new ValidationException("At least one detail is required.");
                }

                if (dto.MixMatchStoreMaps == null || !dto.MixMatchStoreMaps.Any())
                {
                    throw new ValidationException("At least one store map is required.");
                }

                // DTO is the source of truth
                var dtoItemIds = dto.MixMatchDetails
                    .Select(x => x.ItemId)
                    .ToHashSet();


                var dtoStoreIds = dto.MixMatchStoreMaps
                   .Select(x => x.StoreId)
                   .ToHashSet();

                // Get tracked children from payload
                var toRemoveDetail = payload.MixMatchDetails
                    .Where(x => !dtoItemIds.Contains(x.ItemId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.MixMatchDetails.RemoveRange(toRemoveDetail);

                //var toRemoveMaps = payload.CostChangeStoreMaps
                //    .Where(x => !dtoStoreIds.Contains(x.StoreId))
                //    .ToList();

                // var toRemoveStoreMaps = payload.CostChangeStoreMaps
                //.Where(x => !dtoStoreIds.Contains(x.StoreId))
                //.ToList();

                //_context.CostChangeStoreMaps.RemoveRange(toRemoveStoreMaps);
                // Get tracked children from payload
                var toRemoveStoreMaps = _context.MixMatchStoreMaps
                    .Where(x => x.MixMatchId == id)
                    .Where(x => !dtoStoreIds.Contains(x.StoreId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.MixMatchStoreMaps.RemoveRange(toRemoveStoreMaps);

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

                foreach (var dtoMap in dto.MixMatchStoreMaps)
                {

                    var existing = payload.MixMatchStoreMaps.FirstOrDefault(x => x.StoreId == dtoMap.StoreId);

                    if (existing == null)
                    {
                        payload.MixMatchStoreMaps.Add(new MixMatchStoreMap
                        {
                            StoreId = dtoMap.StoreId
                        });
                    }
                }



                var requestedItemIds = dto.MixMatchDetails.Select(x => x.ItemId).Distinct().ToList();

                var requestedGroupIds = dto.MixMatchDetails
                       .Select(x => x.ItemGroupId)
                       .Distinct()
                       .ToList();

                var itemGroups = await _context.ItemGroupDetails
                        .Where(x => requestedGroupIds.Contains(x.ItemGroupId))
                        .ToListAsync();


                foreach (var dtoDetail in dto.MixMatchDetails)
                {
                   

                    var item = itemMasters.FirstOrDefault(i => i.Id == dtoDetail.ItemId);
                    var itemGroup = itemGroups.FirstOrDefault(x => x.ItemGroupId == x.ItemGroupId);

                    if (item == null && itemGroup == null)
                        throw new NotFoundException($"Item or Item Group with Item ID {dtoDetail.ItemId}, Group Id {dtoDetail.ItemGroupId} not found.");


                    var existing = payload.MixMatchDetails
                        .FirstOrDefault(x => x.ItemId == dtoDetail.ItemId);





                    if (existing != null)
                    {

                     

                    }
                    else
                    {
                        // INSERT
                        payload.MixMatchDetails.Add(new MixMatchDetail
                        {
                            ItemId = dtoDetail.ItemId,



                        });
                    }
                }

                if (payload.MixMatchDetails.Count() <= 0)
                {
                    throw new NotFoundException($"Mix and Match details is required.");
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
                await _cacheService.DeleteByPrefixAsync("mix_match_promotion:list:*");
            });

            return await GetByIdAsync(id);
        }


        public async Task<MixMatchHeaderReadDto> EffectStatusAsync(int id, MixMatchHeaderStatusDto dto)
        {

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.MixMatchHeaders
                    .Include(x => x.MixMatchDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Mix and Match with ID {id} not found");

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException(
                        $"Mix and Match {payload.MixMatchId} has already been effected.");
                }

                payload.Status = "EFFECTED";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "MIX_AND_MATCH_PROMOTION",
                    entityId: payload.Id,
                    status: "EFFECTED",
                    action: "APPROVE",
                    remark: $"Mix and Match with number {payload.MixMatchId} has been effected{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

         

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("mix_match_promotion:list:*");
            });

            return await GetByIdAsync(id);


        }




    }
}

