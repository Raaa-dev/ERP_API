using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace CMG_Retail_ERP_Service.Repositories.DeliveryOrder;

public class DeliveryOrderRepository : BaseRepository, IDeliveryOrderRepository
{
    private readonly RetailErpContext _context;
    private readonly IMapper _mapper;
    private readonly IConfiguration _config;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUriRepository _uriRepository;
    private readonly IRedisCacheService _cacheService;
    private readonly ICurrentUserService _currentUserService;

    protected override DbContext Context => _context;

    // Status constants
    private const string STATUS_PENDING = "PENDING";
    private const string STATUS_UPDATED = "UPDATED";
    private const string STATUS_CANCELLED = "CANCELLED";

    public DeliveryOrderRepository(
        RetailErpContext context,
        IMapper mapper,
        IConfiguration config,
        IHttpContextAccessor httpContextAccessor,
        IUriRepository uriRepository,
        IRedisCacheService cacheService,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _mapper = mapper;
        _config = config;
        _httpContextAccessor = httpContextAccessor;
        _uriRepository = uriRepository;
        _cacheService = cacheService;
        _currentUserService = currentUserService;
    }

    // ─── Cache Key ───────────────────────────────────────────────────────────

    private string CreateCacheKey(
        string? search,
        PaginationFilter pageFilter,
        DeliveryOrderFilterDto filter,
        string userId)
    {
        var input = JsonSerializer.Serialize(new
        {
            userId,
            pageFilter.PageNo,
            pageFilter.PageSize,
            search = search?.ToLower(),
            filter
        });

        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
        return $"delivery_order:list:{Convert.ToHexString(hashBytes)}";
    }

    // ─── GetAll ──────────────────────────────────────────────────────────────

    public async Task<PagedResponse<IEnumerable<DeliveryOrderReadDto>>> GetAllAsync(
        string? search,
        PaginationFilter pageFilter,
        DeliveryOrderFilterDto filter)
    {
        var userId = (_currentUserService.UserId ?? "anonymous").ToString();
        string cacheKey = CreateCacheKey(search, pageFilter, filter, userId);

        try
        {
            var cachedResponse = await _cacheService
                .GetObjectAsync<PagedResponse<IEnumerable<DeliveryOrderReadDto>>>(cacheKey);

            if (cachedResponse != null)
                return cachedResponse;

            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
            var queryable = _context.DeliveryOrderHeaders
                .Include(x => x.Company)
                .Include(x => x.Store)
                .Include(x => x.Customer)
                .Include(x => x.SalePersonUser)
                .Include(x => x.SaleOrder)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .AsQueryable();

            // Search by DO number, SO number, or customer reference
            if (!string.IsNullOrEmpty(search))
            {
                var val = search.ToLower();
                queryable = queryable.Where(x =>
                    x.DeliveryOrderNumber.ToLower().Contains(val) ||
                    x.SaleOrderNumber.ToLower().Contains(val) ||
                    (x.CustomerReference != null && x.CustomerReference.ToLower().Contains(val)));
            }

            if (filter.StoreId != null)
                queryable = queryable.Where(x => x.StoreId == filter.StoreId);

            if (filter.CompanyId != null)
                queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);

            if (filter.CustomerId != null)
                queryable = queryable.Where(x => x.CustomerId == filter.CustomerId);

            if (filter.SalePersonUserId != null)
                queryable = queryable.Where(x => x.SalePersonUserId == filter.SalePersonUserId);

            if (filter.SaleOrderId != null)
                queryable = queryable.Where(x => x.SaleOrderId == filter.SaleOrderId);

            if (filter.Status != null)
                queryable = queryable.Where(x => x.Status == filter.Status);

            if (filter.Transporter != null)
                queryable = queryable.Where(x => x.Transporter == filter.Transporter);

            if (filter.DeliveryDateFrom != null)
                queryable = queryable.Where(x => x.DeliveryDate >= filter.DeliveryDateFrom);

            if (filter.DeliveryDateTo != null)
                queryable = queryable.Where(x => x.DeliveryDate <= filter.DeliveryDateTo);

            if (filter.TransactionDateFrom != null)
                queryable = queryable.Where(x => x.TransactionDate >= filter.TransactionDateFrom);

            if (filter.TransactionDateTo != null)
                queryable = queryable.Where(x => x.TransactionDate <= filter.TransactionDateTo);
            if (filter.SaleOrderNumber != null)
                queryable = queryable.Where(x => x.SaleOrderNumber == filter.SaleOrderNumber);

            var totalRecord = await queryable.CountAsync();
            var resultList = await queryable
                .OrderByDescending(x => x.Id)
                .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                .Take(pageFilter.PageSize)
                .AsSplitQuery()
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<DeliveryOrderReadDto>>(resultList);

            var pagedResponse = PaginationHelper.CreatePagedResponse<DeliveryOrderReadDto>(
                result, pageFilter, totalRecord, _uriRepository, route ?? "");

            await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

            return pagedResponse;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    // ─── GetById ─────────────────────────────────────────────────────────────

    public async Task<DeliveryOrderReadDto> GetByIdAsync(int id)
    {
        var entity = await _context.DeliveryOrderHeaders
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Company)
            .Include(x => x.Store)
            .Include(x => x.Customer)
            .Include(x => x.SalePersonUser)
            // .Include(x => x.SaleOrder)
            // .ThenInclude(x => x.SaleOrderDetails)
            .Include(x => x.DeliveryOrderDetails)
            .ThenInclude(d => d.SoDetail)
            .ThenInclude(s => s.ItemStore)
            .ThenInclude(i => i.Item)
            .ThenInclude(i => i.Uom)
            .Include(x=>x.DeliveryOrderDetails)
            .ThenInclude(x=>x.SoDetail.RetailTax)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (entity == null)
            throw new NotFoundException($"Delivery Order with ID {id} not found.");

        return _mapper.Map<DeliveryOrderReadDto>(entity);
    }


    public async Task<DeliveryOrderReadDto> CreateFromSalesOrderAsync(int salesOrderId)
    {
        var userId = _currentUserService.UserId ?? null;
        var userMaster = await _context.UserMasters
            .Where(u => u.EmployeeId == userId)
            .Select(u => new { u.Id, u.EmployeeId, u.Username })
            .FirstOrDefaultAsync();

        if (userMaster == null)
            throw new ValidationException($"Employee {userId} not found.");

        // Load the approved Sales Order with all detail lines
        var salesOrder = await _context.SalesOrderHeaders
            .Include(x => x.SaleOrderDetails)
            .FirstOrDefaultAsync(x => x.Id == salesOrderId);

        if (salesOrder == null)
            throw new NotFoundException($"Sales Order with ID {salesOrderId} not found.");

        if (salesOrder.Status != "INCOMPLETE")
            throw new ValidationException(
                $"Cannot auto-create Delivery Order. " +
                $"Sales Order {salesOrder.SaleOrderNumber} is not APPROVED. " +
                $"Current status: {salesOrder.Status}");

        if (!salesOrder.SaleOrderDetails.Any())
            throw new ValidationException(
                $"Sales Order {salesOrder.SaleOrderNumber} has no detail lines to create a Delivery Order.");

        // Check if a DO already exists for this SO to prevent duplicates
        var existingDo = await _context.DeliveryOrderHeaders
            .Where(x => x.SaleOrderId == salesOrderId && x.Status != STATUS_CANCELLED)
            .FirstOrDefaultAsync();

        if (existingDo != null)
            throw new ValidationException(
                $"An active Delivery Order ({existingDo.DeliveryOrderNumber}) already exists " +
                $"for Sales Order {salesOrder.SaleOrderNumber}.");

        DeliveryOrderHeader payload = null!;

        await ExecuteInTransactionAsync(async () =>
        {
            // Build DO header mirroring the SO header
            payload = new DeliveryOrderHeader
            {
                SaleOrderId = salesOrder.Id,
                SaleOrderNumber = salesOrder.SaleOrderNumber,
                CompanyId = salesOrder.CompanyId,
                StoreId = salesOrder.StoreId,
                CustomerId = salesOrder.CustomerId,
                SalePersonUserId = salesOrder.SalePersonUserId,
                TransactionDate = DateOnly.FromDateTime(DateTime.UtcNow),
                DeliveryDate = salesOrder.DeliveryDate,
                BillingAddress = salesOrder.BillingAddress ?? string.Empty,
                ShippingAddress = salesOrder.ShippingAddress ?? string.Empty,
                Transporter = salesOrder.Transporter ?? string.Empty,
                CustomerReference = salesOrder.CustomerReference,
                TotalQty = salesOrder.TotalOrderedQty,
                Status = STATUS_PENDING,
                CreatedByUserId =userMaster.Id 
            };

            _context.DeliveryOrderHeaders.Add(payload);

            // Copy all SO detail lines into DO details with full SO qty
            foreach (var soDetail in salesOrder.SaleOrderDetails)
            {
                payload.DeliveryOrderDetails.Add(new DeliveryOrderDetail
                {
                    SoDetailId = soDetail.Id,
                    Qty = soDetail.Qty,   // Start with full SO qty; Store Ops will adjust
                    BatchNumber = soDetail.BatchNumber,
                    ExpiryDate = soDetail.ExpiryDate,

                   
                });
            }

            await _context.SaveChangesAsync();

            // await WorkflowHistoryHelper.AddAsync(
            //     _context,
            //     _httpContextAccessor,
            //     entityType: "DELIVERY_ORDER",
            //     entityId: payload.Id,
            //     status: STATUS_PENDING,
            //     action: "SUBMIT",
            //     remark: $"Delivery Order auto-created from approved Sales Order " +
            //                 $"{salesOrder.SaleOrderNumber} by {userMaster.Username}"
            // );
            //
            // await _context.SaveChangesAsync();

            await _cacheService.DeleteByPrefixAsync("delivery_order:list:*");
        });

        return await GetByIdAsync(payload.Id);
    }

    // ─── Manual Create (fallback / partial DO for remaining qty) ─────────────
    //
    // Used when: Store Ops creates a second DO for remaining unfulfilled SO qty
    // (BRD: "Create a new DO using the remaining item quantity once stock becomes available")

    public async Task<DeliveryOrderReadDto> CreateAsync(DeliveryOrderCreateDto dto)
    {
        var userId = _currentUserService.UserId ?? null;
        var userMaster = await _context.UserMasters
            .Where(u => u.EmployeeId == userId)
            .Select(u => new { u.Id, u.EmployeeId, u.Username })
            .FirstOrDefaultAsync();

        if (userMaster == null)
            throw new ValidationException($"Employee {userId} not found.");

        var salesOrder = await _context.SalesOrderHeaders
            .Include(x => x.SaleOrderDetails)
            .FirstOrDefaultAsync(x => x.Id == dto.SaleOrderId);

        if (salesOrder == null)
            throw new NotFoundException($"Sales Order with ID {dto.SaleOrderId} not found.");

        if (salesOrder.TotalDeliveredQty >= salesOrder.TotalOrderedQty)
            throw new ValidationException(
                $"Sales Order {salesOrder.SaleOrderNumber} is fully delivered and cannot create another Delivery Order.");
        // if (salesOrder.Status != "INCOMPLETE")
        //     throw new ValidationException(
        //         $"Sales Order {salesOrder.SaleOrderNumber} must be INCOMPLETE to create a Delivery Order Manual. " +
        //         $"Current status: {salesOrder.Status}");

        if (dto.DeliveryOrderDetails == null || !dto.DeliveryOrderDetails.Any())
            throw new ValidationException("Delivery Order must have at least one detail line.");
        
        // Get all existing DOs for this SO with their details
        var existingDOs = await _context.DeliveryOrderHeaders
            .Include(d => d.DeliveryOrderDetails)
            .Where(d => d.SaleOrderId == salesOrder.Id && d.Status != STATUS_CANCELLED)
            .ToListAsync();

        // Build a lookup of total quantities already requested per SO detail
        var existingDOQtyLookup = existingDOs
            .SelectMany(d => d.DeliveryOrderDetails)
            .GroupBy(d => d.SoDetailId)
            .ToDictionary(g => g.Key, g => g.Sum(d => d.Qty));

            // Check each new DO detail
        foreach (var doDetail in dto.DeliveryOrderDetails)
        {
            var soDetail = salesOrder.SaleOrderDetails
                .FirstOrDefault(d => d.Id == doDetail.SoDetailId);

            if (soDetail == null)
                throw new ValidationException($"Sale Order Detail {doDetail.SoDetailId} does not exist.");

            // Quantity already requested in previous DOs
            var existingQty = existingDOQtyLookup.ContainsKey(doDetail.SoDetailId) 
                ? existingDOQtyLookup[doDetail.SoDetailId] 
                : 0;
            var remainingQty = soDetail.Qty - existingQty;
            // Total requested including this new DO
            if ((existingQty + doDetail.Qty) > soDetail.Qty)
            {
                throw new ValidationException(
                    $"Cannot create Delivery Order. Total requested quantity for Sale Order {soDetail.SaleOrder.SaleOrderNumber} " +
                    $"exceeds the original quantity ({soDetail.Qty}). " +
                    $"The Delivery Order quantity cannot exceed the SO quantity. Current available quantity is {remainingQty}."
                );
            }
        }

        var payload = _mapper.Map<DeliveryOrderHeader>(dto);
        payload.DeliveryOrderDetails.Clear();
        payload.SaleOrderNumber = salesOrder.SaleOrderNumber;
        payload.Status = STATUS_PENDING;

        await ExecuteInTransactionAsync(async () =>
        {
            _context.DeliveryOrderHeaders.Add(payload);

            var soDetailIds = dto.DeliveryOrderDetails.Select(x => x.SoDetailId).Distinct().ToList();
            var soDetails = salesOrder.SaleOrderDetails
                .Where(x => soDetailIds.Contains(x.Id))
                .ToList();

            foreach (var dtoDetail in dto.DeliveryOrderDetails)
            {
                var soDetail = soDetails.FirstOrDefault(x => x.Id == dtoDetail.SoDetailId);

                if (soDetail == null)
                    throw new ValidationException(
                        $"Sales Order detail ID {dtoDetail.SoDetailId} not found in " +
                        $"Sales Order {salesOrder.SaleOrderNumber}.");

                if (dtoDetail.Qty <= 0)
                    throw new ValidationException(
                        $"Delivery quantity for SO detail {dtoDetail.SoDetailId} must be greater than zero.");

                if (dtoDetail.Qty > soDetail.Qty)
                    throw new ValidationException(
                        $"Delivery quantity ({dtoDetail.Qty}) for SO detail {dtoDetail.SoDetailId} " +
                        $"exceeds Sales Order quantity ({soDetail.Qty}).");

                payload.DeliveryOrderDetails.Add(new DeliveryOrderDetail
                {
                    SoDetailId = dtoDetail.SoDetailId,
                    Qty = dtoDetail.Qty,
                    BatchNumber = dtoDetail.BatchNumber,
                    ExpiryDate = dtoDetail.ExpiryDate
                });
            }
            salesOrder.Status = "INCOMPLETE";
            await _cacheService.DeleteByPrefixAsync("sales_order:list:*");
            await _context.SaveChangesAsync();

            // await WorkflowHistoryHelper.AddAsync(
            //     _context,
            //     _httpContextAccessor,
            //     entityType: "DELIVERY_ORDER",
            //     entityId: payload.Id,
            //     status: STATUS_PENDING,
            //     action: "SUBMIT",
            //     remark: $"Delivery Order manually created by {userMaster.Username} " +
            //                 $"from Sales Order {salesOrder.SaleOrderNumber}"
            // );
            //
            // await _context.SaveChangesAsync();

            await _cacheService.DeleteByPrefixAsync("delivery_order:list:*");
        });

        return await GetByIdAsync(payload.Id);
    }

    // ─── Update (Store Ops fulfills actual delivery qty) ─────────────────────
    //
    // This is the core Store Operation step from the flow diagram:
    //   "Review DO and Fulfill Required Quantity" → "Update DO" → triggers inventory update
    // Allowed from: PENDING or UPDATED
    // Transitions to: UPDATED
    // After this step, Invoice auto-creation would be triggered externally.

    public async Task<DeliveryOrderReadDto> UpdateAsync(int id, DeliveryOrderUpdateDto dto)
    {
        var userId = _currentUserService.UserId ?? null;
        var userMaster = await _context.UserMasters
            .Where(u => u.EmployeeId == userId)
            .Select(u => new { u.Id, u.EmployeeId, u.Username })
            .FirstOrDefaultAsync();

        if (userMaster == null)
            throw new ValidationException($"Employee {userId} not found.");


        await ExecuteInTransactionAsync(async () =>
        {
            var payload = await _context.DeliveryOrderHeaders
                .FirstOrDefaultAsync(x => x.Id == id);

            if (payload == null)
                throw new KeyNotFoundException($"Delivery Order with ID {id} not found.");

            if (payload.Status != STATUS_PENDING && payload.Status != STATUS_UPDATED)
                throw new ValidationException(
                    $"Delivery Order {payload.DeliveryOrderNumber} cannot be edited. " +
                    $"Only PENDING or UPDATED orders can be modified. " +
                    $"Current status: {payload.Status}");

            if (!dto.DeliveryOrderDetails.Any())
                throw new ValidationException("Delivery Order details cannot be empty.");

            var salesOrder = await _context.SalesOrderHeaders
            .Include(x => x.SaleOrderDetails)
            .FirstOrDefaultAsync(x => x.Id == payload.SaleOrderId);

            // Get all existing DOs for this SO with their details
            var existingDOs = await _context.DeliveryOrderHeaders
                .Include(d => d.DeliveryOrderDetails)
                .Where(d => d.SaleOrderId == salesOrder.Id && d.Status != STATUS_CANCELLED
                && d.Id != id)
                .ToListAsync();

            // Build a lookup of total quantities already requested per SO detail
            var existingDOQtyLookup = existingDOs
                .SelectMany(d => d.DeliveryOrderDetails)
                .GroupBy(d => d.SoDetailId)
                .ToDictionary(g => g.Key, g => g.Sum(d => d.Qty));



            // Map header-level fields
            _mapper.Map(dto, payload);

            // Transition to Pending
            payload.Status = STATUS_PENDING;
            // payload.TotalQty = payload.TotalQty;
            // Load current DO details
            var existingDetails = await _context.DeliveryOrderDetails
                .Where(x => x.DeliveryOrderId == id)
                .ToListAsync();

            // loop through existing details
            foreach (var detail in existingDetails)
            {
                var dtoDetail = dto.DeliveryOrderDetails.FirstOrDefault(x => x.Id == detail.Id);

                if (dtoDetail == null)
                {
                    // The detail was removed in the DTO, so delete it
                    _context.DeliveryOrderDetails.Remove(detail);
                    continue; // skip to next detail
                }

                if (dtoDetail.Qty <= 0)
                    throw new ValidationException(
                        $"Delivery quantity for detail {detail.Id} must be greater than zero.");

                // Update existing detail
                detail.Qty = dtoDetail.Qty;
                detail.BatchNumber = dtoDetail.BatchNumber;
                detail.ExpiryDate = dtoDetail.ExpiryDate;
            }


            foreach (var doDetail in dto.DeliveryOrderDetails)
            {
                var soDetail = salesOrder.SaleOrderDetails
                    .FirstOrDefault(d => d.Id == doDetail.SoDetailId);

                if (soDetail == null)
                    throw new ValidationException($"Sale Order Detail {doDetail.SoDetailId} does not exist.");

                // quantity from other DOs
                var existingQty = existingDOQtyLookup.ContainsKey(doDetail.SoDetailId)
                    ? existingDOQtyLookup[doDetail.SoDetailId]
                    : 0;

                // quantity from current DO before editing
                var currentDetail = existingDetails
                    .FirstOrDefault(x => x.SoDetailId == doDetail.SoDetailId);

                var currentQty = currentDetail?.Qty ?? 0;

                // remove current qty from total before validating
                var adjustedExistingQty = existingQty;

                if ((adjustedExistingQty + doDetail.Qty) > soDetail.Qty)
                {
                    throw new ValidationException(
                        $"Cannot update Delivery Order. Total requested quantity for Sale Order {soDetail.SaleOrder.SaleOrderNumber} " +
                        $"exceeds the original quantity ({soDetail.Qty})."
                    );
                }
            }

            var saleDetail = _context.SaleOrderDetails.FirstOrDefault(x => x.SaleOrderId == payload.SaleOrderId);
            // Add new details from DTO that are not yet in DB
            var newDetails = dto.DeliveryOrderDetails
                .Where(x => x.Id == 0) // assuming new items have Id = 0
                .Select(x => new DeliveryOrderDetail
                {
                    DeliveryOrderId = payload.Id,
                    Qty = x.Qty,
                    BatchNumber = x.BatchNumber,
                    ExpiryDate = x.ExpiryDate,
                    SoDetailId = saleDetail.Id
                    // map other fields
                });

            await _context.DeliveryOrderDetails.AddRangeAsync(newDetails);

            await _context.SaveChangesAsync();
            //
            // await WorkflowHistoryHelper.AddAsync(
            //     _context,
            //     _httpContextAccessor,
            //     entityType: "DELIVERY_ORDER",
            //     entityId: payload.Id,
            //     status: STATUS_UPDATED,
            //     action: "UPDATE",
            //     remark: $"Delivery Order {payload.DeliveryOrderNumber} updated by {userMaster.Username}. " +
            //                 $"Inventory reduction triggered."
            // );
            //
            // await _context.SaveChangesAsync();

            await _cacheService.DeleteByPrefixAsync("delivery_order:list:*");
        });

        return await GetByIdAsync(id);
    }

    // ─── Confirm (PENDING | UPDATED → DELIVERED) ─────────────────────────────

    public async Task<DeliveryOrderReadDto> ConfirmAsync(int id, DeliveryOrderStatusUpdateDto dto)
    {
        var userId = _currentUserService.UserId ?? null;
        var userMaster = await _context.UserMasters
            .Where(u => u.EmployeeId == userId)
            .Select(u => new { u.Id, u.EmployeeId, u.Username })
            .FirstOrDefaultAsync();

        if (userMaster == null)
            throw new ValidationException($"Employee {userId} not found.");

        await ExecuteInTransactionAsync(async () =>
        {
            var payload = await _context.DeliveryOrderHeaders
            .Include(x=>x.DeliveryOrderDetails)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (payload == null)
                throw new KeyNotFoundException($"Delivery Order with ID {id} not found.");

            if (payload.Status != STATUS_PENDING && payload.Status != STATUS_UPDATED)
                throw new ValidationException(
                    $"Delivery Order {payload.DeliveryOrderNumber} must be PENDING or UPDATED " +
                    $"to confirm delivery. Current status: {payload.Status}");
            if (payload.Status == "APPROVED" | payload.Status == "UPDATED")
            {
                throw new ValidationException(
                    $"Delivery Order with ID {id} is already approved and cannot be ship again."
                );
            }

            payload.Status = "UPDATED";
            
            // update sale order statis
            await UpdateSaleOrderAfterDeliveryAsync(payload.SaleOrderId);
            await GenerateSaleOrderInvoice(id,payload.SaleOrderId);
            await BeginProcessStockOutForShippingDO(payload.DeliveryOrderDetails);
            //// Clear cache
            await _cacheService.DeleteByPrefixAsync("sales_order:list:*");
            //
        
            await _context.SaveChangesAsync();

            await _cacheService.DeleteByPrefixAsync("delivery_order:list:*");
        });

        return await GetByIdAsync(id);
    }

    private async Task BeginProcessStockOutForShippingDO(IEnumerable<DeliveryOrderDetail> details)
    {
        if (details == null || !details.Any())
            return;

        var itemStoreIds = details
            .Select(x => x.SoDetail.ItemStoreId)
            .ToHashSet();

        var itemStoreMaps = await _context.ItemStoreMaps
            .Where(x => itemStoreIds.Contains(x.Id))
            .ToListAsync();

        var itemIds = itemStoreMaps
            .Select(x => x.ItemId)
            .ToList();

        var costs = await InventoryHelper.GetUnitCostAsync(_context, itemIds);

        var transactionDate = DateTime.SpecifyKind(
            DateTime.UtcNow.AddHours(7),
            DateTimeKind.Unspecified
        );

        foreach (var dt in details)
        {
            var itemStoreMap = itemStoreMaps.FirstOrDefault(x => x.Id == dt.SoDetail.ItemStoreId);
            int? GetBatchId = (int?)_context.InventoryStockBalances.Include(x=>x.Batch).FirstOrDefault(x => x.Batch!=null 
            && x.Batch.BatchNo == dt.BatchNumber)?.BatchId ?? null;
            if (itemStoreMap == null)
            {
                throw new NotFoundException(
                    $"Item Store Map ID {dt.SoDetail.ItemStoreId} not found."
                );
            }

            if (!costs.TryGetValue(itemStoreMap.ItemId, out var currentCost))
            {
                throw new ValidationException(
                    $"Current cost not found for ItemId {itemStoreMap.ItemId}"
                );
            }
            try {
                await _context.Database.ExecuteSqlRawAsync(
                   @"SELECT public.fn_inventory_out(
                    @p_transaction_date,
                    @p_store_id,
                    @p_item_id,
                    @p_qty,
                    @p_reference_type,
                    @p_reference_id,
                    @p_batch_id,
                    @p_affect_avg_cost
            );",
                   new NpgsqlParameter("p_transaction_date", transactionDate),
                   new NpgsqlParameter("p_store_id", itemStoreMap.StoreId),
                   new NpgsqlParameter("p_item_id", itemStoreMap.ItemId),
                   new NpgsqlParameter("p_qty", dt.Qty),
                   new NpgsqlParameter("p_reference_type", "DELIVERY_ORDER"),
                   new NpgsqlParameter("p_reference_id", dt.DeliveryOrderId),
                   new NpgsqlParameter("p_batch_id", (object?)GetBatchId ?? DBNull.Value),   // or actual batch id
                   new NpgsqlParameter("p_affect_avg_cost", true)
               );
           
            }
            catch (PostgresException ex)
            {
                // message raised inside PostgreSQL function
                var errorMessage = ex.MessageText;

                throw new Exception($"Inventory error: {errorMessage}");
            }

        }

    }



    private async Task GenerateSaleOrderInvoice(int DoID,int saleOrderId)
    {
        var userId = _currentUserService.UserId ?? null;
        var userMaster = await _context.UserMasters
            .Where(u => u.EmployeeId == userId)
            .Select(u => new { u.Id, u.EmployeeId, u.Username })
            .FirstOrDefaultAsync();

        if (userMaster == null)
            throw new ValidationException($"Employee {userId} not found.");
        
        var DeliveryOrder = await _context.DeliveryOrderHeaders
            .Include(x => x.DeliveryOrderDetails)
            .FirstOrDefaultAsync(x => x.Id == DoID);

        if (DeliveryOrder == null)
            throw new KeyNotFoundException($"Sale Order {DoID} not found.");
        // 3. Prevent Duplicate Invoices (Optional but recommended)
        var existingInvoice = await _context.SaleOrderInvoiceHeaders
            .AnyAsync(x => x.DeliveryOrderId == DoID);
        if (existingInvoice)
            throw new ValidationException("An invoice for this delivery order already exists.");
      
        // 4. Calculate Total Amount
        var totalAmount = DeliveryOrder.DeliveryOrderDetails
            .Sum(d => d.Qty * d.SoDetail.UnitPriceIncTax);

        // 5. Generate Invoice Header
        var invoiceHeader = new SaleOrderInvoiceHeader
        {
            DeliveryOrderId = DeliveryOrder.Id,
            InvoiceDate = DateOnly.FromDateTime(DateTime.Now),
            TotalAmount = totalAmount,
            Status = "PENDING", 
            InvoiceNumber = null, 
            CreatedByUserId = userMaster.Id,
            CreatedAt = DateTime.Now
        };

        // 6. Generate Invoice Details
        foreach (var item in DeliveryOrder.DeliveryOrderDetails)
        {
            var invoiceDetail = new SaleOrderInvoiceDetail
            {
                DeliveryOrderDetailId = item.Id,
                SaleOrderInvoiceId = saleOrderId ,
                InvoiceQty = item.Qty,
            };
            invoiceHeader.SaleOrderInvoiceDetails.Add(invoiceDetail);
        }

        // 7. Save to Database
        _context.SaleOrderInvoiceHeaders.Add(invoiceHeader);
        await _context.SaveChangesAsync();
        await _cacheService.DeleteByPrefixAsync("sales_invoice:list:*");
    }

    
    private async Task UpdateSaleOrderAfterDeliveryAsync(int saleOrderId)
    {
        var saleOrder = await _context.SalesOrderHeaders
            .Include(x => x.SaleOrderDetails)
            .FirstOrDefaultAsync(x => x.Id == saleOrderId);

        if (saleOrder == null)
            throw new KeyNotFoundException($"Sale Order {saleOrderId} not found.");

        var Deliveryorder = await _context.DeliveryOrderHeaders
            .Include(x => x.DeliveryOrderDetails)
            .FirstOrDefaultAsync(x => x.SaleOrderId == saleOrderId);

        if(Deliveryorder!=null)
        foreach (var soDetail in saleOrder.SaleOrderDetails)
        {
            soDetail.DeliveredQty = _context.DeliveryOrderDetails
                .Where(d => d.SoDetailId == soDetail.Id)
                .Sum(d => d.Qty);
        }

        saleOrder.TotalDeliveredQty = saleOrder.SaleOrderDetails.Sum(x => x.DeliveredQty);

        saleOrder.Status =
            saleOrder.SaleOrderDetails.All(x => x.DeliveredQty + x.CancelledQty >= x.Qty)
                ? "COMPLETED"
                : "INCOMPLETE";
    }

    // ─── Cancel (PENDING | UPDATED → CANCELLED) ──────────────────────────────

    public async Task<DeliveryOrderReadDto> CancelAsync(int id, DeliveryOrderStatusUpdateDto dto)
    {
        var userId = _currentUserService.UserId ?? null;
        var userMaster = await _context.UserMasters
            .Where(u => u.EmployeeId == userId)
            .Select(u => new { u.Id, u.EmployeeId, u.Username })
            .FirstOrDefaultAsync();

        if (userMaster == null)
            throw new ValidationException($"Employee {userId} not found.");

        await ExecuteInTransactionAsync(async () =>
        {
            var payload = await _context.DeliveryOrderHeaders
                .FirstOrDefaultAsync(x => x.Id == id);

            if (payload == null)
                throw new KeyNotFoundException($"Delivery Order with ID {id} not found.");

            if (payload.Status == STATUS_CANCELLED || payload.Status == STATUS_UPDATED)
                throw new ValidationException(
                    $"Delivery Order {payload.DeliveryOrderNumber} cannot be cancelled. " +
                    $"Only PENDING orders can be cancelled. " +
                    $"Current status: {payload.Status}");

            payload.Status = STATUS_CANCELLED;
            

            await _context.SaveChangesAsync();

            await _cacheService.DeleteByPrefixAsync("delivery_order:list:*");
        });

        return await GetByIdAsync(id);
    }


    public async Task<IEnumerable<SelectedSaleOrderReadDto>> GetAllSaleOrderAsync()
    {
        // var queryable = _context.SalesOrderHeaders
        //     .Where(x => x.Status != "COMPLETE" && x.Status != "DRAFT" 
        //                 && x.TotalDeliveredQty + x.TotalCancelledQty < x.TotalOrderedQty);

        var queryable = _context.SalesOrderHeaders
                .Where(so =>
                    so.Status == "INCOMPLETE" &&

                    // Remaining quantity exists
                    (
                        _context.DeliveryOrderHeaders
                            .Where(d => d.SaleOrderId == so.Id && d.Status != "CANCELLED")
                            .SelectMany(d => d.DeliveryOrderDetails)
                            .Sum(d => (decimal?)d.Qty) ?? 0
                    ) < so.TotalOrderedQty
                );
        var resultList = await queryable
            .OrderByDescending(x => x.Id)
            .AsSplitQuery()
            .ToListAsync();

        return _mapper.Map<IEnumerable<SelectedSaleOrderReadDto>>(resultList);
    }

    public async Task<IEnumerable<DeliveryOrderReadDto>> GetBySaleOrderIdAsync(int id)
    {
        var queryable =  _context.DeliveryOrderHeaders
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Company)
            .Include(x => x.Store)
            .Include(x => x.Customer)
            .Include(x => x.SalePersonUser)
            .Include(x => x.SaleOrder)
            .ThenInclude(x => x.SaleOrderDetails)
            .Include(x => x.DeliveryOrderDetails)
            .ThenInclude(d => d.SoDetail)
            .ThenInclude(s => s.ItemStore)
            .ThenInclude(i => i.Item)
            .ThenInclude(i => i.Uom)
            .Where(x => x.SaleOrderId == id);

        if (queryable == null)
            throw new NotFoundException($"Delivery Order with Sale ID {id} not found.");
        var resultList = await queryable
            .OrderByDescending(x => x.Id)
            .AsSplitQuery()
            .ToListAsync();


        return _mapper.Map<IEnumerable<DeliveryOrderReadDto>>(resultList);
    }

}