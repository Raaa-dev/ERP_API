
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

using CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto;


using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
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


namespace CMG_Retail_ERP_Service.Repositories.GoodReturnCollection
{
    public class GoodReturnCollectionRepository : BaseRepository, IGoodReturnCollectionRepository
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

        public GoodReturnCollectionRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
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
            GoodReturnCollectionFilterDto filter,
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

            return $"good_return_collection:list:{Convert.ToHexString(hashBytes)}";
        }



        public async Task<PagedResponse<IEnumerable<GoodReturnCollectionReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, GoodReturnCollectionFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            var userId = _currentUserService.UserId ?? "anonymous";

            string cacheKey = CreateCacheKey(search, pageFilter, filter, userId);

            try
            {

                var cachedResponse = await _cacheService
                       .GetObjectAsync<PagedResponse<IEnumerable<GoodReturnCollectionReadDto>>>(cacheKey);

                if (cachedResponse != null)
                    return cachedResponse;

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.GoodsReturnCollectionHeaders
                    .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.Company)
                    .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.Store)
                    .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.Division)
                    .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.Supplier)
                    .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.SupplierContract)
                    .Include(x => x.Tax)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                //if (!string.IsNullOrEmpty(search))
                //{
                //    var val = search.ToLower();
                //    queryable = queryable.Where(x => (x.ReturnNumber).ToLower().Contains(val));
                //}

                if (!string.IsNullOrWhiteSpace(filter.ReturnNumber))
                {
                    var returnNumber = filter.ReturnNumber.ToLower();

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.ReturnNumber.ToLower().Contains(returnNumber)
                    );
                }

                if (filter.SupplierId != null)
                {

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.SupplierId == filter.SupplierId
                    );
                }

                if (filter.SupplierContractId != null)
                {

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.SupplierContractId == filter.SupplierContractId
                    );
                }


                if (filter.StoreId != null)
                {

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.StoreId == filter.StoreId
                    );
                }



                if (filter.GoodReturnId != null)
                {
                    queryable = queryable.Where(x => x.GoodReturnId == filter.GoodReturnId);
                }


                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.DivisionId != null)
                {

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.DivisionId == filter.DivisionId
                    );
                }

                if (filter.CompanyId != null)
                {

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.CompanyId == filter.CompanyId
                    );
                }

                if (filter.ReasonCodeId != null)
                {

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.ReasonCodeId == filter.ReasonCodeId
                    );
                }

                if (filter.CreatedById != null)
                {

                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedById
                    );
                }

                if (filter.CollectedByUserId != null)
                {
                    queryable = queryable.Where(x => x.CollectedByUserId == filter.CollectedByUserId);
                }

                if (filter.CollectedDateStart.HasValue || filter.CollectedDateEnd.HasValue)
                {
                    var start = filter.CollectedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.CollectedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.CollectionDate >= start) &&
                        (!end.HasValue || x.CollectionDate <= end)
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


                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<GoodReturnCollectionReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<GoodReturnCollectionReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<GoodReturnCollectionReadDto> GetByIdAsync(int id)
        {
            var readDto = new GoodReturnCollectionReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "GOODS_RETURN_COLLECTION"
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

            var entity = await _context.GoodsReturnCollectionHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                  .Include(x => x.CreatedByUser)
                  .Include(x => x.UpdatedByUser)
                  .Include(x => x.CollectedByUser)
                  .Include(x => x.Tax)
                  .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.Company)
                    .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.Store)
                    .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.Division)
                    .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.Supplier)
                    .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.SupplierContract)
                    .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.ReasonCode)
                    .Include(x => x.GoodsReturnCollectionDetails)
                        .ThenInclude(x => x.ItemStore)
                            .ThenInclude(x => x.Item)
                    .Include(x => x.GoodsReturnCollectionDetails)
                        .ThenInclude(x => x.Item)
                           .ThenInclude(x => x.Uom)
                    .Include(x => x.GoodsReturnCollectionDetails)
                        .ThenInclude(x => x.Item)
                            .ThenInclude(x => x.ItemBarcodePrimary)
                    .Include(x => x.GoodsReturnCollectionDetails)
                        .ThenInclude(x => x.GrnDetail)
                     .Include(x => x.GoodsReturnCollectionDetails)
                        .ThenInclude(x => x.InventoryBatch)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Good Return Collection with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<GoodReturnCollectionReadDto>(entity);
                readDto.WorkflowStatusHistories = histories;

                var itemIds = readDto.GoodsReturnCollectionDetails
                     .Where(x => x.ItemId != null)
                     .Select(x => x.ItemId)
                     .Distinct()
                     .ToList();

                var qtyOnHandDict = await InventoryHelper.GetRemainingStockQtyAsync(
                    _context,
                    itemIds,
                    entity.GoodReturn.StoreId
                );

                foreach (var detail in readDto.GoodsReturnCollectionDetails)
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
        private async Task ValidateCreateDto(GoodReturnCollectionWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.GoodsReturnHeaders.AnyAsync(x => x.Id == dto.GoodReturnId))
                throw new NotFoundException($"Good Return with ID {dto.GoodReturnId} not found.");


            var goodReturn = await _context.GoodsReturnHeaders.FirstOrDefaultAsync(x => x.Id == dto.GoodReturnId);

            if(goodReturn.Status != "APPROVED")
            {
                throw new ValidationException("The goods return has already been collected or has not been submitted yet.");

            }

            var requestedGrnDetailId = dto.GoodsReturnCollectionDetails
                .Select(x => x.GrnDetailId)
                .Distinct()
                .ToList();


            var grnDetails = await _context.GoodsReturnDetails
                    .Where(x => requestedGrnDetailId.Contains(x.Id)) 
                    .ToListAsync();

            // ==========================
            // DETAIL VALIDATION
            // ==========================


            if (!grnDetails.Any())
                throw new NotFoundException("Good return detail not found.");


           

            if (dto.GoodsReturnCollectionDetails != null && dto.GoodsReturnCollectionDetails.Any())
            {
                foreach (var gcd in dto.GoodsReturnCollectionDetails)
                {
                    var grnDetail = grnDetails.FirstOrDefault(x => x.Id == gcd.GrnDetailId);

                    if (grnDetail == null)
                        throw new NotFoundException($"Good return detail with ID {gcd.GrnDetailId} not found.");

                    //if (gcd.CollectMethod == "COLLECT")
                    //{
                        if (gcd.CollectQty <= 0)
                        {
                            throw new ValidationException($"Collect Qty field is required");

                        }

                        if (gcd.CollectQty > grnDetail.QtyRemaining)
                        {
                            throw new ValidationException(
                                $"Collection quantity exceeds the remaining quantity ({grnDetail.QtyRemaining}) for GRN Detail ID {gcd.GrnDetailId}."
                            );
                        }
                    //}

                }
            }






        }



        public async Task<GoodReturnCollectionReadDto> CreateAsync(GoodReturnCollectionWriteDto dto)
        {
            await ValidateCreateDto(dto);

            try
            {
                var payload = _mapper.Map<Models.GoodsReturnCollectionHeader>(dto);


                // Map DTO → entity



                await ExecuteInTransactionAsync(async () =>
                {

                    var grn = await _context.GoodsReturnHeaders.Include(x => x.SupplierContract).FirstOrDefaultAsync(x => x.Id == payload.GoodReturnId);
                    
                    if(grn.SupplierContract.PurchaseTaxRateId != null)
                    {
                        payload.TaxId = grn.SupplierContract.PurchaseTaxRateId;
                        payload.TaxRatePercentage = grn.SupplierContract?.PurchaseTaxRate?.TaxRatePercentage;

                        payload.SupplierId = grn.SupplierId;
                        payload.SupplierContractId = grn.SupplierContractId;
                        payload.StoreId = grn.StoreId;
                        payload.DivisionId = grn.DivisionId;
                        payload.CompanyId = grn.CompanyId;
                    }


                    var requestedGrnDetailId = dto.GoodsReturnCollectionDetails
                       .Select(x => x.GrnDetailId)
                       .Distinct()
                       .ToList();


                    var grnDetails = await _context.GoodsReturnDetails
                            .Where(x => requestedGrnDetailId.Contains(x.Id))
                            .ToListAsync();


                    foreach (var dt in payload.GoodsReturnCollectionDetails)
                    {
                        var grd = grnDetails.FirstOrDefault(x => x.Id == dt.GrnDetailId);
                        dt.InventoryBatchId = grd.InventoryBatchId;
                    }

                    // Add header, EF tracks it but does not save yet
                    _context.GoodsReturnCollectionHeaders.Add(payload);

                   

                    var requestedItemIds = payload.GoodsReturnCollectionDetails
                     .Select(x => x.ItemId)
                     .Distinct()
                     .ToList();


                    var itemMasters = await _context.ItemMasters
                      .Include(x => x.ItemSupplierPrimary)
                      .Where(x => requestedItemIds.Contains(x.Id))
                      .ToListAsync();

                    if (dto.GoodsReturnCollectionDetails != null && dto.GoodsReturnCollectionDetails.Any())
                    {
                        foreach (var gcd in dto.GoodsReturnCollectionDetails)
                        {
                            var detail = payload.GoodsReturnCollectionDetails.FirstOrDefault(x => x.GrnDetailId == gcd.GrnDetailId);
                            var grnDetail = grnDetails.FirstOrDefault(x => x.Id == gcd.GrnDetailId);
                            detail.ItemStoreId = grnDetail.ItemStoreId;
                            detail.ItemId = grnDetail.ItemId;
                            detail.CollectMethod = dto.CollectMethod;

                            
                            //var itemMaster = itemMasters.FirstOrDefault(x => x.Id == detail.ItemId);


                            //decimal taxRatePercentage = payload.TaxRatePercentage ?? 0;

                            //decimal unitCost = itemMaster?.ItemSupplierPrimary?.UnitCostInclTax2dp ?? 0;
                            //decimal amtExclTax = unitCost * detail.CollectQty;

                            //decimal taxAmount = 0;
                            //if (taxRatePercentage > 0)
                            //{
                            //    taxAmount = (amtExclTax * taxRatePercentage) / 100;

                            //    detail.TaxAmount = taxAmount;

                            //}

                            //detail.UnitCost = unitCost;
                            //detail.Amount = amtExclTax;
                            //detail.AmountInclTax = amtExclTax + taxAmount;



                        }
                    }

                    // Save everything at once
                    await _context.SaveChangesAsync();

                    // Clear cache & optionally cache the entity
                    await _cacheService.DeleteByPrefixAsync("good_return_collection:list:*");
                  
                });

                //
                // ============================================
                // 8. RETURN CREATED DETAIL
                // ============================================
                //
                return await GetByIdAsync(payload.Id);

            }
            catch (Exception e)
            {

                throw;

            }
         

        }




        private async Task ValidateUpdateDto(int id, GoodReturnCollectionUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.GoodsReturnHeaders.AnyAsync(x => x.Id == dto.GoodReturnId))
                throw new NotFoundException($"Good Return with ID {dto.GoodReturnId} not found.");




        }

        public async Task<GoodReturnCollectionReadDto> UpdateAsync(int id, GoodReturnCollectionUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.GoodsReturnCollectionHeaders
                    .Include(x => x.GoodsReturnCollectionDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Good Return Collection with ID {id} not found");

                var requestedGrnDetailId = dto.GoodsReturnCollectionDetails
                    .Select(x => x.GrnDetailId)
                    .Distinct()
                    .ToList();


                var grnDetails = await _context.GoodsReturnDetails
                        .Where(x => requestedGrnDetailId.Contains(x.Id))
                        .ToListAsync();

                // ==========================
                // DETAIL VALIDATION
                // ==========================


                if (!grnDetails.Any())
                    throw new NotFoundException("Good return detail not found.");




                if (dto.GoodsReturnCollectionDetails != null && dto.GoodsReturnCollectionDetails.Any())
                {
                    foreach (var gcd in dto.GoodsReturnCollectionDetails)
                    {
                        var grnDetail = grnDetails.FirstOrDefault(x => x.Id == gcd.GrnDetailId);

                        if (grnDetail == null)
                            throw new NotFoundException($"Good return detail with ID {gcd.GrnDetailId} not found.");

                        //if (gcd.CollectMethod == "COLLECT")
                        //{
                            if (gcd.CollectQty <= 0)
                            {
                                throw new ValidationException($"Collect Qty field is required");

                            }

                            if (gcd.CollectQty > grnDetail.QtyRemaining)
                            {
                                throw new ValidationException(
                                    $"Collection quantity exceeds the remaining quantity ({grnDetail.QtyRemaining}) for GRN Detail ID {gcd.GrnDetailId}."
                                );
                            }
                        //}

                    }
                }


                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================

                // DTO is the source of truth
                var dtoGrnDetailIds = dto.GoodsReturnCollectionDetails
                    .Select(x => x.GrnDetailId)
                    .ToHashSet();

                // Get tracked children from payload
                var toRemove = payload.GoodsReturnCollectionDetails
                    .Where(x => !dtoGrnDetailIds.Contains(x.GrnDetailId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.GoodsReturnCollectionDetails.RemoveRange(toRemove);




                // ============================
                // 5️⃣ UPDATE / INSERT
                // ============================

                foreach (var dtoDetail in dto.GoodsReturnCollectionDetails)
                {
                    var existing = payload.GoodsReturnCollectionDetails
                        .FirstOrDefault(x => x.GrnDetailId == dtoDetail.GrnDetailId);

                   

                    if (existing != null)
                    {
                        // UPDATE
                        existing.BatchNo = dtoDetail.BatchNo;
                        existing.ExpiryDate = dtoDetail.ExpiryDate;
                        existing.CollectMethod = payload.CollectMethod;
                        existing.CollectQty = dtoDetail.CollectQty;

                    }
                    else
                    {
                        var grnDetail = grnDetails.FirstOrDefault(x => x.Id == dtoDetail.GrnDetailId);


                        // INSERT
                        payload.GoodsReturnCollectionDetails.Add(new GoodsReturnCollectionDetail
                        {
                            GrnCollectionId = payload.Id,
                            GrnDetailId = dtoDetail.GrnDetailId,
                            ItemStoreId = grnDetail.ItemStoreId,
                            CollectQty = dtoDetail.CollectQty,
                            ItemId = grnDetail.ItemId,
                            BatchNo = dtoDetail.BatchNo,
                            ExpiryDate = dtoDetail.ExpiryDate,
                            CollectMethod = payload.CollectMethod,
                            
                        });
                    }
                }

                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("good_return_collection:list:*");
            });

            return await GetByIdAsync(id);
        }


        public async Task<GoodReturnCollectionReadDto> UpdateStatusAsync(int id, GoodReturnCollectionStatusUpdateDto dto)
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
                var payload = await _context.GoodsReturnCollectionHeaders
                    .Include(x => x.GoodsReturnCollectionDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Goods Return Collection with ID {id} not found");

                var grn = await _context.GoodsReturnHeaders.FirstOrDefaultAsync(x => x.Id == payload.GoodReturnId);


                if (grn.Status != "APPROVED")
                {
                    throw new ValidationException(
                      $"Goods Return {grn.ReturnNumber} has already been updated.");
                }

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException(
                        $"Goods Return Collection {grn.ReturnNumber} has already been updated.");
                }

                var grnDetailIds = payload.GoodsReturnCollectionDetails
                                .Select(x => x.GrnDetailId)
                                .Distinct()
                                .ToList();

                var grnDetails = await _context.GoodsReturnDetails.Where(x => grnDetailIds.Contains(x.Id)).ToListAsync();



                var requestedItemIds = payload.GoodsReturnCollectionDetails
                       .Select(x => x.ItemId)
                       .Distinct()
                       .ToList();

                var itemMasters = await _context.ItemMasters
                    .Include(x => x.ItemSupplierPrimary)
                    .Where(x => requestedItemIds.Contains(x.Id))
                    .ToListAsync();

                var remainingQty = await InventoryHelper.GetRemainingStockQtyAsync(
                    _context,
                    requestedItemIds,
                    payload.GoodReturn.StoreId
                );


                var itemCosts = await InventoryHelper.GetUnitCostAsync(_context, requestedItemIds);

                foreach (var detail in payload.GoodsReturnCollectionDetails)
                {
                    var grnDetail = grnDetails.FirstOrDefault(x => x.Id == detail.GrnDetailId);

                    if (grnDetail != null)
                    {
                        grnDetail.QtyReserved = grnDetail.QtyReserved + detail.CollectQty;
                    }

                    var itemQtyOnHand = remainingQty.TryGetValue(detail.ItemId, out var qty) ? qty : 0;
                    var itemMaster = itemMasters.FirstOrDefault(x => x.Id == detail.ItemId);

                    if (itemQtyOnHand <= 0)
                    {

                        var itemName = itemMaster?.ItemDescriptionEn ?? "Unknown Item";

                        throw new ValidationException(
                            $"Item '{itemName}' does not have sufficient stock. Current stock on hand: {itemQtyOnHand}."
                        );

                    }


                    decimal taxRatePercentage = payload.TaxRatePercentage ?? 0;

                    decimal unitCost = itemMaster?.ItemSupplierPrimary?.UnitCostInclTax2dp ?? 0;
                    decimal amtExclTax = unitCost * detail.CollectQty;

                    decimal taxAmount = 0;
                    if (taxRatePercentage > 0)
                    {
                        taxAmount = (amtExclTax * taxRatePercentage) / 100;

                        detail.TaxAmount = taxAmount;

                    }

                    detail.UnitCost = unitCost;
                    detail.Amount = amtExclTax;
                    detail.AmountInclTax = amtExclTax + taxAmount;


                    bool batchNumberIsLong = long.TryParse(detail.BatchNo, out long batchNumber);

                    var dt = DateTime.UtcNow.AddHours(7);
                    payload.CollectionDate = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);


                    /////////////////////STOCK ON GOOD RETURN////////////

                    
                    if (!itemCosts.TryGetValue(detail.ItemId, out var currentCost))
                    {
                        throw new ValidationException(
                            $"Current cost not found for ItemId {detail.ItemId}"
                        );
                    }




                    /////DEDUCT STOCK FROM ALLOCATED/////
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

                       new NpgsqlParameter("p_transaction_date", payload.CollectionDate),
                       new NpgsqlParameter("p_company_id", payload.CompanyId),
                       new NpgsqlParameter("p_store_id", payload.StoreId),
                       new NpgsqlParameter("p_item_id", detail.ItemId),
                       new NpgsqlParameter("p_qty", detail.GrnDetail.Qty),
                       new NpgsqlParameter("p_unit_cost", currentCost),
                       new NpgsqlParameter("p_transaction_type", "OUT"),
                       new NpgsqlParameter("p_reference_type", "GOODS_RETURN"),
                       new NpgsqlParameter("p_reference_id", payload.Id),
                       new NpgsqlParameter("p_line_reference_id", detail.Id),
                       new NpgsqlParameter("p_batch_id", (object?)detail.InventoryBatchId ?? DBNull.Value),
                       new NpgsqlParameter("p_batch_no", (object?)detail.BatchNo ?? DBNull.Value),
                       new NpgsqlParameter("p_expiry_date", (object?)detail.ExpiryDate ?? DBNull.Value),
                       new NpgsqlParameter("p_stock_type", "QTY_ON_ALLOCATED")
                   );


                    /////DEDUCT STOCK FROM STOCK ON HAND/////
                    if (payload.CollectMethod == "COLLECT")
                    {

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

                           new NpgsqlParameter("p_transaction_date", payload.CollectionDate),
                           new NpgsqlParameter("p_company_id", payload.CompanyId),
                           new NpgsqlParameter("p_store_id", payload.StoreId),
                           new NpgsqlParameter("p_item_id", detail.ItemId),
                           new NpgsqlParameter("p_qty", detail.CollectQty),
                           new NpgsqlParameter("p_unit_cost", currentCost),
                           new NpgsqlParameter("p_transaction_type", "OUT"),
                           new NpgsqlParameter("p_reference_type", "GOODS_RETURN"),
                           new NpgsqlParameter("p_reference_id", payload.Id),
                           new NpgsqlParameter("p_line_reference_id", detail.Id),
                           new NpgsqlParameter("p_batch_id", (object?)detail.InventoryBatchId ?? DBNull.Value),
                           new NpgsqlParameter("p_batch_no", (object?)detail.BatchNo ?? DBNull.Value),
                           new NpgsqlParameter("p_expiry_date", (object?)detail.ExpiryDate ?? DBNull.Value),
                           new NpgsqlParameter("p_stock_type", "QTY_ON_HAND")
                       );


                    }



                }

                //grn.Status = "COLLECTED";

                var datetime = DateTime.UtcNow.AddHours(7);
                grn.CollectedDate = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);
                grn.CollectedByUserId = dbUserId;

                grn.Status = "COLLECTED";

                payload.Status = "UPDATED";
                payload.CollectedByUserId = dbUserId;

               

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "GOODS_RETURN_COLLECTION",
                    entityId: payload.Id,
                    status: "UPDATED",
                    action: "APPROVE",
                    remark: $"Goods Return Collection {grn.ReturnNumber} has been updated by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                );


               


                // SAVE ONCE
                await _context.SaveChangesAsync();

                await _cacheService.DeleteByPrefixAsync("good_return_collection:list:*");
                await _cacheService.DeleteByPrefixAsync("good_return:list:*");


                // Clear cache
            });

            return await GetByIdAsync(id);


        }



    }
}

