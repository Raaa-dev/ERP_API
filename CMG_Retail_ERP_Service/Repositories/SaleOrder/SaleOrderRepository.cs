using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using TL;

namespace CMG_Retail_ERP_Service.Repositories.SaleOrder
{
    public class SalesOrderRepository : BaseRepository, ISalesOrderRepository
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

        public SalesOrderRepository(
            RetailErpContext context,
            IMapper mapper,
            IConfiguration config,
            IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository,
            IRedisCacheService cacheService,
            IWebHostEnvironment webHostEnvironment,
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
            string prefix,
            string? search,
            string? searchByItem,
            PaginationFilter pageFilter,
            SalesOrderFilterDto filter,
            string userId)
        {
            var input = JsonSerializer.Serialize(new
            {
                userId, // User-aware caching
                pageFilter.PageNo,
                pageFilter.PageSize,
                search = search?.ToLower(),
                searchByItem = searchByItem?.ToLower(),
                // 🔥 Explicit filter mapping
                filter
            });

            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

            return $"{prefix}:list:{Convert.ToHexString(hashBytes)}";
        }

        public async Task<PagedResponse<IEnumerable<SalesOrderReadDto>>> GetAllAsync(
            string? search,
            string? searchbyitem,
            PaginationFilter pageFilter,
            SalesOrderFilterDto filter)
        {
            var userId = (_currentUserService.UserId ?? "anonymous").ToString();
            string cacheKey = CreateCacheKey("sales_order",search,searchbyitem, pageFilter, filter, userId);

            try
            {
                // Skip cache for approval-related lists (real-time data needed)
                bool skipCache =
                    filter.Status == "SUBMITTED" ||
                    filter.CreatedById != null ||
                    filter.ApprovedById != null;

                if (!skipCache)
                {
                    var cachedResponse = await _cacheService
                        .GetObjectAsync<PagedResponse<IEnumerable<SalesOrderReadDto>>>(cacheKey);

                    if (cachedResponse != null)
                        return cachedResponse;
                }

                // Cache miss: Query database
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.SalesOrderHeaders
                    .Include(x=>x.SaleOrderDetails)
                    .ThenInclude(x=>x.ItemStore)
                    .ThenInclude(x=>x.Item)
                    .Include(x => x.Company)
                    .Include(x => x.Store)
                    .Include(x => x.Customer)
                    .ThenInclude(x=>x.Currency)
                    .Include(x => x.Customer)
                    .ThenInclude(x=>x.CreditTerm)
                    .Include(x => x.SalePersonUser)
                    .Include(x => x.CreatedByUser)
                    .Include(x=>x.UpdatedByUser)

                    .AsQueryable();

                // Apply search filter
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x =>
                        x.SaleOrderNumber.ToLower().Contains(val) ||
                        (x.CustomerReference != null && x.CustomerReference.ToLower().Contains(val)));
                }
                
                if (!string.IsNullOrEmpty(searchbyitem))
                {
                    var val = searchbyitem.ToLower();

                    queryable = queryable.Where(so =>
                        so.SaleOrderDetails.Any(d =>
                            d.ItemStore != null &&
                            d.ItemStore.Item != null &&
                            (
                                d.ItemStore.Item.ItemCode.ToLower().Contains(val) ||
                                d.ItemStore.Item.ItemDescriptionEn.ToLower().Contains(val)
                            )
                        )
                    );
                }

                // Apply filters
                if (filter.StoreId != null)
                {
                    queryable = queryable.Where(x => x.StoreId == filter.StoreId);
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }

                if (filter.CustomerId != null)
                {
                    queryable = queryable.Where(x => x.CustomerId == filter.CustomerId);
                }

                if (filter.SalePersonUserId != null)
                {
                    queryable = queryable.Where(x => x.SalePersonUserId == filter.SalePersonUserId);
                }

                if (filter.Channel != null)
                {
                    queryable = queryable.Where(x => x.Channel == filter.Channel);
                }

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.Transporter != null)
                {
                    queryable = queryable.Where(x => x.Transporter == filter.Transporter);
                }

                if (filter.TransactionDateFrom != null)
                {
                    queryable = queryable.Where(x => x.TransactionDate >= filter.TransactionDateFrom);
                }

                if (filter.TransactionDateTo != null)
                {
                    queryable = queryable.Where(x => x.TransactionDate <= filter.TransactionDateTo);
                }

                if (filter.DeliveryDateFrom != null)
                {
                    queryable = queryable.Where(x => x.DeliveryDate >= filter.DeliveryDateFrom);
                }

                if (filter.DeliveryDateTo != null)
                {
                    queryable = queryable.Where(x => x.DeliveryDate <= filter.DeliveryDateTo);
                }

                if (filter.CreatedById != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedById);
                }
                
                if (filter.ApprovedById != null)
                {
                    queryable = queryable.Where(x => x.UpdatedByUserId == filter.ApprovedById);
                }

                // Handle "Awaiting Approval" filter
                if (filter.IsAwaitingApproval == true)
                {
                    var userMaster = await _context.UserMasters
                        .Where(u => u.EmployeeId == userId)
                        .Select(u => new { u.Id, u.EmployeeId, u.Username })
                        .FirstOrDefaultAsync();

                    if (userMaster == null)
                    {
                        throw new ValidationException($"Employee {userId} not found.");
                    }

                    int dbUserId = userMaster.Id;

                    // Get user's role IDs
                    var userRoleIds = _context.UserMasters
                        .Where(u => u.Id == dbUserId)
                        .SelectMany(u => u.Roles)
                        .Select(r => r.Id);

                    // Filter for pending approvals assigned to user's roles
                    queryable = queryable.Where(so =>
                        _context.WorkflowInstances.Any(wi =>
                            wi.ModuleCode == "SALES_ORDER" &&
                            wi.ReferenceId == so.Id &&
                            wi.Status == "SUBMITTED" &&
                            _context.WorkflowPendings.Any(wp =>
                                wp.WorkflowInstanceId == wi.Id &&
                                wp.IsCompleted == false &&
                                userRoleIds.Contains(wp.RoleId)
                            )
                        )
                    );
                }

                // Get total count and paginated results
                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery()
                    .ToListAsync();

                var result = _mapper.Map<IEnumerable<SalesOrderReadDto>>(resultList);

                // Build paged response
                var pagedResponse = PaginationHelper.CreatePagedResponse<SalesOrderReadDto>(
                    result,
                    pageFilter,
                    totalRecord,
                    _uriRepository,
                    route ?? "");

                // Cache the response (skip if approval list)
                if (!skipCache)
                {
                    await _cacheService.SetObjectAsync(
                        cacheKey,
                        pagedResponse,
                        TimeSpan.FromSeconds(1)
                    );
                }

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<SalesOrderReadDto> GetByIdAsync(int id)
        {
            // Get workflow status histories
            var histories = await _context.WorkflowStatusHistories
                .Include(x => x.CreatedByUser)
                .Where(x => x.EntityType == "SALES_ORDER" && x.EntityId == id)
                .OrderBy(x => x.CreatedAt)
                .Select(x => new WorkflowStatusHistoryReadDto
                {
                    Status = x.Status,
                    Action = x.Action,
                    CreatedAt = x.CreatedAt,
                    CreatedByUserId = x.CreatedByUserId,
                    Remark = x.Remark,
                    EntityType = x.EntityType,
                    CreatedByUser = x.CreatedByUser == null ? null : new UserReadDto
                    {
                        Id = x.CreatedByUser.Id,
                        Username = x.CreatedByUser.Username,
                        EmployeeId = x.CreatedByUser.EmployeeId,
                        PhoneNumber = x.CreatedByUser.PhoneNumber,
                        UserType = x.CreatedByUser.UserType
                    }
                })
                .ToListAsync();

            // Get sales order entity with all related data
            var entity = await _context.SalesOrderHeaders
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.Store)
                .Include(x => x.Company)
                .Include(x => x.Customer)
                .Include(x => x.SalePersonUser)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .Include(x => x.SaleOrderDetails)
                    .ThenInclude(x => x.ItemStore)
                        .ThenInclude(x => x.Item)
                            .ThenInclude(x => x.ItemBarcodePrimary)
                .Include(x => x.SaleOrderDetails)
                    .ThenInclude(d => d.ItemStore)
                        .ThenInclude(s => s.Item)
                            .ThenInclude(i => i.Uom)
            
                .Include(x => x.SaleOrderDetails.Where(s=>s.DeliveredQty <= s.Qty))
                    .ThenInclude(x => x.ItemStore)
                        .ThenInclude(x => x.Store)
                .Include(x => x.SaleOrderDetails)
                    .ThenInclude(x => x.RetailTax)
                .Include(x => x.SaleOrderDetails)
                    .ThenInclude(x => x.DeliveryOrderDetails)
                    
                .FirstOrDefaultAsync(c => c.Id == id );

            if (entity == null)
            {
                throw new NotFoundException($"Sales Order with ID {id} not found.");
            }
            

            try
            {
                var readDto = _mapper.Map<SalesOrderReadDto>(entity);
                readDto.WorkflowStatusHistories = histories;
                foreach (var item in readDto.SaleOrderDetails)
                {
                    // Fetch the batch if it exists
                    var batch = _context.InventoryBatches
                        .FirstOrDefault(x => x.BatchNo == item.BatchNumber);
                    // Assign BatchId if a batch exists
                    item.BatchId = batch != null ? (int?)batch.Id : null;

                    // Mark batch control if batch exists
                    if (batch != null)
                    {
                        item.BatchControlItem = "BATCH_CONTROL";
                    }

                    var itemMaster = _context.ItemMasters
                    .Include(x => x.InventoryBatches)
                    .FirstOrDefault(x => x.Id == item.ItemId); // fetch the item

                    var inventoryBatches = itemMaster?.InventoryBatches
                        .Select(b => new BatchExpirySelectDto
                        {
                            Title = $"{b.ExpiryDate:yyyy-MM-dd} - {b.BatchNo}",
                            Value = b.Id.ToString(),
                            BatchNumber = b.BatchNo,
                            ExpiryDate = b.ExpiryDate.ToString()
                        })
                        .ToList();

                    item.BatchExpirySelect = inventoryBatches;


                }

                return readDto;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<SalesOrderReadDto> CreateAsync(SalesOrderCreateDto dto)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
            {
                throw new ValidationException($"Employee {userId} not found.");
            }

            int dbUserId = userMaster.Id;
            dto.Channel = "Wholesale";
            // Map DTO → entity
            var payload = _mapper.Map<SalesOrderHeader>(dto);
            payload.SaleOrderDetails?.Clear();
            await ExecuteInTransactionAsync(async () =>
            {
                // Validate details exist
                if (dto.SaleOrderDetails == null || !dto.SaleOrderDetails.Any())
                {
                    throw new ValidationException("Sales Order must have at least one detail line.");
                }

                // Add header, EF tracks it but does not save yet
                // SaleOrderNumber will be generated by DB trigger/function
                payload.Status = "DRAFT";
                _context.SalesOrderHeaders.Add(payload);

                // Prepare details using navigation property
                if (dto.SaleOrderDetails != null && dto.SaleOrderDetails.Any())
                {
                    var requestedItemStoreIds = dto.SaleOrderDetails
                        .Select(x => x.ItemStoreId)
                        .Distinct()
                        .ToList();

                    var itemStores = await _context.ItemStoreMaps
                        .Where(x => requestedItemStoreIds.Contains(x.Id))
                        .ToListAsync();

                    if (!itemStores.Any())
                    {
                        throw new NotFoundException("Item store mapping not found.");
                    }

                   

                    var itemIds = itemStores.Select(x => x.ItemId).Distinct().ToList();

                    var itemMasters = await _context.ItemMasters
                        .Where(x => itemIds.Contains(x.Id))
                        .ToListAsync();

                    if (!itemMasters.Any())
                    {
                        throw new NotFoundException("Item master not found.");
                    }
                    foreach (var dtoDetail in dto.SaleOrderDetails)
                    {
                        var itemStore = itemStores.FirstOrDefault(x => x.Id == dtoDetail.ItemStoreId);
                        
                        if (itemStore == null)
                        {
                            throw new ValidationException(
                                $"Item Store ID {dtoDetail.ItemStoreId} not found.");
                        }

                        // Verify item store belongs to the correct store
                        if (itemStore.StoreId != dto.StoreId)
                        {
                            var itemMaster = itemMasters.FirstOrDefault(x => x.Id == itemStore.ItemId);
                            throw new ValidationException(
                                $"Item {itemMaster?.ItemDescriptionEn ?? "unknown"} does not belong to the selected store.");
                        }
                        var Items = itemMasters.FirstOrDefault(x => x.Id == itemStore.ItemId);


                        // validate Stock only for batch Item
                        if(Items != null) { 

                            if(Items.BatchControlItem == "BATCH_CONTROL") { 
                            var InventoryBalanceBatch = await _context.InventoryStockBalances.Include(x=>x.Batch).FirstOrDefaultAsync(x => x.ItemId == Items.Id
                            && x.Batch != null && x.Batch.BatchNo == dtoDetail.BatchNumber && x.StoreId == dto.StoreId);

                            if(InventoryBalanceBatch != null && dtoDetail.Qty > InventoryBalanceBatch.QtyAvailable)
                                {
                                throw new ValidationException(
                                 $"Item {Items?.ItemDescriptionEn ?? "validate Stock"} .“Insufficient stock: requested quantity is greater than available.”");
                                }
                            }
                            else
                            {
                                var InventoryBalance = await _context.InventoryStockBalances.Include(x => x.Batch).FirstOrDefaultAsync(x => x.ItemId == Items.Id && x.StoreId == dto.StoreId);
                                if (InventoryBalance == null || dtoDetail.Qty > InventoryBalance.QtyAvailable )
                                {
                                    throw new ValidationException(
                                        $"Item Code {Items?.ItemCode ?? "validate Stock"} .“Insufficient stock: requested quantity is greater than available.”");
                                }
                            }
                        

                        }

                      
                        // Calculate amounts
                        var taxRate = dtoDetail.RetailTaxRatePercentage / 100;
                        var priceExcTax = dtoDetail.UnitPriceIncTax / (1 + taxRate);
                        // var taxAmount = Math.Round(priceExcTax * taxRate * dtoDetail.Qty, 2);
                        var margin = Math.Round((priceExcTax - dtoDetail.UnitCost) * dtoDetail.Qty, 2);

                        var detail = new SaleOrderDetail
                        {
                            ItemStoreId = itemStore.Id,
                            Qty = dtoDetail.Qty,
                            BatchNumber = dtoDetail.BatchNumber,
                            ExpiryDate = dtoDetail.ExpiryDate,
                            UnitCost = dtoDetail.UnitCost,
                            UnitPriceIncTax = dtoDetail.UnitPriceIncTax,
                            UnitPriceExclTax = dtoDetail.UnitPriceExclTax,
                            RetailTaxId = dtoDetail.RetailTaxId,
                            RetailTaxRatePercentage = dtoDetail.RetailTaxRatePercentage,
                            TaxAmount = dtoDetail.TaxAmount,
                            Margin = margin,
                            TotalAmount = dtoDetail.TotalAmount,
                            CancelledQty = dtoDetail.CancelledQty,
                            DeliveredQty = dtoDetail.DeliveredQty
                        };

                        // Add to navigation property
                        payload.SaleOrderDetails.Add(detail);
                    }
                }

                // Save everything at once (DB generates SaleOrderNumber here)
                await _context.SaveChangesAsync();

                // Add workflow history
                // await WorkflowHistoryHelper.AddAsync(
                //     _context,
                //     _httpContextAccessor,
                //     entityType: "SALE_ORDER",
                //     entityId: payload.Id,
                //     status: "DRAFT",
                //     action: "CREATE",
                //     remark: $"Sales Order {payload.SaleOrderNumber} created by {userMaster.Username}"
                // );
                //
                // await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("sales_order:list:*");
            });

            return await GetByIdAsync(payload.Id);
        }
        public async Task<SalesOrderReadDto> UpdateAsync(int id, SalesOrderUpdateDto dto)
        {
            await ExecuteInTransactionAsync(async () =>
            {
                // Load header
                var payload = await _context.SalesOrderHeaders
                    .Include(x => x.SaleOrderDetails)  // ✅ Add this
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Sales Order with ID {id} not found");

                if (payload.Status == "APPROVED")
                    throw new ValidationException(
                        $"Sales Order {payload.SaleOrderNumber} is already submitted or completed and cannot be modified."
                    );
                
                // Get all existing DOs for this SO
                var existingDOs = await _context.DeliveryOrderHeaders
                    .Include(d => d.DeliveryOrderDetails)
                    .Where(d => d.SaleOrderId == id)
                    .ToListAsync();

                // Sum requested qty per SO detail
                var existingDOQtyLookup = existingDOs
                    .SelectMany(d => d.DeliveryOrderDetails)
                    .GroupBy(d => d.SoDetailId)
                    .ToDictionary(g => g.Key, g => g.Sum(d => d.Qty));

                foreach (var soDetail in dto.SaleOrderDetails)
                {
                    var existingQty = existingDOQtyLookup.ContainsKey(soDetail.Id)
                        ? existingDOQtyLookup[soDetail.Id]
                        : 0;

                    var requestedItemStoreIds = dto.SaleOrderDetails
                       .Select(x => x.ItemStoreId)
                       .Distinct()
                       .ToList();

                    var itemStores = await _context.ItemStoreMaps
                        .Where(x => requestedItemStoreIds.Contains(x.Id))
                        .ToListAsync();

                    if (!itemStores.Any())
                    {
                        throw new NotFoundException("Item store mapping not found.");
                    }

                    var itemIds = itemStores.Select(x => x.ItemId).Distinct().ToList();
                    var itemStore = itemStores.FirstOrDefault(x => x.Id == soDetail.ItemStoreId);
                    var itemMasters = await _context.ItemMasters
                        .Where(x => itemIds.Contains(x.Id))
                        .ToListAsync();

                    var Items = itemMasters.FirstOrDefault(x => x.Id == itemStore.ItemId);
                    // validate Stock only for batch Item
                    if (Items != null)
                    {
                        // validate by batch
                        if(Items.BatchControlItem== "BATCH_CONTROL") { 
                        var InventoryBalance = await _context.InventoryStockBalances.Include(x => x.Batch).FirstOrDefaultAsync(x => x.ItemId == Items.Id
                        && x.Batch != null && x.Batch.BatchNo == soDetail.BatchNumber && x.StoreId == dto.StoreId);

                        if (InventoryBalance != null && soDetail.Qty > InventoryBalance.QtyOnHand)
                        {
                            throw new ValidationException(
                             $"Item {Items?.ItemDescriptionEn ?? "validate Stock"} .“Insufficient stock: requested quantity is greater than available.”");
                        }
                        }
                        else {
                        var InventoryBalanceNotBatch = await _context.InventoryStockBalances.Include(x => x.Batch).FirstOrDefaultAsync(x => x.ItemId == Items.Id && x.StoreId == dto.StoreId);
                        if (InventoryBalanceNotBatch != null && soDetail.Qty > InventoryBalanceNotBatch.QtyOnHand)
                        {
                            throw new ValidationException(
                                $"Item {Items?.ItemDescriptionEn ?? "validate Stock"} .“Insufficient stock: requested quantity is greater than available.”");
                        }

                        }
                    }



                    // Block if user reduces SO qty below already requested DO qty
                    if (soDetail.Qty < existingQty)
                    {
                        throw new ValidationException(
                            $"Cannot update Sale Order {payload.SaleOrderNumber}. " +
                            $"There are existing Delivery Orders with pending quantity ({existingQty}) " +
                            $"for Sale Order Detail {soDetail.Id}. " +
                            $"Sale Order quantity cannot be reduced below the requested Delivery Order quantity."
                        );
                    }
                }

                // Map header fields (exclude details)
                _mapper.Map(dto, payload);

                if (!dto.SaleOrderDetails.Any())
                {
                    throw new ValidationException($"Sales Order details not found");
                }

                var payloadDetails = await _context.SaleOrderDetails
                    .Where(x => x.SaleOrderId == id)
                    .ToListAsync();

                if (!payloadDetails.Any())
                {
                    throw new ValidationException($"Sales Order details not found");
                }
                var existingDetails = await _context.SaleOrderDetails
                    .Where(x => x.SaleOrderId == id)
                    .ToListAsync();

                if (!existingDetails.Any())
                    throw new ValidationException("Sales Order details not found");
              
                var dtoDetails = dto.SaleOrderDetails;

                // Dictionary for quick lookup
                var dtoById = dtoDetails
                    .Where(x => x.Id != 0)
                    .ToDictionary(x => x.Id);

                // 1️⃣ Update existing
                foreach (var dbDetail in existingDetails)
                {
                    if (dtoById.TryGetValue(dbDetail.Id, out var dtoDetail))
                    {
                        dbDetail.Qty = dtoDetail.Qty;
                        dbDetail.UnitPriceIncTax = dtoDetail.UnitPriceIncTax;
                        dbDetail.UnitPriceExclTax = dtoDetail.UnitPriceExclTax;
                        dbDetail.UnitCost = dtoDetail.UnitCost;
                        dbDetail.RetailTaxRatePercentage = dtoDetail.RetailTaxRatePercentage;
                        dbDetail.TotalAmount = dtoDetail.TotalAmount;
                        dbDetail.TaxAmount = dtoDetail.TaxAmount;
                        dbDetail.Margin = dtoDetail.Margin;
                        dbDetail.CancelledQty = dtoDetail.CancelledQty;
                        dbDetail.BatchNumber = dtoDetail.BatchNumber;
                        dbDetail.ExpiryDate = dtoDetail.ExpiryDate;

                      
                    }
                    else
                    {
                        // 2️⃣ Remove deleted rows
                        _context.SaleOrderDetails.Remove(dbDetail);
                    }
                }
                var updatedDetails = existingDetails;
      
                

                // 3️⃣ Add new
                var newDetails = dtoDetails.Where(x => x.Id == 0);

                foreach (var newDto in newDetails)
                {
                    var newEntity = _mapper.Map<SaleOrderDetail>(newDto);
                    newEntity.SaleOrderId = id;

                    await _context.SaleOrderDetails.AddAsync(newEntity);
                }
                
                bool isComplete = existingDetails
                    .Where(d => !_context.Entry(d).State.Equals(EntityState.Deleted))
                    .All(d => (d.DeliveredQty ?? 0) + (d.CancelledQty ?? 0) >= d.Qty);
                  
                if(isComplete){
                payload.Status ="COMPLETED"; 
                }
                // Recalculate header totals from current details (excluding deleted)
                var activeDetails = existingDetails
                    .Where(d => _context.Entry(d).State != EntityState.Deleted)
                    .ToList();

                payload.TotalOrderedQty = activeDetails.Sum(d => d.Qty);
                payload.TotalCancelledQty = activeDetails.Sum(d => d.CancelledQty ?? 0);

                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("sales_order:list:*");
            });

            return await GetByIdAsync(id);
        }
        public async Task<SalesOrderReadDto> RequestForApprovalStatusAsync(
            int id,
            SalesOrderStatusUpdateDto dto)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
            {
                throw new ValidationException($"Employee {userId} not found.");
            }

            int dbUserId = userMaster.Id;

            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.SalesOrderHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Sales Order with ID {id} not found");

                if (payload.Status != "DRAFT")
                    throw new ValidationException(
                        $"Sales Order {payload.SaleOrderNumber} has already been submitted or completed.");

                payload.Status = "SUBMITTED";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "SALE_ORDER",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "SUBMIT",
                    remark: $"Sales Order {payload.SaleOrderNumber} has been submitted by {userMaster.Username}" +
                            (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                );

                await _context.SaveChangesAsync();

                // Trigger workflow creation
                await _context.Database.ExecuteSqlRawAsync(
                    "SELECT fn_workflow_create(@module, @id, @userId, @remark)",
                    new NpgsqlParameter("module", "SALE_ORDER"),
                    new NpgsqlParameter("id", payload.Id),
                    new NpgsqlParameter("userId", dbUserId),
                    new NpgsqlParameter("remark", dto.Remark ?? "")
                );

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("sales_order:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<SalesOrderReadDto> ApproveStatusAsync(
            int id,
            SalesOrderStatusUpdateDto dto)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
            {
                throw new ValidationException($"Employee {userId} not found.");
            }

            int dbUserId = userMaster.Id;

            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.SalesOrderHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Sales Order with ID {id} not found");

                if (payload.Status != "SUBMITTED")
                {
                    throw new ValidationException(
                        $"Sales Order {payload.SaleOrderNumber} has already been approved or has not been submitted yet.");
                }

                // Call workflow approve function
                bool isFinal;
                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_approve(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "SALE_ORDER"));
                    command.Parameters.Add(new NpgsqlParameter("id", id));
                    command.Parameters.Add(new NpgsqlParameter("userId", dbUserId));
                    command.Parameters.Add(new NpgsqlParameter("remark", dto.Remark ?? ""));

                    if (command.Connection.State != ConnectionState.Open)
                        await command.Connection.OpenAsync();

                    isFinal = (bool)await command.ExecuteScalarAsync();
                }

                // If not final approval (multi-level workflow)
                if (!isFinal)
                {
                    await WorkflowHistoryHelper.AddAsync(
                        _context,
                        _httpContextAccessor,
                        entityType: "SALE_ORDER",
                        entityId: payload.Id,
                        status: "INCOMPLETE",
                        action: "INCOMPLETE",
                        remark: $"Sales Order {payload.SaleOrderNumber} has been approved by {userMaster.Username} (step approval)" +
                                (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                    );

                    await _context.SaveChangesAsync();
                }

                // If final approval
                if (isFinal)
                {
                    payload.Status = "INCOMPLETE";

                    await WorkflowHistoryHelper.AddAsync(
                        _context,
                        _httpContextAccessor,
                        entityType: "SALE_ORDER",
                        entityId: payload.Id,
                        status: "INCOMPLETE",
                        action: "APPROVE",
                        remark: $"Sales Order {payload.SaleOrderNumber} has been approved by {userMaster.Username}" +
                                (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                    );

                    await _context.SaveChangesAsync();
                }

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("sales_order:list:*");
            });

            return await GetByIdAsync(id);
        }
        public async Task<SalesOrderReadDto> RejectStatusAsync(
            int id,
            SalesOrderStatusUpdateDto dto)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
            {
                throw new ValidationException($"Employee {userId} not found.");
            }

            int dbUserId = userMaster.Id;

            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.SalesOrderHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Sales Order with ID {id} not found");

                if (payload.Status != "SUBMITTED")
                {
                    throw new ValidationException(
                        $"Sales Order {payload.SaleOrderNumber} has already been processed or has not been submitted yet.");
                }

                payload.Status = "REJECTED";

                // Call workflow reject function
                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_reject(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "SALE_ORDER"));
                    command.Parameters.Add(new NpgsqlParameter("id", id));
                    command.Parameters.Add(new NpgsqlParameter("userId", dbUserId));
                    command.Parameters.Add(new NpgsqlParameter("remark", dto.Remark ?? ""));

                    if (command.Connection.State != ConnectionState.Open)
                        await command.Connection.OpenAsync();

                    await command.ExecuteScalarAsync();
                }

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "SALE_ORDER",
                    entityId: payload.Id,
                    status: "REJECTED",
                    action: "REJECT",
                    remark: $"Sales Order {payload.SaleOrderNumber} has been rejected by {userMaster.Username}" +
                            (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                );

                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("sales_order:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<SalesOrderReadDto> CancelStatusAsync(
            int id,
            SalesOrderStatusUpdateDto dto)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
            {
                throw new ValidationException($"Employee {userId} not found.");
            }

            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.SalesOrderHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Sales Order with ID {id} not found");

                // Can only cancel DRAFT or APPROVED orders
                if (payload.Status != "DRAFT" && payload.Status != "INCOMPLETE")
                {
                    throw new ValidationException(
                        $"Sales Order {payload.SaleOrderNumber} cannot be cancelled. Current status: {payload.Status}");
                }

                var HasDeliveryOrder = await _context.DeliveryOrderHeaders
                    .AnyAsync(d => d.SaleOrderId == id && d.Status == "PENDING" || d.Status =="UPDATED");

                if (HasDeliveryOrder)
                {
                    throw new ValidationException(
                        $"Cannot cancel Sale Order. There is an existing Delivery Order for Sale Order Number {payload.SaleOrderNumber}."
                    );
                }
                payload.Status = "CANCELLED";

                // await WorkflowHistoryHelper.AddAsync(
                //     _context,
                //     _httpContextAccessor,
                //     entityType: "SALE_ORDER",
                //     entityId: payload.Id,
                //     status: "CANCELLED",
                //     action: "cancelled",
                //     remark: $"Sales Order {payload.SaleOrderNumber} has been cancelled by {userMaster.Username}" +
                //             (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                // );

                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("sales_order:list:*");
            });

            return await GetByIdAsync(id);
        }
        
        
        
         public async Task<PagedResponse<IEnumerable<SaleOrderInvoiceReadDto>>> GetAllSaleOrderInvoice(
            string? search,
            string? searchbyItem,
            PaginationFilter pageFilter,
            SalesOrderFilterDto filter)
        {
            var userId = (_currentUserService.UserId ?? "anonymous").ToString();
            string cacheKey = CreateCacheKey("sales_invoice",search,searchbyItem, pageFilter, filter, userId);

            try
            {
                // Skip cache for approval-related lists (real-time data needed)
                bool skipCache = filter.Status == "SUBMITTED";

                if (!skipCache)
                {
                    var cachedResponse = await _cacheService
                        .GetObjectAsync<PagedResponse<IEnumerable<SaleOrderInvoiceReadDto>>>(cacheKey);

                    if (cachedResponse != null)
                        return cachedResponse;
                }

                // Cache miss: Query database
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.SaleOrderInvoiceHeaders
                    .Include(x=>x.DeliveryOrder)
                    .ThenInclude(x => x.Store)
                    .Include(x=>x.DeliveryOrder)
                    .ThenInclude(x=>x.DeliveryOrderDetails)
                    .AsQueryable();

                // Apply search filter
                // if (!string.IsNullOrEmpty(search))
                // {
                //     var val = search.ToLower();
                //     queryable = queryable.Where(x =>
                //         x.ToLower().Contains(val) ||
                //         (x.CustomerReference != null && x.CustomerReference.ToLower().Contains(val)));
                // }

                // Apply filters
                // if (filter.StoreId != null)
                // {
                //     queryable = queryable.Where(x => x.st == filter.StoreId);
                // }
                //
                // if (filter.CompanyId != null)
                // {
                //     queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                // }
                //
                // if (filter.CustomerId != null)
                // {
                //     queryable = queryable.Where(x => x.CustomerId == filter.CustomerId);
                // }
                //
                // if (filter.SalePersonUserId != null)
                // {
                //     queryable = queryable.Where(x => x.SalePersonUserId == filter.SalePersonUserId);
                // }
                //
                // if (filter.Channel != null)
                // {
                //     queryable = queryable.Where(x => x.Channel == filter.Channel);
                // }

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                // if (filter.Transporter != null)
                // {
                //     queryable = queryable.Where(x => x.Transporter == filter.Transporter);
                // }
                //
                // if (filter.TransactionDateFrom != null)
                // {
                //     queryable = queryable.Where(x => x.TransactionDate >= filter.TransactionDateFrom);
                // }
                //
                // if (filter.TransactionDateTo != null)
                // {
                //     queryable = queryable.Where(x => x.TransactionDate <= filter.TransactionDateTo);
                // }
                //
                // if (filter.DeliveryDateFrom != null)
                // {
                //     queryable = queryable.Where(x => x.DeliveryDate >= filter.DeliveryDateFrom);
                // }
                //
                // if (filter.DeliveryDateTo != null)
                // {
                //     queryable = queryable.Where(x => x.DeliveryDate <= filter.DeliveryDateTo);
                // }

                if (filter.CreatedById != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedById);
                }

                // Handle "Awaiting Approval" filter
                if (filter.IsAwaitingApproval == true)
                {
                    var userMaster = await _context.UserMasters
                        .Where(u => u.EmployeeId == userId)
                        .Select(u => new { u.Id, u.EmployeeId, u.Username })
                        .FirstOrDefaultAsync();

                    if (userMaster == null)
                    {
                        throw new ValidationException($"Employee {userId} not found.");
                    }

                    int dbUserId = userMaster.Id;

                    // Get user's role IDs
                    var userRoleIds = _context.UserMasters
                        .Where(u => u.Id == dbUserId)
                        .SelectMany(u => u.Roles)
                        .Select(r => r.Id);

                   
                }

                // Get total count and paginated results
                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery()
                    .ToListAsync();
                
                var userIds = resultList.Select(x => x.UpdatedByUserId).Distinct().ToList();

                    // 2. Fetch only the names you need in one quick call
                var userDict = await _context.UserMasters
                    .Where(u => userIds.Contains(u.Id))
                    .ToDictionaryAsync(u => u.Id, u => u.Username);
                

                var result = _mapper.Map<IEnumerable<SaleOrderInvoiceReadDto>>(resultList);
                foreach (var dto in result)
                {
                    if (dto.UpdatedByUserId.HasValue && userDict.TryGetValue(dto.UpdatedByUserId.Value, out var name))
                    {
                        dto.UpdatedByUser = name;
                    }
                }
                // Build paged response
                var pagedResponse = PaginationHelper.CreatePagedResponse<SaleOrderInvoiceReadDto>(
                    result,
                    pageFilter,
                    totalRecord,
                    _uriRepository,
                    route ?? "");

                // Cache the response (skip if approval list)
                if (!skipCache)
                {
                    await _cacheService.SetObjectAsync(
                        cacheKey,
                        pagedResponse,
                        TimeSpan.FromSeconds(1)
                    );
                }

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<SaleOrderInvoiceReadDto> GetbySaleOrderInvoicebyId(int id)
            {
            // Get sales order entity with all related data
            var entity = await _context.SaleOrderInvoiceHeaders
                .AsNoTracking() 
                // .Include(s=>s.)
                .AsSplitQuery()
                .Include(s => s.SaleOrderInvoiceDetails)

                // 1. Include Delivery Order and its SalePersonUser 
                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.Store)
                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.Company)
                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.SalePersonUser)


                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.DeliveryOrderDetails)
                .ThenInclude(dod => dod.SoDetail)
                .ThenInclude(x=>x.ItemStore.Item.Uom)

                  .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.DeliveryOrderDetails)
                .ThenInclude(dod => dod.SoDetail)
                .ThenInclude(x => x.ItemStore.Item.WholesalePrice)
               // Include Tax
               .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.DeliveryOrderDetails)
                .ThenInclude(dod => dod.SoDetail)    
                .ThenInclude(x=>x.RetailTax)

                  //// Include Uom
                  //.Include(x => x.DeliveryOrder)
                  //.ThenInclude(d => d.SaleOrder)
                  //.ThenInclude(dod => dod.SaleOrderDetails)
                  //.ThenInclude(dostore => dostore.ItemStore)
                  //.ThenInclude(doditem => doditem.Item)
                  //.ThenInclude(x=>x.Uom)

                  .Include(x => x.DeliveryOrder)
                  .ThenInclude(x=>x.Customer)

                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.SaleOrder)
                .ThenInclude(dod => dod.SaleOrderDetails)
                .ThenInclude(dostore => dostore.ItemStore)
                .ThenInclude(doditem => doditem.Item)


                // Include WholesalePrice
                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.SaleOrder)
                .ThenInclude(dod => dod.SaleOrderDetails)
                .ThenInclude(dostore => dostore.ItemStore)
                .ThenInclude(doditem => doditem.Item.WholesalePrice)

         
   

                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
            {
                throw new NotFoundException($"Sales Order with ID {id} not found.");
            }
            

            try
            { 
                var CreatedBy = _context.UserMasters
                    .FirstOrDefault(u => entity.CreatedByUserId == u.Id);
                
                var UpdatedBy = _context.UserMasters
                    .FirstOrDefault(u => entity.UpdatedByUserId == u.Id);
  
                var readDto = _mapper.Map<SaleOrderInvoiceReadDto>(entity);

                readDto.CreatedBy = CreatedBy?.Username;
                readDto.UpdatedByUser = UpdatedBy?.Username;
                return readDto;
            }
            catch (Exception e)
            {
                throw;
            }
        }
        
        
          public async Task<SaleOrderInvoiceReadDto> GetInvoiceNumber(string invoiceNumber)
        {
            // Get sales order entity with all related data
            var entity = await _context.SaleOrderInvoiceHeaders
                .AsNoTracking()
                .AsSplitQuery()
                .Include(s => s.SaleOrderInvoiceDetails)
                
                // 1. Include Delivery Order and its Store
                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.Store)
                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.Company)
                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.SalePersonUser)

              
                // 2. Include DO Details -> SO Detail -> Item Data
                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.DeliveryOrderDetails)
                .ThenInclude(dod => dod.SoDetail)
                .ThenInclude(so => so.ItemStore)
                .ThenInclude(istore => istore.Item)
                .ThenInclude(item => item.Uom)
                
                
               .Include(x => x.DeliveryOrder) 
                .ThenInclude(d => d.DeliveryOrderDetails)
                .ThenInclude(dod => dod.SoDetail)    
                .ThenInclude(x=>x.RetailTax)

                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.DeliveryOrderDetails)
                .ThenInclude(dod => dod.SoDetail)
                .ThenInclude(so => so.ItemStore)
                .ThenInclude(istore => istore.Item)
                .ThenInclude(item => item.WholesalePrice)

                // 3. Include DO Details -> SO Detail -> Retail Tax
                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.SaleOrder)
                .ThenInclude(dod => dod.SaleOrderDetails)
                .ThenInclude(dostore => dostore.ItemStore)
                .ThenInclude(doditem => doditem.Item)
                .ThenInclude(x=>x.Uom)

       

                .Include(x => x.DeliveryOrder)
                .ThenInclude(d => d.SaleOrder)
                .ThenInclude(dod => dod.SaleOrderDetails)
                .ThenInclude(x=>x.RetailTax)
                .FirstOrDefaultAsync(c=>c.InvoiceNumber == invoiceNumber);

            if (entity == null)
            {
                throw new NotFoundException($"Sales Order with ID {invoiceNumber} not found.");
            }
            

            try
            {
                var CreatedBy = _context.UserMasters
                    .FirstOrDefault(u => entity.CreatedByUserId == u.Id);
                
                var UpdatedBy = _context.UserMasters
                    .FirstOrDefault(u => entity.UpdatedByUserId == u.Id);
  
                var readDto = _mapper.Map<SaleOrderInvoiceReadDto>(entity);

                readDto.CreatedBy = CreatedBy!.Username;
                readDto.UpdatedByUser = UpdatedBy!.Username;

                
                
                return readDto;
            }
            catch (Exception e)
            {
                throw;
            }
        }
          
        
        
           public async Task<SaleOrderInvoiceReadDto> UpdateInvoiceAsync(
            int id,
            SaleInvoiceUpdate dto)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
            {
                throw new ValidationException($"Employee {userId} not found.");
            }

            int dbUserId = userMaster.Id;

            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.SaleOrderInvoiceHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Sales Order with ID {id} not found");

                if (payload.Status != "PENDING")
                {
                    throw new ValidationException(
                        $"invoice Order {payload.InvoiceDate} has already been approved or has not been submitted yet.");
                }
                payload.InvoiceNumber = null; 
                payload.Status = "UPDATED";
                payload.UpdatedByUserId = dbUserId;
                //
                // Get Customer INFO To Determind Tax Type Prefix

                var DeliveryOrderInfo =
                    _context.DeliveryOrderHeaders.FirstOrDefault(s => s.Id == payload.DeliveryOrderId);

                if (DeliveryOrderInfo == null)
                {
                    throw new ValidationException(
                        $"Delivery Order Info not found.");
                }

                // var queryCustomerInfo = _context.CustomerMasters.First(s => s.Id == DeliveryOrderInfo.CustomerId);
                //
                // // get tax prefix from invocie form by store ID ;
                // var queryInvoiceForm = _context.InvoiceFormMasters.First(s=>s.StoreId == DeliveryOrderInfo.StoreId);
                //
                // // trigger invoice generate
                // if (queryCustomerInfo.IsTaxCustomer)
                // {
                //     payload.InvoiceNumber = queryInvoiceForm.TaxableCustomerPrefix + "-" + "testing01";
                //     
                // }
                // else
                // {
                //     payload.InvoiceNumber = queryInvoiceForm.NonTaxableCustomerPrefix + "-" + "testingnotax1";
                // }
                //
                //
                //
                //
                
        

                await _context.SaveChangesAsync();
                // Clear cache
                await _cacheService.DeleteByPrefixAsync("sales_invoice:list:*");
            });

            return await GetbySaleOrderInvoicebyId(id);
        }
        
        
    }
}