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
using CMG_Retail_ERP_Service.Repositories.SaleCreditNote.Dto;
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

namespace CMG_Retail_ERP_Service.Repositories.SaleCreditNote
{
    public class SaleCreditNoteRepository : BaseRepository, ISaleCreditNoteRepository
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

        public SaleCreditNoteRepository(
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
            PaginationFilter pageFilter,
            SaleCreditNoteFilterDto filter,
            string userId)
        {
            var input = JsonSerializer.Serialize(new
            {
                userId, // User-aware caching
                pageFilter.PageNo,
                pageFilter.PageSize,
                search = search?.ToLower(),
                filter
            });

            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

            return $"{prefix}:list:{Convert.ToHexString(hashBytes)}";
        }

        public async Task<PagedResponse<IEnumerable<SaleCreditNoteReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            SaleCreditNoteFilterDto filter)
        {
            var userId = (_currentUserService.UserId ?? "anonymous").ToString();
            string cacheKey = CreateCacheKey("sales_credit_note",search, pageFilter, filter, userId);

            try
            {
                // Skip cache for approval-related lists (real-time data needed)
                bool skipCache = filter.Status == "SUBMITTED";

                if (!skipCache)
                {
                    var cachedResponse = await _cacheService
                        .GetObjectAsync<PagedResponse<IEnumerable<SaleCreditNoteReadDto>>>(cacheKey);

                    if (cachedResponse != null)
                        return cachedResponse;
                }

                // Cache miss: Query database
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.SoInvoiceCreditNoteHeaders
                    .Include(x=>x.SoInvoiceCreditNoteDetails)
                    .Include(x => x.Company)
                    .Include(x => x.Store)
                    .Include(x => x.Customer)
                    .ThenInclude(x=>x.Currency)
                    .Include(x => x.Customer)
                    .ThenInclude(x=>x.CreditTerm)
                    .Include(x => x.SalePersonUser)
                    .Include(x=>x.OriginalInvoice)
                    .Include(x => x.CreatedByUser)
     

                    .AsQueryable();

                // Apply search filter
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x =>
                        x.CreditNoteNumber.ToLower().Contains(val) ||
                        (x.CustomerReference != null && x.CustomerReference.ToLower().Contains(val)));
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
                

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }
                

                if (filter.TransactionDateFrom != null)
                {
                    queryable = queryable.Where(x => x.TransactionDate >= filter.TransactionDateFrom);
                }

                if (filter.TransactionDateTo != null)
                {
                    queryable = queryable.Where(x => x.TransactionDate <= filter.TransactionDateTo);
                }
                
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

                var result = _mapper.Map<IEnumerable<SaleCreditNoteReadDto>>(resultList);

                // Build paged response
                var pagedResponse = PaginationHelper.CreatePagedResponse<SaleCreditNoteReadDto>(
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

        public async Task<SaleCreditNoteReadDto> GetByIdAsync(int id)
        {

            // Get sales order entity with all related data
            var entity = await _context.SoInvoiceCreditNoteHeaders
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.SoInvoiceCreditNoteDetails)
                .ThenInclude(x=>x.ItemStore.Item.Uom)
                .Include(x => x.Store)
                .Include(x => x.Customer)
                .ThenInclude(c => c.Currency)
                .Include(x => x.Customer)
                .ThenInclude(c => c.CreditTerm)
                .Include(x => x.CreatedByUser)
                .Include(x => x.SoInvoiceCreditNoteDetails)
                .Include(x=>x.OriginalInvoice)
                .ThenInclude(x=>x.DeliveryOrder)
                 .Include(x => x.Company)
                .FirstOrDefaultAsync(c => c.Id == id );
            

            if (entity == null)
            {
                throw new NotFoundException($"Sales Order with ID {id} not found.");
            }
            

            try
            {
                var readDto = _mapper.Map<SaleCreditNoteReadDto>(entity);
                // readDto.WorkflowStatusHistories = histories;
                
                return readDto;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        public async Task<SaleCreditNoteReadDto> CreateAsync(SaleCreditNoteCreateDto dto)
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

            // Map DTO → entity
            var payload = _mapper.Map<SoInvoiceCreditNoteHeader>(dto);
            payload.SoInvoiceCreditNoteDetails?.Clear();
            await ExecuteInTransactionAsync(async () =>
            {
                // Validate details exist
                if (dto == null || !dto.SoInvoiceCreditNoteDetails.Any())
                {
                    throw new ValidationException("Sales Order must have at least one detail line.");
                }

                // Add header, EF tracks it but does not save yet
                // SaleOrderNumber will be generated by DB trigger/function
                payload.Status = "DRAFT";
                _context.SoInvoiceCreditNoteHeaders.Add(payload);

                // Prepare details using navigation property
                if (dto.SoInvoiceCreditNoteDetails != null && dto.SoInvoiceCreditNoteDetails.Any())
                {
                    var requestedItemStoreIds = dto.SoInvoiceCreditNoteDetails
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
                    foreach (var dtoDetail in dto.SoInvoiceCreditNoteDetails)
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

                      
                        var detail = new SoInvoiceCreditNoteDetail()
                        {
                            // SoInvoiceCnId = ,
                            ItemStoreId = itemStore.Id,
                            Qty = dtoDetail.Qty,
                            BatchNumber = dtoDetail.BatchNumber,
                            ExpiryDate = dtoDetail.ExpiryDate,
                            TaxAmount = dtoDetail.TaxAmount,
                            TotalAmount = dtoDetail.TotalAmount

                        };

                        // Add to navigation property
                        payload.SoInvoiceCreditNoteDetails.Add(detail);
                    }
                }

                // Save everything at once (DB generates SaleOrderNumber here)
                await _context.SaveChangesAsync();
                

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("sales_credit_note:list:*");
            });

            return await GetByIdAsync(payload.Id);
        }
        public async Task<SaleCreditNoteReadDto> UpdateAsync(int id, SaleCreditNoteUpdateDto dto)
        {
            await ExecuteInTransactionAsync(async () =>
            {
                // Load header
                var payload = await _context.SoInvoiceCreditNoteHeaders
                    .Include(x => x.SoInvoiceCreditNoteDetails)  // ✅ Add this
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Sales Credit Note with ID {id} not found");

                if (payload.Status == "UPDATED")
                    throw new ValidationException(
                        $"Sales Credit Note {payload.Id} is already submitted or completed and cannot be modified."
                    );
                
                // Get all existing DOs for this SO
                var existingDOs = await _context.SoInvoiceCreditNoteHeaders
                    .Include(d => d.SoInvoiceCreditNoteDetails)
                    .Where(d => d.Id == id)
                    .ToListAsync();

                // Sum requested qty per SO detail
                var existingDOQtyLookup = existingDOs
                    .SelectMany(d => d.SoInvoiceCreditNoteDetails)
                    .GroupBy(d => d.SoInvoiceCnId)
                    .ToDictionary(g => g.Key, g => g.Sum(d => d.Qty));
                

                // Map header fields (exclude details)
                _mapper.Map(dto, payload);

                if (!dto.soInvoiceCreditNoteDetails.Any())
                {
                    throw new ValidationException($"Sales Credit Note details not found");
                }

                var payloadDetails = await _context.SoInvoiceCreditNoteDetails
                    .Where(x => x.SoInvoiceCnId == id)
                    .ToListAsync();

                if (!payloadDetails.Any())
                {
                    throw new ValidationException($"Sales Credit Note details not found");
                }
                var existingDetails = await _context.SoInvoiceCreditNoteDetails
                    .Where(x => x.SoInvoiceCnId == id)
                    .ToListAsync();

                if (!existingDetails.Any())
                    throw new ValidationException("Sales Credit Note details not found");
              
                var dtoDetails = dto.soInvoiceCreditNoteDetails;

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
                        dbDetail.TotalAmount = dtoDetail.TotalAmount;
                        dbDetail.TaxAmount = dtoDetail.TaxAmount;
                    }
                    else
                    {
                        // 2️⃣ Remove deleted rows
                        _context.SoInvoiceCreditNoteDetails.Remove(dbDetail);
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
                
                // payload.Status ="COMPLETED"; 
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("sales_credit_note:list:*");
            });

            return await GetByIdAsync(id);
        }
        public async Task<SaleCreditNoteReadDto> RequestForApprovalStatusAsync(
            int id,
            SaleCreditNoteStatusUpdate dto)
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
                var payload = await _context.SoInvoiceCreditNoteHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);
        
                if (payload == null)
                    throw new KeyNotFoundException($"Sales Credit Note with ID {id} not found");
        
                if (payload.Status != "DRAFT")
                    throw new ValidationException(
                        $"Sales Credit Note {payload.Id} has already been submitted or completed.");
        
                payload.Status = "SUBMITTED";
        
                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "SO_CREDIT_NOTE",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "SUBMIT",
                    remark: $"Sales Credit Note {payload.Id} has been submitted by {userMaster.Username}" +
                            (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                );
        
                await _context.SaveChangesAsync();
        
                // Trigger workflow creation
                await _context.Database.ExecuteSqlRawAsync(
                    "SELECT fn_workflow_create(@module, @id, @userId, @remark)",
                    new NpgsqlParameter("module", "SO_CREDIT_NOTE"),
                    new NpgsqlParameter("id", payload.Id),
                    new NpgsqlParameter("userId", dbUserId),
                    new NpgsqlParameter("remark", dto.Remark ?? "")
                );
        
                // Clear cache
                await _cacheService.DeleteByPrefixAsync("sales_credit_note:list:*");
            });
        
            return await GetByIdAsync(id);
        }
        //
        public async Task<SaleCreditNoteReadDto> ApproveStatusAsync(
            int id,
            SaleCreditNoteStatusUpdate dto)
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
                try
                {
                    var payload = await _context.SoInvoiceCreditNoteHeaders
                         .Include(x => x.SoInvoiceCreditNoteDetails)
                        .FirstOrDefaultAsync(x => x.Id == id);

                    if (payload == null)
                        throw new KeyNotFoundException($"Sales Credit Note with ID {id} not found");

                    if (payload.Status != "SUBMITTED")
                    {
                        throw new ValidationException(
                            $"Sales Credit Note {payload.Id} has already been approved or has not been submitted yet.");
                    }

                    // Call workflow approve function
                    bool isFinal;
                    await using (var command = _context.Database.GetDbConnection().CreateCommand())
                    {
                        command.CommandText = "SELECT fn_workflow_approve(@module, @id, @userId, @remark)";
                        command.Parameters.Add(new NpgsqlParameter("module", "SO_CREDIT_NOTE"));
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
                            entityType: "SO_CREDIT_NOTE",
                            entityId: payload.Id,
                            status: "UPDATED",
                            action: "APPROVE",
                            remark: $"Sales Credit Note {payload.Id} has been approved by {userMaster.Username} (step approval)" +
                                    (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                        );

                        await _context.SaveChangesAsync();
                    }

                    // If final approval
                    if (isFinal)
                    {
                        payload.Status = "UPDATED";

                        await WorkflowHistoryHelper.AddAsync(
                            _context,
                            _httpContextAccessor,
                            entityType: "SO_CREDIT_NOTE",
                            entityId: payload.Id,
                            status: "UPDATED",
                            action: "APPROVE",
                            remark: $"Sales Credit Note {payload.Id} has been approved by {userMaster.Username}" +
                                    (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                        );

                        await _context.SaveChangesAsync();
                    }
                    // stock in process when approved
                    await BeginProcessStockInForCN(payload.SoInvoiceCreditNoteDetails);

                    // Clear cache
                    await _cacheService.DeleteByPrefixAsync("sales_credit_note:list:*");
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            });
        
            return await GetByIdAsync(id);
        }

        private async Task BeginProcessStockInForCN(IEnumerable<SoInvoiceCreditNoteDetail> details)
        {
            if (details == null || !details.Any())
                return;

            var itemStoreIds = details
                .Select(x => x.ItemStoreId)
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
                var itemStoreMap = itemStoreMaps.FirstOrDefault(x => x.Id == dt.ItemStoreId);
                if (itemStoreMap == null)
                {
                    throw new NotFoundException(
                        $"Item Store Map ID {dt.ItemStoreId} not found."
                    );
                }

                if (!costs.TryGetValue(itemStoreMap.ItemId, out var currentCost))
                {
                    throw new ValidationException(
                        $"Current cost not found for ItemId {itemStoreMap.ItemId}"
                    );
                }
                var BatchNumber = _context.InventoryStockBalances
              .Include(x => x.Batch)
              .FirstOrDefault(x => x.Batch != null && x.Batch.BatchNo == dt.BatchNumber)?.Batch?.BatchNo;

                try { 
                await _context.Database.ExecuteSqlRawAsync(
                    @"SELECT public.fn_inventory_in(
                    @p_transaction_date,
                    @p_store_id,
                    @p_item_id,
                    @p_qty,
                    @p_unit_cost,
                    @p_reference_type,
                    @p_reference_id,
                    @p_line_reference_id,
                    @p_batch_no,
                    @p_expiry_date,
                    @p_affect_avg_cost
                );",
                    new NpgsqlParameter("p_transaction_date", transactionDate),
                    // store id should come from store not itemStoreMap id
                    new NpgsqlParameter("p_store_id", itemStoreMap.StoreId),
                    new NpgsqlParameter("p_item_id", itemStoreMap.ItemId),
                    new NpgsqlParameter("p_qty", dt.Qty),
                    new NpgsqlParameter("p_unit_cost", currentCost),
                    new NpgsqlParameter("p_reference_type", "SALES_CREDIT_NOTE"),
                    new NpgsqlParameter("p_reference_id", dt.SoInvoiceCnId),
                    new NpgsqlParameter("p_line_reference_id", dt.Id),
                    new NpgsqlParameter("p_batch_no", NpgsqlTypes.NpgsqlDbType.Varchar)
                    {
                        Value = BatchNumber ?? (object)DBNull.Value
                    },
                    new NpgsqlParameter("p_expiry_date", NpgsqlTypes.NpgsqlDbType.Date)
                    {
                        Value = dt.ExpiryDate ?? (object)DBNull.Value
                    },
                    new NpgsqlParameter("p_affect_avg_cost", true)
                );
                }
                catch (PostgresException ex)
                {
                    var errorMessage = ex.MessageText;
                    throw new ValidationException($"Inventory error: {errorMessage}");
                }
            }
        }



        public async Task<SaleCreditNoteReadDto> RejectStatusAsync(
            int id,
            SaleCreditNoteStatusUpdate dto)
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
                var payload = await _context.SoInvoiceCreditNoteHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);
        
                if (payload == null)
                    throw new KeyNotFoundException($"Sales Credit Note with ID {id} not found");
        
                if (payload.Status != "SUBMITTED")
                {
                    throw new ValidationException(
                        $"Sale Credit Note {payload.Id} has already been processed or has not been submitted yet.");
                }
        
                payload.Status = "REJECTED";
        
                // Call workflow reject function
                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_reject(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "SALE_CREDIT_NOTE"));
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
                    entityType: "SO_CREDIT_NOTE",
                    entityId: payload.Id,
                    status: "REJECTED",
                    action: "REJECT",
                    remark: $"Sales Credit Note {payload.Id} has been rejected by {userMaster.Username}" +
                            (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                );
        
                await _context.SaveChangesAsync();
        
                // Clear cache
                await _cacheService.DeleteByPrefixAsync("sales_credit_note:list:*");
            });
        
            return await GetByIdAsync(id);
        }
        
        // public async Task<SaleCreditNoteReadDto> CancelStatusAsync(
        //     int id,
        //     SalesOrderStatusUpdateDto dto)
        // {
        //     var userId = _currentUserService.UserId ?? null;
        //     var userMaster = await _context.UserMasters
        //         .Where(u => u.EmployeeId == userId)
        //         .Select(u => new { u.Id, u.EmployeeId, u.Username })
        //         .FirstOrDefaultAsync();
        //
        //     if (userMaster == null)
        //     {
        //         throw new ValidationException($"Employee {userId} not found.");
        //     }
        //
        //     await ExecuteInTransactionAsync(async () =>
        //     {
        //         var payload = await _context.SalesOrderHeaders
        //             .FirstOrDefaultAsync(x => x.Id == id);
        //
        //         if (payload == null)
        //             throw new KeyNotFoundException($"Sales Order with ID {id} not found");
        //
        //         // Can only cancel DRAFT or APPROVED orders
        //         if (payload.Status != "DRAFT" && payload.Status != "INCOMPLETE")
        //         {
        //             throw new ValidationException(
        //                 $"Sales Order {payload.SaleOrderNumber} cannot be cancelled. Current status: {payload.Status}");
        //         }
        //
        //         var HasDeliveryOrder = await _context.DeliveryOrderHeaders
        //             .AnyAsync(d => d.SaleOrderId == id && d.Status == "PENDING" || d.Status =="UPDATED");
        //
        //         if (HasDeliveryOrder)
        //         {
        //             throw new ValidationException(
        //                 $"Cannot cancel Sale Order. There is an existing Delivery Order for Sale Order Number {payload.SaleOrderNumber}."
        //             );
        //         }
        //         payload.Status = "CANCELLED";
        //
        //         // await WorkflowHistoryHelper.AddAsync(
        //         //     _context,
        //         //     _httpContextAccessor,
        //         //     entityType: "SALE_ORDER",
        //         //     entityId: payload.Id,
        //         //     status: "CANCELLED",
        //         //     action: "cancelled",
        //         //     remark: $"Sales Order {payload.SaleOrderNumber} has been cancelled by {userMaster.Username}" +
        //         //             (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
        //         // );
        //
        //         await _context.SaveChangesAsync();
        //
        //         // Clear cache
        //         await _cacheService.DeleteByPrefixAsync("sales_order:list:*");
        //     });
        //
        //     return await GetByIdAsync(id);
        // }
        
        public async Task<IEnumerable<SelectedInvoiceReadDto>> GetAllInvoiceAsync()
        {
          
            var queryable = _context.SaleOrderInvoiceHeaders
                .Where(so =>
                    so.Status == "UPDATED"
                    
                );
            var resultList = await queryable
                .OrderByDescending(x => x.Id)
                .AsSplitQuery()
                .ToListAsync();

            return _mapper.Map<IEnumerable<SelectedInvoiceReadDto>>(resultList);
        }

        
    }
}