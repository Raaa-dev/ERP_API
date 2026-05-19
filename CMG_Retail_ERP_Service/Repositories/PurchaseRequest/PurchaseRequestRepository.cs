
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
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSegment.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Tax;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;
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
    public class PurchaseRequestRepository : BaseRepository, IPurchaseRequestRepository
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

        public PurchaseRequestRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
            IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository,
            IRedisCacheService cacheService, IWebHostEnvironment webHostEnvironment,
            IFileLocationRepository fileLocationRepository,
            ICurrentUserService currentUserService,IPermissionService permissionService)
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
            PurchaseRequestFilterDto filter,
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

            return $"purchase_request:list:{Convert.ToHexString(hashBytes)}";
        }



        public async Task<PagedResponse<IEnumerable<PurchaseRequestReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PurchaseRequestFilterDto filter)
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
                        .GetObjectAsync<PagedResponse<IEnumerable<PurchaseRequestReadDto>>>(cacheKey);

                    if (cachedResponse != null)
                        return cachedResponse;
                }


                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.PurchaseRequestHeaders
                    .Include(x => x.Company)
                    .Include(x => x.DeliveryLocation)
                    .Include(x => x.Store)
                    .Include(x => x.CreatedByUser)
                    .AsQueryable();

                var canReadAll = await _permissionService.HasPermissionAsync("Purchase Request", "Read All");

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
                    queryable = queryable.Where(x => (x.PurchaseRequestNo).ToLower().Contains(val) );
                }

                if (!string.IsNullOrEmpty(filter.PrNo))
                {
                    var val = filter.PrNo.ToLower();
                    queryable = queryable.Where(x => (x.PurchaseRequestNo).ToLower().Contains(val));
                }

                //if (filter.is != null)
                //{
                //    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                //}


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


                if (filter.DeliveryLocationId != null)
                {
                    queryable = queryable.Where(x => x.DeliveryLocationId == filter.DeliveryLocationId);
                }

               
                if (filter.DeliveryDateStart != null && filter.DeliveryDateEnd != null)
                {
                    var start = filter.DeliveryDateStart;
                    var end = filter.DeliveryDateEnd;

                    queryable = queryable.Where(x =>
                        x.DeliveryDate >= start &&
                        x.DeliveryDate <= end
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
                    if(filter.IsAwaitingApproval == true)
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
                                wi.ModuleCode == "PURCHASE_REQUEST" &&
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
                var result = _mapper.Map<IEnumerable<PurchaseRequestReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<PurchaseRequestReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<PurchaseRequestReadDto> GetByIdAsync(int id)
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
                            wi.ModuleCode == "PURCHASE_REQUEST" &&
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


            var readDto = new PurchaseRequestReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "PURCHASE_REQUEST"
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

            var entity = await _context.PurchaseRequestHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.Store)
                    .Include(x => x.Company)
                    .Include(x => x.DeliveryLocation)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.PurchaseRequestDetails)
                        .ThenInclude(x => x.ItemStore)
                            .ThenInclude(x => x.Item)
                    .Include(x => x.PurchaseRequestDetails)
                        .ThenInclude(x => x.Item)
                           .ThenInclude(x => x.ItemBarcodePrimary)
                    .Include(x => x.PurchaseRequestDetails)
                        .ThenInclude(x => x.OrderUom)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Purchase Request with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<PurchaseRequestReadDto>(entity);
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
        private async Task ValidateCreateDto(PurchaseRequestWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================
            //if (!await _context.ItemSubCategories.AnyAsync(x => x.Id == dto.ItemSubCategoryId))
            //    throw new NotFoundException($"Sub Category with ID {dto.ItemSubCategoryId} not found.");

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");

            //if (!await _context.CompanyMasters.AnyAsync(x => x.Id == dto.CompanyId))
            //    throw new NotFoundException($"Company with ID {dto.CompanyId} not found.");

            if(dto.DeliveryLocationId != null)
            {
                
                if (!await _context.DeliveryLocationMasters.AnyAsync(x => x.Id == dto.DeliveryLocationId))
                    throw new NotFoundException($"Delivery Location with ID {dto.DeliveryLocationId} not found.");
            }

            var requestedStoreIds = dto.PurchaseRequestDetails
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

            if (dto.PurchaseRequestDetails != null && dto.PurchaseRequestDetails.Any())
            {
                foreach (var prd in dto.PurchaseRequestDetails)
                {
                    var itemStore = itemStores.FirstOrDefault(x => x.Id == prd.ItemStoreId);

                    if (itemStore == null)
                        throw new NotFoundException($"Item Store with ID {prd.ItemStoreId} not found.");

                    if (itemStore.StoreId != dto.StoreId)
                    {
                        var item = itemMasters.FirstOrDefault(x => x.Id == itemStore.ItemId);
                        throw new ValidationException(
                            $"This item {item?.ItemDescriptionEn} does not belong to the selected store."
                        );
                    }


                }
            }

            




        }



        public async Task<PurchaseRequestReadDto> CreateAsync(PurchaseRequestWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // Map DTO → entity
            var payload = _mapper.Map<Models.PurchaseRequestHeader>(dto);



            await ExecuteInTransactionAsync(async () =>
            {
                var storeMaster = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.StoreId);
                if (storeMaster != null)
                {
                    payload.CompanyId = storeMaster.CompanyId;
                }

                // Add header, EF tracks it but does not save yet
                _context.PurchaseRequestHeaders.Add(payload);

                // Prepare details using navigation property
                var detailToInsert = new List<PurchaseRequestDetail>();

                if (dto.PurchaseRequestDetails != null && dto.PurchaseRequestDetails.Any())
                {
                    var requestedStoreIds = dto.PurchaseRequestDetails.Select(x => x.ItemStoreId).Distinct().ToList();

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

                    foreach (var prd in payload.PurchaseRequestDetails)
                    {
                        var itemStore = itemStores.First(x => x.Id == prd.ItemStoreId);
                        var itemMaster = itemMasters.First(x => x.Id == itemStore.ItemId);
                        var itemUom = itemUoms.First(x => x.Id == itemMaster.UomId);

                        prd.OrderUomId = itemMaster.UomId;
                        prd.UomQtyPerCase = itemUom.QtyPerCase;
                        prd.TotalOrder = Math.Ceiling(((itemMaster.OrderUnit ?? 1) * prd.OrderQty) * 100m) / 100m;
                        prd.ItemId = itemStore.ItemId;

                    }

                }

                // Save everything at once
                await _context.SaveChangesAsync();

                // Clear cache & optionally cache the entity
                await _cacheService.DeleteByPrefixAsync("purchase_request:list:*");
                await _cacheService.SetObjectAsync(
                    $"purchase_request:{payload.Id}",
                    _mapper.Map<PurchaseRequestReadDto>(payload),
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




        private async Task ValidateUpdateDto(int id, PurchaseRequestUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================
            //if (!await _context.ItemSubCategories.AnyAsync(x => x.Id == dto.ItemSubCategoryId))
            //    throw new NotFoundException($"Sub Category with ID {dto.ItemSubCategoryId} not found.");

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");

            //if (!await _context.CompanyMasters.AnyAsync(x => x.Id == dto.CompanyId))
            //    throw new NotFoundException($"Company with ID {dto.CompanyId} not found.");

            if (dto.DeliveryLocationId != null)
            {

                if (!await _context.DeliveryLocationMasters.AnyAsync(x => x.Id == dto.DeliveryLocationId))
                    throw new NotFoundException($"Delivery Location with ID {dto.DeliveryLocationId} not found.");
            }

            var requestedStoreIds = dto.PurchaseRequestDetails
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

            if (dto.PurchaseRequestDetails != null && dto.PurchaseRequestDetails.Any())
            {
                foreach (var prd in dto.PurchaseRequestDetails)
                {
                    var itemStore = itemStores.FirstOrDefault(x => x.Id == prd.ItemStoreId);

                    if (itemStore == null)
                        throw new NotFoundException($"Item Store with ID {prd.ItemStoreId} not found.");

                    if (itemStore.StoreId != dto.StoreId)
                    {
                        var item = itemMasters.FirstOrDefault(x => x.Id == itemStore.ItemId);
                        throw new ValidationException(
                            $"This item {item?.ItemDescriptionEn} does not belong to the selected store."
                        );
                    }


                }
            }



        }

        public async Task<PurchaseRequestReadDto> UpdateAsync(int id, PurchaseRequestUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.PurchaseRequestHeaders
                    .Include(x => x.PurchaseRequestDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Purchase Request with ID {id} not found");

                if (payload.Status != "PENDING")
                    throw new ValidationException(
                        $"Purchase Request {payload.PurchaseRequestNo} has already been submitted and cannot be edited."
                    );

                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);

         
                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================

                // DTO is the source of truth
                var dtoStoreIds = dto.PurchaseRequestDetails
                    .Select(x => x.ItemStoreId)
                    .ToHashSet();

                // Get tracked children from payload
                var toRemove = payload.PurchaseRequestDetails
                    .Where(x => !dtoStoreIds.Contains(x.ItemStoreId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.PurchaseRequestDetails.RemoveRange(toRemove);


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

                foreach (var dtoDetail in dto.PurchaseRequestDetails)
                {
                    var existing = payload.PurchaseRequestDetails
                        .FirstOrDefault(x => x.ItemStoreId == dtoDetail.ItemStoreId);

                    var itemStore = itemStores[dtoDetail.ItemStoreId];
                    var itemMaster = itemMasters[itemStore.ItemId];
                    var itemUom = itemUoms[itemMaster.UomId];

                    if (itemUom.Id <= 0)
                        throw new ValidationException($"Invalid UOM for ItemId {itemMaster.Id}");

                    var totalOrder = Math.Ceiling(
                        ((itemMaster.OrderUnit ?? 1) * dtoDetail.OrderQty) * 100
                    ) / 100;

                    if (existing != null)
                    {
                        // UPDATE
                        existing.OrderQty = dtoDetail.OrderQty;
                        existing.OrderUomId = itemUom.Id;
                        existing.UomQtyPerCase = itemUom.QtyPerCase;
                        existing.TotalOrder = totalOrder;
                    }
                    else
                    {
                        // INSERT
                        payload.PurchaseRequestDetails.Add(new PurchaseRequestDetail
                        {
                            ItemStoreId = dtoDetail.ItemStoreId,
                            OrderQty = dtoDetail.OrderQty,
                            OrderUomId = itemUom.Id,
                            UomQtyPerCase = itemUom.QtyPerCase,
                            TotalOrder = totalOrder,
                            ItemId = itemStore.ItemId
                        });
                    }
                }

                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("purchase_request:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<PurchaseRequestReadDto> SubmitStatusAsync(int id, PurchaseRequestStatusUpdateDto dto)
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
                var payload = await _context.PurchaseRequestHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Purchase Request with ID {id} not found");

                if (payload.Status != "PENDING")
                {
                    throw new ValidationException($"Purchase Request {payload.PurchaseRequestNo} is already submitted.");

                }

                payload.Status = "SUBMITTED";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "PURCHASE_REQUEST",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "SUBMIT",
                    remark: $"Purchase Request with number {payload.PurchaseRequestNo} has been submitted by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );



                // SAVE ONCE
                await _context.SaveChangesAsync();


                await _context.Database.ExecuteSqlRawAsync(
                    "SELECT fn_workflow_create(@module, @id, @userId, @remark)",
                    new NpgsqlParameter("module", "PURCHASE_REQUEST"),
                    new NpgsqlParameter("id", payload.Id),
                    new NpgsqlParameter("userId", dbUserId),
                    new NpgsqlParameter("remark", dto.Remark)
                );


                // Clear cache
                await _cacheService.DeleteByPrefixAsync("purchase_request:list:*");
            });

            return await GetByIdAsync(id);


        }

        public async Task<PurchaseRequestReadDto> ApproveStatusAsync(int id, PurchaseRequestStatusUpdateDto dto)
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
                var payload = await _context.PurchaseRequestHeaders
                    .Include(x => x.PurchaseRequestDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Purchase Request with ID {id} not found");

                if (payload.Status != "SUBMITTED")
                {
                    throw new ValidationException(
                        $"Purchase Request {payload.PurchaseRequestNo} has already been approved or has not been submitted yet.");
                }

                // 2️⃣ Call workflow approve
                bool isFinal;
                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_approve(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "PURCHASE_REQUEST"));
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
                        entityType: "PURCHASE_REQUEST",
                        entityId: payload.Id,
                        status: "SUBMITTED",
                        action: "APPROVE",
                        remark: $"Purchase Request {payload.PurchaseRequestNo} has been approved by {userMaster.Username} (step approval){(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                    );

                    await _context.SaveChangesAsync();

                }

                if (isFinal)
                {
                    
                    payload.Status = "APPROVED";

                

                    ////GETHERING MASTER
                    var requestedStoreIds = payload.PurchaseRequestDetails
                    .Select(x => x.ItemStoreId)
                    .Distinct()
                    .ToList();


                    var itemStores = await _context.ItemStoreMaps
                            .Where(x => requestedStoreIds.Contains(x.Id))
                            .ToListAsync();


                    if (!itemStores.Any())
                        throw new NotFoundException("Item store mapping not found.");


                    var itemIds = itemStores
                            .Select(x => x.ItemId)
                            .Distinct()
                            .ToList();

                    var itemMasters = await _context.ItemMasters
                            .Where(x => itemIds.Contains(x.Id))
                            .ToListAsync();

                    var itemSupplierMaps = await _context.ItemSupplierMaps
                            .Where(x => itemIds.Contains(x.ItemId))
                            .ToListAsync();



                    if (!itemMasters.Any())
                    {
                        throw new NotFoundException("Item master not found.");
                    }

                    var supplierContracts = new List<SupplierContractGroup>();
                    var usedTaxIds = new HashSet<int>();

                    foreach (var prd in payload.PurchaseRequestDetails)
                    {
                        var itemStore = itemStores.FirstOrDefault(x => x.Id == prd.ItemStoreId)
                            ?? throw new ValidationException("Item Store not found.");

                        var itemMaster = itemMasters.FirstOrDefault(x => x.Id == itemStore.ItemId)
                            ?? throw new ValidationException("Item master not found.");

                        var itemSupplierMap = itemSupplierMaps
                            .FirstOrDefault(x => x.Id == itemMaster.ItemSupplierPrimaryId)
                            ?? throw new ValidationException("Item supplier map not found.");

                        var contractId = itemSupplierMap.SupplierContractId;
                        var supplierId = itemSupplierMap.SupplierId;
                        var purchaseTaxRatePercentage = itemSupplierMap.PurchaseTaxRatePercentage;
                        var unitCostExclTax2dp = itemSupplierMap.UnitCostExclTax2dp;
                        var purchaseTaxId = itemSupplierMap?.PurchaseTaxId ?? null;

                        if (purchaseTaxId.HasValue && purchaseTaxId.Value > 0)
                        {
                            usedTaxIds.Add(purchaseTaxId.Value);
                        }


                        // 🔍 Find existing contract group
                        var contractGroup = supplierContracts
                            .FirstOrDefault(x => x.SupplierContractId == contractId);

                        // ➕ Create new group if not exists
                        if (contractGroup == null)
                        {
                            
                            contractGroup = new SupplierContractGroup
                            {
                                SupplierId = supplierId,
                                SupplierContractId = contractId,
                                PurchaseTaxRatePercentage = purchaseTaxRatePercentage,
                                PurchaseTaxId = purchaseTaxId.HasValue ? purchaseTaxId.Value : null
                            };

                            supplierContracts.Add(contractGroup);
                        }

                        // 🔁 ENTITY → DTO
                        var prdDto = new PurchaseRequestDetailReadDto
                        {
                            Id = prd.Id,
                            ItemStoreId = prd.ItemStoreId,
                            PrId = payload.Id,
                            OrderUomId = prd.OrderUomId,
                            OrderQty = prd.OrderQty,
                            TotalOrder = prd.TotalOrder,
                            UomQtyPerCase = prd.UomQtyPerCase,
                            UnitCostExclTax = unitCostExclTax2dp,
                            PurchaseTaxRatePercentage = purchaseTaxRatePercentage
                        };

                        // ✅ Add PR detail into correct contract group
                        contractGroup.PurchaseRequestDetails.Add(prdDto);


                    }

                    // 🔥 ONE DB CALL
                    if (usedTaxIds.Any())
                    {
                        await _context.TaxMasters
                            .Where(x => usedTaxIds.Contains(x.Id) && x.IsUsed == false)
                            .ExecuteUpdateAsync(setters =>
                                setters.SetProperty(x => x.IsUsed, true));
                    }


                    var supplierIds = itemSupplierMaps
                         .Select(x => x.SupplierId)
                         .Distinct()
                         .ToList();

                    var supplierMaster = await _context.SupplierMasters
                    .Where(x => supplierIds.Contains(x.Id)).ToListAsync();


                    var supplierContractIds = itemSupplierMaps
                       .Select(x => x.SupplierContractId)
                       .Distinct()
                       .ToList();

                    var contracts = await _context.SupplierContractMasters
                     .Where(x => supplierContractIds.Contains(x.Id)).ToListAsync();




                    var usedCurrencyIds = new HashSet<int>();
                    var createdPos = new List<PurchaseOrderHeader>();

                    ////////AUTO ADD TO PURCHASE ORDER
                    foreach (var sc in supplierContracts)
                    {
                        var supplier = supplierMaster.FirstOrDefault(x => x.Id == sc.SupplierId);
                        if (supplier == null)
                        {
                            throw new NotFoundException($"Supplier id {sc.SupplierId} not found.");
                        }

                        var contract = contracts.FirstOrDefault(x => x.Id == sc.SupplierContractId);
                        if (contract == null)
                        {
                            throw new NotFoundException($"Contract id {sc.SupplierContractId} not found.");
                        }
                        //Add curreny to update is used = true
                        usedCurrencyIds.Add(supplier.CurrencyId);

                        // 1️⃣ Create PO Header
                        var po = new PurchaseOrderHeader
                        {
                            PurchaseRequestNo = payload.PurchaseRequestNo,
                            CompanyId = payload.CompanyId,
                            StoreId = payload.StoreId,
                            DeliveryLocationId = payload.DeliveryLocationId,
                            SupplierId = sc.SupplierId,
                            SupplierContractId = sc.SupplierContractId,
                            Status = "HELD",
                            CurrencyId = supplier.CurrencyId,
                            RefPrId = payload.Id,
                            PurchaseTaxRatePercentage = sc.PurchaseTaxRatePercentage ?? 0,
                            PurchaseTaxRateId = sc.PurchaseTaxId,
                            MinimumBuyingLimit = contract.MinimumBuyingLimit ?? 0,
                            ConditionType = contract.ConditionType ?? null,
                            OrderLeadingTime = contract.OrderLeadingTime,
                            PurchaseOrderDetails = new List<PurchaseOrderDetail>()
                        };

                        // 2️⃣ Create PO Details from PR Details
                        foreach (var prd in sc.PurchaseRequestDetails)
                        {
                            var itemStore = itemStores.FirstOrDefault(x => x.Id == prd.ItemStoreId);
                            if (itemStore == null)
                            {
                                throw new NotFoundException($"Item Store id {prd.ItemStoreId} not found.");
                            }

                            var poDetail = new PurchaseOrderDetail
                            {
                                ItemStoreId = prd.ItemStoreId,
                                OrderUomId = prd.OrderUomId,
                                OrderQty = prd.TotalOrder,
                                UomQtyPerCase = prd.UomQtyPerCase,
                                UnitCost = prd.UnitCostExclTax,
                                PurchaseTaxRatePercentage = prd.PurchaseTaxRatePercentage,
                                UnitCostExclTax = prd.UnitCostExclTax,
                                FocQty = 0,
                                LineRemainingQty = prd.TotalOrder,
                                ItemId = itemStore.ItemId

                            };

                            // 🔗 Attach detail to header (EF will auto set PoId)
                            po.PurchaseOrderDetails.Add(poDetail);
                        }

                        // 3️⃣ Save PO (Header + Details)
                        _context.PurchaseOrderHeaders.Add(po);

                        createdPos.Add(po);




                    }




                    if (usedCurrencyIds.Any())
                    {
                        await _context.CurrencyMasters
                            .Where(x => usedCurrencyIds.Contains(x.Id) && x.IsUsed == false)
                            .ExecuteUpdateAsync(setters =>
                                setters.SetProperty(x => x.IsUsed, true));
                    }

                    await WorkflowHistoryHelper.AddAsync(
                        _context,
                        _httpContextAccessor,
                        entityType: "PURCHASE_REQUEST",
                        entityId: payload.Id,
                        status: "SUBMITTED",
                        action: "APPROVE",
                        remark: $"Purchase Request {payload.PurchaseRequestNo} has been approved by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                    );



                    // SAVE ONCE
                    await _context.SaveChangesAsync();
                    // 🔥 IMPORTANT: reload entities so trigger values are fetched
                    foreach (var po in createdPos)
                    {
                        await _context.Entry(po).ReloadAsync();
                    }

                    // 🔔 NOW notify (safe)
                    foreach (var po in createdPos)
                    {
                        if (string.IsNullOrWhiteSpace(po.PurchaseOrderNo))
                            continue;

                        await using var notifyCmd = _context.Database.GetDbConnection().CreateCommand();
                        notifyCmd.CommandText = "SELECT fn_notify_po_created_hold(@poId, @poNo, @userId)";
                        notifyCmd.Parameters.Add(new NpgsqlParameter("poId", po.Id));
                        notifyCmd.Parameters.Add(new NpgsqlParameter("poNo", po.PurchaseOrderNo));
                        notifyCmd.Parameters.Add(new NpgsqlParameter("userId", dbUserId));

                        if (notifyCmd.Connection.State != ConnectionState.Open)
                            await notifyCmd.Connection.OpenAsync();

                        await notifyCmd.ExecuteNonQueryAsync();
                    }

                    await _cacheService.DeleteByPrefixAsync("purchase_request:list:*");
                    await _cacheService.DeleteByPrefixAsync("purchase_order:list:*");

                }

                // Clear cache
            });

            return await GetByIdAsync(id);


        }
        public class SupplierContractGroup
        {
            public int SupplierId { get; set; }
            public int SupplierContractId { get; set; }
            public int? PurchaseTaxId { get; set; }

            public decimal? PurchaseTaxRatePercentage { get; set; }


            public List<PurchaseRequestDetailReadDto> PurchaseRequestDetails { get; set; }
                = new();
        }



        public async Task<PurchaseRequestReadDto> RejectStatusAsync(int id, PurchaseRequestStatusUpdateDto dto)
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
                var payload = await _context.PurchaseRequestHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Purchase Request with ID {id} not found");

                if (payload.Status != "SUBMITTED")
                {
                    throw new ValidationException(
                        $"Purchase Request {payload.PurchaseRequestNo} has already been approved or has not been submitted yet.");
                }

                payload.Status = "REJECTED";

                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_reject(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "PURCHASE_REQUEST"));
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
                    entityType: "PURCHASE_REQUEST",
                    entityId: payload.Id,
                    status: "REJECTED",
                    action: "REJECT",
                    remark: $"Purchase Request with number {payload.PurchaseRequestNo} has been rejected by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("purchase_request:list:*");
            });

            return await GetByIdAsync(id);


        }

    }
}

