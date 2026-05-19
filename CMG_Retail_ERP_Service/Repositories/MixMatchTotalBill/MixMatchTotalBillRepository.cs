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
using CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto;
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


namespace CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill
{
    public class MixMatchTotalBillRepository : BaseRepository, IMixMatchTotalBillRepository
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

        public MixMatchTotalBillRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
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

        private string CreateCacheKey(string search, PaginationFilter pageFilter, MixMatchBillHeaderFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"mix_match_total_bill:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "mix_match_total_bill:list:" + Convert.ToHexString(hashBytes);
            }
        }


        public async Task<PagedResponse<IEnumerable<MixMatchBillHeaderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, MixMatchBillHeaderFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<MixMatchBillHeaderReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.MixMatchBillHeaders
                    .Include(x => x.Company)
                    .Include(x => x.CreatedByUser)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.TotalBillName).ToLower().Contains(val));
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }



                if (filter.TotalBillOfferId != null)
                {

                    queryable = queryable.Where(x => (x.TotalBillOfferId).ToLower().Contains(filter.TotalBillOfferId));

                }


                if (filter.TotalBillName != null)
                {

                    queryable = queryable.Where(x => (x.TotalBillName).ToLower().Contains(filter.TotalBillName));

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
                        .Include(x => x.MixMatchBillStoreMaps
                            .Where(m => m.StoreId == storeId))
                        .Where(x => x.MixMatchBillStoreMaps.Any(m => m.StoreId == storeId));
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

                        queryable = queryable.Where(x => x.MixMatchBillStoreMaps.Any(m => m.StoreId == sstoreId && m.IsSyncPos == false));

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
                var result = _mapper.Map<IEnumerable<MixMatchBillHeaderReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<MixMatchBillHeaderReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<MixMatchBillHeaderReadDto> GetByIdAsync(int id)
        {
            var readDto = new MixMatchBillHeaderReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "MIX_AND_MATCH_TOTAL_BILL"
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

            var entity = await _context.MixMatchBillHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.Company)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.MixMatchBillStoreMaps)
                        .ThenInclude(x => x.Store)
                    .Include(x => x.MixMatchBillDetails)
                        .ThenInclude(x => x.Item)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Mix and Match Total Bill with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<MixMatchBillHeaderReadDto>(entity);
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
        private async Task ValidateCreateDto(MixMatchBillHeaderWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================



            // ==========================
            // STORE MAP VALIDATION
            // ==========================
            if (dto.MixMatchBillStoreMaps == null || !dto.MixMatchBillStoreMaps.Any())
            {
                throw new ValidationException("At least one store mapping is required.");
            }


            var requestedStoreIds = dto.MixMatchBillStoreMaps
                .Select(x => x.StoreId)
                .Distinct()
                .ToList();


            var stores = await _context.StoreMasters
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();


            if (!stores.Any())
                throw new NotFoundException("Store not found.");

            if (dto.MixMatchBillStoreMaps != null && dto.MixMatchBillStoreMaps.Any())
            {
                foreach (var ccs in dto.MixMatchBillStoreMaps)
                {
                    var store = stores.FirstOrDefault(x => x.Id == ccs.StoreId);

                    if (store == null)
                        throw new NotFoundException($"Store with ID {ccs.StoreId} not found.");
                }

            }

            // ==========================
            // COST CHANGE DETAIL VALIDATION
            // ==========================
            if (dto.MixMatchBillDetails == null || !dto.MixMatchBillDetails.Any())
            {
                throw new ValidationException("At least one detail is required.");
            }

            var requestedItemIds = dto.MixMatchBillDetails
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

            if (dto.MixMatchBillDetails != null && dto.MixMatchBillDetails.Any())
            {
                foreach (var mmd in dto.MixMatchBillDetails)
                {
                    var item = itemMasters.FirstOrDefault(x => x.Id == mmd.ItemId);

                    if (item == null)
                        throw new NotFoundException($"Item with ID {mmd.ItemId} not found.");




                }
            }



        }



        public async Task<MixMatchBillHeaderReadDto> CreateAsync(MixMatchBillHeaderWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // ✅ Map OUTSIDE transaction (fix CS0165 + cleaner)
            var payload = _mapper.Map<Models.MixMatchBillHeader>(dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // ===============================
                // VALIDATION
                // ===============================
                if (dto.MixMatchBillStoreMaps == null || !dto.MixMatchBillStoreMaps.Any())
                {
                    throw new ValidationException("At least one store mapping is required.");
                }

                if (dto.MixMatchBillDetails == null || !dto.MixMatchBillDetails.Any())
                {
                    throw new ValidationException("Mix and match details are required.");
                }

                // ===============================
                // STORE → COMPANY
                // ===============================
                var requestedStoreIds = dto.MixMatchBillStoreMaps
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
                _context.MixMatchBillHeaders.Add(payload);




                // ===============================
                // SAVE
                // ===============================
                await _context.SaveChangesAsync();



                // ===============================
                // STORE MAP (MANUAL SAFE WAY)
                // ===============================
                var storeMaps = dto.MixMatchBillStoreMaps
                    .Select(x =>
                    {
                        var store = stores.FirstOrDefault(s => s.Id == x.StoreId);
                        if (store == null)
                            throw new NotFoundException($"Store with ID {x.StoreId} not found.");

                        return new MixMatchBillStoreMap
                        {
                            StoreId = store.Id,
                            MixMatchBillId = payload.Id // ✅ use FK (cleaner)
                        };
                    }).ToList();

                _context.MixMatchBillStoreMaps.AddRange(storeMaps);

                // ===============================
                // DETAILS
                // ===============================
                var requestedItemIds = dto.MixMatchBillDetails
                    .Select(x => x.ItemId)
                    .Distinct()
                    .ToList();

                var itemMasters = await _context.ItemMasters
                    .Where(x => requestedItemIds.Contains(x.Id))
                    .ToListAsync();


                var details = dto.MixMatchBillDetails
                      .Select(x =>
                      {
                          var item = itemMasters.FirstOrDefault(i => i.Id == x.ItemId);
                          if (item == null)
                              throw new NotFoundException($"Item Master with ID {x.ItemId} not found.");

                          return new MixMatchBillDetail
                          {
                              ItemId = x.ItemId,
                              MixMatchBillId = payload.Id,
                              OfferValue = x.OfferValue,
                              MaxOfferQty = x.MaxOfferQty
                          };
                      }).ToList();

                _context.MixMatchBillDetails.AddRange(details);

                await _context.SaveChangesAsync();
                // ===============================
                // CACHE
                // ===============================
                await _cacheService.DeleteByPrefixAsync("mix_match_total_bill:list:*");


                //await _cacheService.SetObjectAsync(
                //    $"mix_match_total_bill:{payload.Id}",
                //    _mapper.Map<MixMatchBillHeader>(payload),
                //    TimeSpan.FromSeconds(1)
                //);

            });

            // ===============================
            // RETURN
            // ===============================
            return await GetByIdAsync(payload.Id);
        }




        private async Task ValidateUpdateDto(int id, MixMatchBillHeaderUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================


            // ==========================
            // STORE MAP VALIDATION
            // ==========================
            if (dto.MixMatchBillStoreMaps == null || !dto.MixMatchBillStoreMaps.Any())
            {
                throw new ValidationException("At least one store mapping is required.");
            }


            var requestedStoreIds = dto.MixMatchBillStoreMaps
                .Select(x => x.StoreId)
                .Distinct()
                .ToList();


            var stores = await _context.StoreMasters
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();


            if (!stores.Any())
                throw new NotFoundException("Store not found.");

            if (dto.MixMatchBillStoreMaps != null && dto.MixMatchBillStoreMaps.Any())
            {
                foreach (var ccs in dto.MixMatchBillStoreMaps)
                {
                    var store = stores.FirstOrDefault(x => x.Id == ccs.StoreId);

                    if (store == null)
                        throw new NotFoundException($"Store with ID {ccs.StoreId} not found.");
                }

            }

            // ==========================
            // COST CHANGE DETAIL VALIDATION
            // ==========================
            if (dto.MixMatchBillDetails == null || !dto.MixMatchBillDetails.Any())
            {
                throw new ValidationException("At least one detail is required.");
            }

            var requestedItemIds = dto.MixMatchBillDetails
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

            if (dto.MixMatchBillDetails != null && dto.MixMatchBillDetails.Any())
            {
                foreach (var ccd in dto.MixMatchBillDetails)
                {
                    var item = itemMasters.FirstOrDefault(x => x.Id == ccd.ItemId);

                    if (item == null)
                        throw new NotFoundException($"Item with ID {ccd.ItemId} not found.");




                }
            }






        }

        public async Task<MixMatchBillHeaderReadDto> UpdateAsync(int id, MixMatchBillHeaderUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.MixMatchBillHeaders
                    .Include(x => x.MixMatchBillDetails)
                    .Include(x => x.MixMatchBillStoreMaps)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Mix and Match Total Bill with ID {id} not found");

                if (payload.Status != "DRAFTED")
                    throw new ValidationException(
                        $"Mix and Match {payload.TotalBillOfferId} has already been effected and cannot be edited."
                    );


                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================
                if (dto.MixMatchBillDetails == null || !dto.MixMatchBillDetails.Any())
                {
                    throw new ValidationException("At least one detail is required.");
                }

                if (dto.MixMatchBillStoreMaps == null || !dto.MixMatchBillStoreMaps.Any())
                {
                    throw new ValidationException("At least one store map is required.");
                }

                // DTO is the source of truth
                var dtoItemIds = dto.MixMatchBillDetails
                    .Select(x => x.ItemId)
                    .ToHashSet();


                var dtoStoreIds = dto.MixMatchBillStoreMaps
                   .Select(x => x.StoreId)
                   .ToHashSet();

                // Get tracked children from payload
                var toRemoveDetail = payload.MixMatchBillDetails
                    .Where(x => !dtoItemIds.Contains(x.ItemId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.MixMatchBillDetails.RemoveRange(toRemoveDetail);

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

                foreach (var dtoMap in dto.MixMatchBillStoreMaps)
                {

                    var existing = payload.MixMatchBillStoreMaps.FirstOrDefault(x => x.StoreId == dtoMap.StoreId);

                    if (existing == null)
                    {
                        payload.MixMatchBillStoreMaps.Add(new MixMatchBillStoreMap
                        {
                            StoreId = dtoMap.StoreId
                        });
                    }
                }



                var requestedItemIds = dto.MixMatchBillDetails.Select(x => x.ItemId).Distinct().ToList();




                foreach (var dtoDetail in dto.MixMatchBillDetails)
                {
                    var itemMaster = itemMasters.FirstOrDefault(x => x.Id == dtoDetail.ItemId);
                    if (itemMaster == null)
                    {
                        throw new NotFoundException($"Item Master with ID {dtoDetail.ItemId} not found.");

                    }


                    var existing = payload.MixMatchBillDetails
                        .FirstOrDefault(x => x.ItemId == dtoDetail.ItemId);





                    if (existing != null)
                    {



                    }
                    else
                    {
                        // INSERT
                        payload.MixMatchBillDetails.Add(new MixMatchBillDetail
                        {
                            ItemId = dtoDetail.ItemId,



                        });
                    }
                }

                if (payload.MixMatchBillDetails.Count() <= 0)
                {
                    throw new NotFoundException($"Mix and Match Total Bill details is required.");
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
                await _cacheService.DeleteByPrefixAsync("mix_match_total_bill:list:*");
            });

            return await GetByIdAsync(id);
        }


        public async Task<MixMatchBillHeaderReadDto> EffectStatusAsync(int id, MixMatchBillHeaderStatusDto dto)
        {

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.MixMatchBillHeaders
                    .Include(x => x.MixMatchBillDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Mix and Match Total Bill with ID {id} not found");

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException(
                        $"Mix and Match {payload.TotalBillOfferId} has already been effected.");
                }

                payload.Status = "EFFECTED";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "MIX_AND_MATCH_TOTAL_BILL",
                    entityId: payload.Id,
                    status: "EFFECTED",
                    action: "APPROVE",
                    remark: $"Mix and Match Total Bill with number {payload.TotalBillOfferId} has been effected{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );



                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("mix_match_total_bill:list:*");
            });

            return await GetByIdAsync(id);


        }




    }
}

