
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
using CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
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


namespace CMG_Retail_ERP_Service.Repositories.GoodReceiving
{
    public class GoodReceivingRepository : BaseRepository, IGoodReceivingRepository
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

        public GoodReceivingRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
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
            GoodReceivingFilterDto filter,
            string userId
)
        {
            var input = JsonSerializer.Serialize(new
            {
                userId, // 🔥 USER-AWARE
                pageFilter.PageNo,
                pageFilter.PageSize,
                search = search?.ToLower(),
                filter
            });

            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

            return $"good_receiving:list:{Convert.ToHexString(hashBytes)}";
        }


        public async Task<PagedResponse<IEnumerable<GoodReceivingReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, GoodReceivingFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            var userId = (_currentUserService.UserId ?? "anonymous").ToString();

            string cacheKey = CreateCacheKey(search, pageFilter, filter, userId);


            try
            {
                // 🔥 skip cache for approval-related lists
                bool skipCache =
                    filter.Status == "REQUEST_FOR_APPROVAL"; // PO awaiting approval

                if (!skipCache)
                {
                    var cachedResponse = await _cacheService
                        .GetObjectAsync<PagedResponse<IEnumerable<GoodReceivingReadDto>>>(cacheKey);

                    if (cachedResponse != null)
                        return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.GoodReceivingHeaders
                    .Include(x => x.Company)
                    .Include(x => x.ReceivingStore)
                    .Include(x => x.Po)
                        .ThenInclude(x => x.Currency)
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.ReceivedByUser)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.CompletedMatchingByUser)

                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.GrNumber).ToLower().Contains(val));
                }


                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }

                if (filter.ReceivingStoreId != null)
                {
                    queryable = queryable.Where(x => x.ReceivingStoreId == filter.ReceivingStoreId);
                }


                if (filter.poNo != null)
                {
                    var po = await _context.PurchaseOrderHeaders.Where(x => (x.PurchaseOrderNo).ToLower().Contains(filter.poNo)).Select(x => x.Id).ToListAsync();

                    if(po.Count > 0)
                    {
                        queryable = queryable.Where(x => po.Contains(x.PoId));

                    }

                }


               
                if (filter.GoodReceivingDateStart.HasValue || filter.GoodReceivingDateEnd.HasValue)
                {
                    var start = filter.GoodReceivingDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.GoodReceivingDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.GrDate >= start) &&
                        (!end.HasValue || x.GrDate <= end)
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

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }


                if (filter.DoNumber != null)
                {
                    queryable = queryable.Where(x => x.DoNumber == filter.DoNumber);
                }


                if (filter.SupplierId != null)
                {
                    queryable = queryable.Where(x => x.SupplierId == filter.SupplierId);
                }

                if (filter.SupplierContractId != null)
                {
                    queryable = queryable.Where(x => x.SupplierContractId == filter.SupplierContractId);
                }

                if (filter.CreatedById != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedById);
                }

                if (filter.ReceivedById != null)
                {
                    queryable = queryable.Where(x => x.ReceivedByUserId == filter.ReceivedById);

                }


                if (filter.IsAwaitingApproval != null)
                {

                    if (filter.IsAwaitingApproval == true)
                    {
                        queryable = queryable.Where(x => x.Status == "DRAFTED");

                    }


                    //if (filter.IsAwaitingApproval == true)
                    //{

                    //    var userMaster = await _context.UserMasters
                    //       .Where(u => u.EmployeeId == userId)
                    //       .Select(u => new
                    //       {
                    //           u.Id,
                    //           u.EmployeeId,
                    //           u.Username
                    //       })
                    //       .FirstOrDefaultAsync();

                    //    if (userMaster == null)
                    //    {
                    //        throw new ValidationException($"Employee {userId} not found.");
                    //    }

                    //    int dbUserId = userMaster.Id;


                    //    // ✅ roles via UserMasters → Roles
                    //    var userRoleIds = _context.UserMasters
                    //        .Where(u => u.Id == dbUserId)
                    //        .SelectMany(u => u.Roles)
                    //        .Select(r => r.Id);

                    //    queryable = queryable.Where(pr =>
                    //        _context.WorkflowInstances.Any(wi =>
                    //            wi.ModuleCode == "GOOD_RECEIVING" &&
                    //            wi.ReferenceId == pr.Id &&
                    //            wi.Status == "SUBMITTED" &&

                    //            _context.WorkflowPendings.Any(wp =>
                    //                wp.WorkflowInstanceId == wi.Id &&
                    //                wp.IsCompleted == false &&            // 🔥 awaiting approval
                    //                userRoleIds.Contains(wp.RoleId)       // 🔥 role-based access
                    //            )
                    //        )
                    //    );


                    //}
                }




                    var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<GoodReceivingReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<GoodReceivingReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<GoodReceivingReadDto> GetByIdAsync(int id)
        {
            var readDto = new GoodReceivingReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "GOOD_RECEIVING"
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

            var entity = await _context.GoodReceivingHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.ReceivingStore)
                    .Include(x => x.Company)
                    .Include(x => x.Po)
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.ReceivedByUser)
                    .Include(x => x.CompletedMatchingByUser)
                    .Include(x => x.GoodReceivingDetails)
                        .ThenInclude(x => x.ItemStore)
                            .ThenInclude(x => x.Item)
                    .Include(x => x.GoodReceivingDetails)
                        .ThenInclude(x => x.Item)
                            .ThenInclude(x => x.ItemBarcodePrimary)
                    .Include(x => x.GoodReceivingDetails)
                        .ThenInclude(x => x.PoLine)
                            .ThenInclude(x => x.OrderUom)

                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Good receiving with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<GoodReceivingReadDto>(entity);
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
        private async Task ValidateCreateDto(GoodReceivingWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================
          

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.ReceivingStoreId))
                throw new NotFoundException($"Store with ID {dto.ReceivingStoreId} not found.");

            if (!await _context.PurchaseOrderHeaders.AnyAsync(x => x.Id == dto.PoId))
                throw new NotFoundException($"Purchase Order with ID {dto.PoId} not found.");

            var po = await _context.PurchaseOrderHeaders.FirstOrDefaultAsync(x => x.Id == dto.PoId);

            if(po.Status != "RELEASED" && po.Status != "FIRST_LEVEL_RECEIVED" && po.Status != "PARTIAL_DELIVERED")
            {
                throw new ValidationException(
                    $"Purchase Order {po.PurchaseOrderNo} cannot be received. Status: {po.Status}."
                );

            }





            var requestedStoreIds = dto.GoodReceivingDetails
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

            if (dto.GoodReceivingDetails != null && dto.GoodReceivingDetails.Any())
            {
                foreach (var grd in dto.GoodReceivingDetails)
                {
                    var itemStore = itemStores.FirstOrDefault(x => x.Id == grd.ItemStoreId);

                    if (itemStore == null)
                        throw new NotFoundException($"Item Store with ID {grd.ItemStoreId} not found.");

                   


                }
            }






        }



        public async Task<GoodReceivingReadDto> CreateAsync(GoodReceivingWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // Map DTO → entity
            var payload = _mapper.Map<GoodReceivingHeader>(dto);



            await ExecuteInTransactionAsync(async () =>
            {
                var storeMaster = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.ReceivingStoreId);
                if (storeMaster != null)
                {
                    payload.CompanyId = storeMaster.CompanyId;
                }

                var po = await _context.PurchaseOrderHeaders.Include(x => x.PurchaseOrderDetails).FirstOrDefaultAsync(x => x.Id == dto.PoId);

                if(po == null)
                {
                    throw new NotFoundException($"Purchase Order not found for PoId {dto.PoId}");
                }

                payload.SupplierId = po.SupplierId;
                payload.SupplierContractId = po.SupplierContractId;
                //var dt = DateTime.UtcNow.AddHours(7);
                //payload.GrDate = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);
                // Add header, EF tracks it but does not save yet
                _context.GoodReceivingHeaders.Add(payload);

                // Prepare details using navigation property
                var detailToInsert = new List<GoodReceivingDetail>();

                if (dto.GoodReceivingDetails != null && dto.GoodReceivingDetails.Any())
                {
                    var requestedStoreIds = dto.GoodReceivingDetails.Select(x => x.ItemStoreId).Distinct().ToList();

                    var itemStores = await _context.ItemStoreMaps
                        .Where(x => requestedStoreIds.Contains(x.Id))
                        .ToListAsync();

                    var itemIds = itemStores.Select(x => x.ItemId).Distinct().ToList();

                    var itemMasters = await _context.ItemMasters
                        .Where(x => itemIds.Contains(x.Id))
                        .ToListAsync();

                    var poDetailMap = po.PurchaseOrderDetails
                        .ToList();

                    foreach (var grd in payload.GoodReceivingDetails)
                    {
                        // ✅ ItemStore validation
                        var itemStore = itemStores.FirstOrDefault(x => x.Id == grd.ItemStoreId);
                        if (itemStore == null)
                        {
                            throw new NotFoundException(
                                $"ItemStore not found for ItemStoreId {grd.ItemStoreId}"
                            );
                        }

                        // ✅ Receiving store validation
                        if (itemStore.StoreId != dto.ReceivingStoreId)
                        {
                            throw new ValidationException(
                                $"Invalid receiving store for ItemStoreId {grd.ItemStoreId}"
                            );
                        }

                        var poDetail = poDetailMap.FirstOrDefault(x => x.Id == grd.PoLineId);

                        // ✅ PO line validation
                        if (poDetail == null)
                        {
                            throw new NotFoundException(
                                $"Invalid PO detail for PoLineId {grd.PoLineId}"
                            );
                        }

                        if (poDetail.LineRemainingQty < grd.ReceivingQty)
                        {
                            throw new ValidationException(
                                 $"The received quantity ({grd.ReceivingQty}) cannot exceed the remaining quantity ({poDetail.LineRemainingQty})."
                             );
                        }

                        if (poDetail.LineFocRemainingQty < grd.FocQty)
                        {
                            throw new ValidationException(
                                 $"The received foc quantity ({grd.FocQty}) cannot exceed the foc remaining quantity ({poDetail.LineFocRemainingQty})."
                             );
                        }

                        // ✅ Assign PO qty
                        grd.PoOrderQty = poDetail.OrderQty;
                        grd.PoLineRemainingQty = poDetail.LineRemainingQty;
                        grd.PoFocQty = poDetail.FocQty ?? 0;
                        grd.PoFocRemainingQty = poDetail.LineFocRemainingQty ?? 0;
                        grd.ItemId = itemStore.ItemId;
                    }


                }

                // Save everything at once
                await _context.SaveChangesAsync();

                // Clear cache & optionally cache the entity
                await _cacheService.DeleteByPrefixAsync("good_receiving:list:*");
               

            });


            //
            // ============================================
            // 8. RETURN CREATED DETAIL
            // ============================================
            //
            return await GetByIdAsync(payload.Id);
        }




        private async Task ValidateUpdateDto(int id, GoodReceivingUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================


            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.ReceivingStoreId))
                throw new NotFoundException($"Store with ID {dto.ReceivingStoreId} not found.");

            if (!await _context.PurchaseOrderHeaders.AnyAsync(x => x.Id == dto.PoId))
                throw new NotFoundException($"Purchase Order with ID {dto.PoId} not found.");

            var po = await _context.PurchaseOrderHeaders.FirstOrDefaultAsync(x => x.Id == dto.PoId);

            if (po.Status != "RELEASED" && po.Status != "FIRST_LEVEL_RECEIVED" && po.Status != "PARTIAL_DELIVERED")
            {
                throw new ValidationException(
                    $"Purchase Order {po.PurchaseOrderNo} cannot be received. Status: {po.Status}."
                );

            }



            var requestedStoreIds = dto.GoodReceivingDetails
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

            if (dto.GoodReceivingDetails != null && dto.GoodReceivingDetails.Any())
            {
                foreach (var grd in dto.GoodReceivingDetails)
                {
                    var itemStore = itemStores.FirstOrDefault(x => x.Id == grd.ItemStoreId);

                    if (itemStore == null)
                        throw new NotFoundException($"Item Store with ID {grd.ItemStoreId} not found.");




                }
            }


        }

        public async Task<GoodReceivingReadDto> UpdateAsync(int id, GoodReceivingUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.GoodReceivingHeaders
                    .Include(x => x.GoodReceivingDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Good Receiving with ID {id} not found");
                var po = await _context.PurchaseOrderHeaders.Include(x => x.PurchaseOrderDetails).FirstOrDefaultAsync(x => x.Id == dto.PoId);

                if (po == null)
                {
                    throw new NotFoundException($"Purchase Order not found for PoId {dto.PoId}");
                }

                if (payload.Status != "DRAFTED")
                    throw new ValidationException(
                        $"Good Receiving {payload.GrNumber} has already been submitted and cannot be edited."
                    );

                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================

                // DTO is the source of truth
                var dtoStoreIds = dto.GoodReceivingDetails
                    .Select(x => x.ItemStoreId)
                    .ToHashSet();

                // Get tracked children from payload
                var toRemove = payload.GoodReceivingDetails
                    .Where(x => !dtoStoreIds.Contains(x.ItemStoreId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.GoodReceivingDetails.RemoveRange(toRemove);


                // ============================
                // 4️⃣ Lookup data
                // ============================

                var requestedStoreIds = dto.GoodReceivingDetails.Select(x => x.ItemStoreId).Distinct().ToList();

                var itemStores = await _context.ItemStoreMaps
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();

                var itemIds = itemStores.Select(x => x.ItemId).Distinct().ToList();

                var itemMasters = await _context.ItemMasters
                    .Where(x => itemIds.Contains(x.Id))
                    .ToListAsync();

                var poDetailMap = po.PurchaseOrderDetails
                    .ToList();

                // ============================
                // 5️⃣ UPDATE / INSERT
                // ============================

                foreach (var grd in dto.GoodReceivingDetails)
                {
                   

                    // ✅ ItemStore validation
                    var itemStore = itemStores.FirstOrDefault(x => x.Id == grd.ItemStoreId);
                    if (itemStore == null)
                    {
                        throw new NotFoundException(
                            $"ItemStore not found for ItemStoreId {grd.ItemStoreId}"
                        );
                    }

                    // ✅ Receiving store validation
                    if (itemStore.StoreId != dto.ReceivingStoreId)
                    {
                        throw new ValidationException(
                            $"Invalid receiving store for ItemStoreId {grd.ItemStoreId}"
                        );
                    }

                    var poDetail = poDetailMap.FirstOrDefault(x => x.Id == grd.PoLineId);

                    // ✅ PO line validation
                    if (poDetail == null)
                    {
                        throw new NotFoundException(
                            $"Invalid PO detail for PoLineId {grd.PoLineId}"
                        );
                    }

                    if(poDetail.LineRemainingQty < grd.ReceivingQty)
                    {
                        throw new ValidationException(
                             $"The received quantity ({grd.ReceivingQty}) cannot exceed the remaining quantity ({poDetail.LineRemainingQty})."
                         );
                    }

                    if (poDetail.LineFocRemainingQty < grd.FocQty)
                    {
                        throw new ValidationException(
                             $"The received foc quantity ({grd.FocQty}) cannot exceed the foc remaining quantity ({poDetail.LineFocRemainingQty})."
                         );
                    }

                    var existing = payload.GoodReceivingDetails
                       .FirstOrDefault(x => x.PoLineId == grd.PoLineId);


                    if (existing != null)
                    {
                        existing.ReceivingQty = grd.ReceivingQty;
                        existing.FocQty = grd.FocQty;
                        existing.PoOrderQty = poDetail.OrderQty;
                        existing.PoFocQty = poDetail.FocQty ?? 0;
                        existing.PoLineRemainingQty = poDetail.LineRemainingQty;
                        existing.PoFocRemainingQty = poDetail.LineFocRemainingQty ?? 0;
                    }



                }

                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("good_receiving:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<GoodReceivingReadDto> SubmitStatusAsync(int id, GoodReceivingUpdateStatusDto dto)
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
                var payload = await _context.GoodReceivingHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Good Receiving with ID {id} not found");

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException($"Good Receiving {payload.GrNumber} is already submitted.");

                }

                payload.Status = "SUBMITTED";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "GOOD_RECEIVING",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "SUBMIT",
                    remark: $"Good Receiving with number {payload.GrNumber} has been submitted by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );



                // SAVE ONCE
                await _context.SaveChangesAsync();


                await _context.Database.ExecuteSqlRawAsync(
                    "SELECT fn_workflow_create(@module, @id, @userId, @remark)",
                    new NpgsqlParameter("module", "GOOD_RECEIVING"),
                    new NpgsqlParameter("id", payload.Id),
                    new NpgsqlParameter("userId", dbUserId),
                    new NpgsqlParameter("remark", dto.Remark)
                );


                // Clear cache
                await _cacheService.DeleteByPrefixAsync("good_receiving:list:*");
            });

            return await GetByIdAsync(id);


        }

        public async Task<GoodReceivingReadDto> ApproveStatusAsync(int id, GoodReceivingUpdateStatusDto dto)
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
                var payload = await _context.GoodReceivingHeaders
                    .Include(x => x.GoodReceivingDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Good Receiving with ID {id} not found");

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException(
                        $"Good Receiving {payload.GrNumber} has already been updated.");
                }

                var supplier = await _context.SupplierMasters.FirstOrDefaultAsync(x => x.Id == payload.SupplierId);
                if (supplier == null)
                {
                    throw new NotFoundException(
                        $"Supplier ID {payload.SupplierId} not found.");
                }

                var contract = await _context.SupplierContractMasters.Include(x => x.PurchaseTaxRate).FirstOrDefaultAsync(x => x.Id == payload.SupplierContractId);
                if (contract == null)
                {
                    throw new NotFoundException(
                        $"Supplier Contract ID {payload.SupplierContractId} not found.");
                }

                if (contract.PurchaseTaxRateId > 0)
                {
                    payload.PurchaseTaxRateId = contract.PurchaseTaxRateId;
                    payload.PurchaseTaxRatePercentage = contract.PurchaseTaxRate?.TaxRatePercentage;
                }

                var datetime = DateTime.UtcNow.AddHours(7);
                payload.GrDate = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);

                payload.ReceivedByUserId = dbUserId;


                var po = await _context.PurchaseOrderHeaders.Include(x => x.PurchaseOrderDetails).FirstOrDefaultAsync(x => x.Id == payload.PoId);
                var poDetails = po.PurchaseOrderDetails.ToList();

                var itemStoreIds = payload.GoodReceivingDetails
                 .Select(x => x.ItemStoreId)
                 .ToHashSet();

                var itemIds = await _context.ItemStoreMaps
                  .Where(x => itemStoreIds.Contains(x.Id))
                  .Select(x => x.ItemId)
                  .ToListAsync();

                var itemStoreMaps = await _context.ItemStoreMaps
                  .Where(x => itemStoreIds.Contains(x.Id))
                  .ToListAsync();

                var costs = await InventoryHelper.GetUnitCostAsync(_context, itemIds);

                //UPDATE STOCK FOR LOCAL SUPPLIER
                //ADD TO STOCK MOVEMENT

                if (supplier.SupplierSource == "LOCAL")
                {


                    payload.Status = "COMPLETED_RECEIVED";

                    foreach (var dt in payload.GoodReceivingDetails)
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


                        ///Deduct Stock Order
                        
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

                            new NpgsqlParameter("p_transaction_date", payload.GrDate),
                            new NpgsqlParameter("p_company_id", payload.CompanyId),
                            new NpgsqlParameter("p_store_id", payload.ReceivingStoreId),
                            new NpgsqlParameter("p_item_id", dt.ItemId),
                            new NpgsqlParameter("p_qty", dt.ReceivingQty),
                            new NpgsqlParameter("p_unit_cost", currentCost),
                            new NpgsqlParameter("p_transaction_type", "OUT"),
                            new NpgsqlParameter("p_reference_type", "PURCHASE_ORDER"),
                            new NpgsqlParameter("p_reference_id", payload.Id),
                            new NpgsqlParameter("p_line_reference_id", dt.Id),
                            new NpgsqlParameter("p_batch_id", DBNull.Value),
                            new NpgsqlParameter("p_batch_no", DBNull.Value),
                            new NpgsqlParameter("p_expiry_date", DBNull.Value),
                            new NpgsqlParameter("p_stock_type", "QTY_ON_ORDER")
                        );


                        ///////Add Stock/////////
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
                            @p_expiry_date
                        );",

                           new NpgsqlParameter("p_transaction_date", payload.GrDate),
                           new NpgsqlParameter("p_company_id", payload.CompanyId),
                           new NpgsqlParameter("p_store_id", payload.ReceivingStoreId),
                           new NpgsqlParameter("p_item_id", itemStoreMap.ItemId),
                           new NpgsqlParameter("p_qty", dt.ReceivingQty),
                           new NpgsqlParameter("p_unit_cost", currentCost),
                           new NpgsqlParameter("p_transaction_type", "IN"),
                           new NpgsqlParameter("p_reference_type", "GOOD_RECEIVED"),
                           new NpgsqlParameter("p_reference_id", dt.GrId),
                           new NpgsqlParameter("p_line_reference_id", dt.Id),
                           new NpgsqlParameter("p_batch_id", DBNull.Value),
                           new NpgsqlParameter("p_batch_no", (object?)dt.BatchNo ?? DBNull.Value),
                           new NpgsqlParameter("p_expiry_date", (object?)dt.ExpiryDate ?? DBNull.Value),
                           new NpgsqlParameter("p_stock_type", "QTY_ON_HAND")

                           );




                        var poDt = poDetails.FirstOrDefault(x => x.Id == dt.PoLineId);
                        poDt.LineReceivedQty += dt.ReceivingQty;
                        poDt.LineFocReceivedQty += dt.FocQty ?? 0;

                        dt.UnitCost = currentCost;

                        if (contract.PurchaseTaxRateId > 0)
                        {
                            dt.PurchaseTaxRateId = contract.PurchaseTaxRateId;
                            dt.PurchaseTaxRatePercentage = contract.PurchaseTaxRate?.TaxRatePercentage;
                        }


                    }


                    // AUTO CREATE INVOICE MATCHING
                    var taxRate = payload.SupplierContract?.PurchaseTaxRate;
                    var taxPercentage = taxRate?.TaxRatePercentage ?? 0m;

                    var invoiceMatching = new InvoiceMatchingHeader
                    {
                        SupplierId = payload.SupplierId,
                        CompanyId = payload.CompanyId,
                        StoreId = payload.ReceivingStoreId,
                        CurrencyId = po.CurrencyId, // safer than payload.Po.CurrencyId
                        SupplierContractId = payload.SupplierContractId,
                        Status = "DRAFTED",
                        SupplierType = supplier.SupplierType,
                        CreditTermId = payload.SupplierContract?.CreditTermId,
                        CreateMethod = "AUTO",
                        TaxRateId = taxRate?.Id,
                        TaxRatePercentage = taxPercentage
                    };

                    _context.InvoiceMatchingHeaders.Add(invoiceMatching);

                    foreach (var grd in payload.GoodReceivingDetails)
                    {
                        if (grd.ReceivingQty <= 0)
                            continue;

                        var poLine = poDetails.FirstOrDefault(x => x.Id == grd.PoLineId);

                        if (poLine == null)
                            throw new ValidationException($"PO line ID {grd.PoLineId} not found.");

                        var amountExclTax = grd.ReceivingQty * poLine.UnitCostExclTax;
                        var taxAmount = taxPercentage > 0
                            ? amountExclTax * taxPercentage / 100
                            : 0m;

                        var proformaInvoicePFI = new InvoiceMatchingProformaInvoice
                        {
                            InvoiceMatching = invoiceMatching, // no need SaveChanges first
                            GrId = grd.GrId,
                            GrLineId = grd.Id,
                            ItemStoreId = grd.ItemStoreId,
                            Qty = grd.ReceivingQty,
                            FocQty = grd.FocQty,
                            UnitCostExclTax = poLine.UnitCostExclTax,
                            ItemId = grd.ItemId,

                            // enable if your table has these columns
                            //AmountExclTax = amountExclTax,
                            //TaxAmount = taxAmount,
                            //AmountInclTax = amountExclTax + taxAmount,

                            TaxId = taxRate?.Id,
                            TaxRatePercentage = taxPercentage,
                            Type = "PFI"
                        };

                        _context.InvoiceMatchingProformaInvoices.Add(proformaInvoicePFI);


                        var proformaInvoicePO = new InvoiceMatchingProformaInvoice
                        {
                            InvoiceMatching = invoiceMatching, // no need SaveChanges first
                            GrId = grd.GrId,
                            GrLineId = grd.Id,
                            ItemStoreId = grd.ItemStoreId,
                            Qty = grd.ReceivingQty,
                            FocQty = grd.FocQty,
                            UnitCostExclTax = poLine.UnitCostExclTax,
                            ItemId = grd.ItemId,

                            TaxId = taxRate?.Id,
                            TaxRatePercentage = taxPercentage,
                            Type = "INV"
                        };

                        _context.InvoiceMatchingProformaInvoices.Add(proformaInvoicePO);
                    }

                }


                    //UPDATE FOR INDENT SUPPLIER
                    //NOT ADD TO STOCK MOVEMENT YET

                if (supplier.SupplierSource == "INDENT")
                {
                        payload.Status = "PENDING_LCF";

                        foreach (var dt in payload.GoodReceivingDetails)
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


                            


                            dt.UnitCost = currentCost;

                            if (contract.PurchaseTaxRateId > 0)
                            {
                                dt.PurchaseTaxRateId = contract.PurchaseTaxRateId;
                                dt.PurchaseTaxRatePercentage = contract.PurchaseTaxRate?.TaxRatePercentage;

                            }


                    }


                    }




                    await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "GOOD_RECEIVING",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "APPROVE",
                    remark: $"Good Receiving {payload.GrNumber} has been updated by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                );

                await _context.SaveChangesAsync();

                await _cacheService.DeleteByPrefixAsync("good_receiving:list:*");
                await _cacheService.DeleteByPrefixAsync("purchase_order:list:*");
                await _cacheService.DeleteByPrefixAsync("invoice_matching:list:*");







                // 2️⃣ Call workflow approve
                //bool isFinal;
                //await using (var command = _context.Database.GetDbConnection().CreateCommand())
                //{
                //    command.CommandText = "SELECT fn_workflow_approve(@module, @id, @userId, @remark)";
                //    command.Parameters.Add(new NpgsqlParameter("module", "GOOD_RECEIVING"));
                //    command.Parameters.Add(new NpgsqlParameter("id", id));
                //    command.Parameters.Add(new NpgsqlParameter("userId", dbUserId));
                //    command.Parameters.Add(new NpgsqlParameter("remark", dto.Remark));
                //    if (command.Connection.State != ConnectionState.Open)
                //        await command.Connection.OpenAsync();

                //    isFinal = (bool)await command.ExecuteScalarAsync();
                //}

                // 3️⃣ NOT FINAL → STOP HERE
                //if (!isFinal)
                //{
                //    await WorkflowHistoryHelper.AddAsync(
                //        _context,
                //        _httpContextAccessor,
                //        entityType: "GOOD_RECEIVING",
                //        entityId: payload.Id,
                //        status: "SUBMITTED",
                //        action: "APPROVE",
                //        remark: $"Good Receiving {payload.GrNumber} has been approved by {userMaster.Username} (step approval){(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                //    );

                //    await _context.SaveChangesAsync();

                //}

                //if (isFinal)
                //{




                //}

                // Clear cache
            });

            return await GetByIdAsync(id);


        }

        public async Task<GoodReceivingReadDto> RejectStatusAsync(int id, GoodReceivingUpdateStatusDto dto)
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
                var payload = await _context.GoodReceivingHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Good Receiving with ID {id} not found");

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException(
                        $"Good Receiving {payload.GrNumber} has already been approved or has not been submitted yet.");
                }

                payload.Status = "REJECTED";

                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_reject(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "GOOD_RECEIVING"));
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
                    entityType: "GOOD_RECEIVING",
                    entityId: payload.Id,
                    status: "REJECTED",
                    action: "REJECT",
                    remark: $"Good Receiving {payload.GrNumber} has been rejected by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("good_receiving:list:*");
            });

            return await GetByIdAsync(id);


        }

    }
}

