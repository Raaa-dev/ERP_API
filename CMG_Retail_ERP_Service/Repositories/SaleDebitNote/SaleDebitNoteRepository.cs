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
using CMG_Retail_ERP_Service.Repositories.SaleDebitNote.Dto;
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
using SelectedInvoiceReadDto = CMG_Retail_ERP_Service.Repositories.SaleDebitNote.Dto.SelectedInvoiceReadDto;

namespace CMG_Retail_ERP_Service.Repositories.SaleDebitNote
{
    public class SaleDebitNoteRepository : BaseRepository, ISaleDebitNoteRepository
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

        public SaleDebitNoteRepository(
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
            SaleDebitNoteFilterDto filter,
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

            return $"{prefix}:list:{Convert.ToHexString(hashBytes)}";
        }

        public async Task<PagedResponse<IEnumerable<SaleDebitNoteReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            SaleDebitNoteFilterDto filter)
        {
            var userId = (_currentUserService.UserId ?? "anonymous").ToString();
            string cacheKey = CreateCacheKey("sales_debit_note", search, pageFilter, filter, userId);

            try
            {
                bool skipCache = filter.Status == "SUBMITTED";

                if (!skipCache)
                {
                    var cachedResponse = await _cacheService
                        .GetObjectAsync<PagedResponse<IEnumerable<SaleDebitNoteReadDto>>>(cacheKey);

                    if (cachedResponse != null)
                        return cachedResponse;
                }

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.SoInvoiceDebitNoteHeaders
                    .Include(x => x.SoInvoiceDebitNoteDetails)
                    .Include(x => x.Company)
                    .Include(x => x.Store)
                    .Include(x => x.Customer)
                    .ThenInclude(x => x.Currency)
                    .Include(x => x.Customer)
                    .ThenInclude(x => x.CreditTerm)
                    .Include(x => x.SalePersonUser)
                    .Include(x => x.SoInvoiceCreditNote)
                    .Include(x=>x.CreatedBy)

                    .AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x =>
                        (x.CreditNoteNumber != null && x.CreditNoteNumber.ToLower().Contains(val)) ||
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

                if (filter.Status != null)
                    queryable = queryable.Where(x => x.Status == filter.Status);

                if (filter.TransactionDateFrom != null)
                    queryable = queryable.Where(x => x.TransactionDate >= filter.TransactionDateFrom);

                if (filter.TransactionDateTo != null)
                    queryable = queryable.Where(x => x.TransactionDate <= filter.TransactionDateTo);

                if (filter.CreatedById != null)
                    queryable = queryable.Where(x => x.CreatedById == filter.CreatedById);

                if (filter.IsAwaitingApproval == true)
                {
                    var userMaster = await _context.UserMasters
                        .Where(u => u.EmployeeId == userId)
                        .Select(u => new { u.Id, u.EmployeeId, u.Username })
                        .FirstOrDefaultAsync();

                    if (userMaster == null)
                        throw new ValidationException($"Employee {userId} not found.");

                    int dbUserId = userMaster.Id;

                    var userRoleIds = _context.UserMasters
                        .Where(u => u.Id == dbUserId)
                        .SelectMany(u => u.Roles)
                        .Select(r => r.Id);
                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery()
                    .ToListAsync();

                var result = _mapper.Map<IEnumerable<SaleDebitNoteReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<SaleDebitNoteReadDto>(
                    result,
                    pageFilter,
                    totalRecord,
                    _uriRepository,
                    route ?? "");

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

        public async Task<SaleDebitNoteReadDto> GetByIdAsync(int id)
        {
            var entity = await _context.SoInvoiceDebitNoteHeaders
                 .AsNoTracking()
                 .AsSplitQuery()
             .Include(x => x.SoInvoiceDebitNoteDetails)
             .ThenInclude(x=>x.ItemStore.SaleOrderDetails)
             .ThenInclude(x => x.RetailTax)
            .Include(x => x.SoInvoiceDebitNoteDetails)
                .ThenInclude(d => d.ItemStore.Item.WholesalePrice)  // Chain all detail-related here
            .Include(x => x.SoInvoiceDebitNoteDetails)
                .ThenInclude(d => d.ItemStore.Item.Uom)
            .Include(x => x.Store)
            .Include(x => x.Customer)
                .ThenInclude(c => c.Currency)
            .Include(x => x.Customer)
                .ThenInclude(c => c.CreditTerm)
            .Include(x => x.SoInvoiceCreditNote)
            .Include(x=>x.Company)
            .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
                throw new NotFoundException($"Sales Debit Note with ID {id} not found.");

            try
            {
                var readDto = _mapper.Map<SaleDebitNoteReadDto>(entity);
    
                return readDto;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<SaleDebitNoteReadDto> CreateAsync(SaleDebitNoteCreateDto dto)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
                throw new ValidationException($"Employee {userId} not found.");





            int dbUserId = userMaster.Id;

            var payload = _mapper.Map<SoInvoiceDebitNoteHeader>(dto);
            payload.SoInvoiceDebitNoteDetails?.Clear();
            payload.CreatedById = userMaster.Id;

            await ExecuteInTransactionAsync(async () =>
            {
                if (dto == null || !dto.SoInvoiceDebitNoteDetails.Any())
                    throw new ValidationException("Sales Debit Note must have at least one detail line.");

                 payload.Status = "DRAFT";
                _context.SoInvoiceDebitNoteHeaders.Add(payload);

                if (dto.SoInvoiceDebitNoteDetails != null && dto.SoInvoiceDebitNoteDetails.Any())
                {
                    var requestedItemStoreIds = dto.SoInvoiceDebitNoteDetails
                        .Select(x => x.ItemStoreId)
                        .Distinct()
                        .ToList();

                    var itemStores = await _context.ItemStoreMaps
                        .Where(x => requestedItemStoreIds.Contains(x.Id))
                        .ToListAsync();

                    if (!itemStores.Any())
                        throw new NotFoundException("Item store mapping not found.");

                    var itemIds = itemStores.Select(x => x.ItemId).Distinct().ToList();

                    var itemMasters = await _context.ItemMasters
                        .Where(x => itemIds.Contains(x.Id))
                        .ToListAsync();

                    if (!itemMasters.Any())
                        throw new NotFoundException("Item master not found.");

                    foreach (var dtoDetail in dto.SoInvoiceDebitNoteDetails)
                    {


                        var CNDetail = await _context.SoInvoiceCreditNoteDetails
                            .FirstOrDefaultAsync(x => x.Id == dtoDetail.SoInvoiceCreditNoteDetailId);


                        if (CNDetail != null && dtoDetail.Qty > CNDetail.Qty)
                        {
                            throw new ValidationException($"Qty {dtoDetail.Qty} exceeds credit Note Qty {CNDetail.Qty}");
                        }
                           


                        var itemStore = itemStores.FirstOrDefault(x => x.Id == dtoDetail.ItemStoreId);

                        if (itemStore == null)
                            throw new ValidationException($"Item Store ID {dtoDetail.ItemStoreId} not found.");

                        if (itemStore.StoreId != dto.StoreId)
                        {
                            var itemMaster = itemMasters.FirstOrDefault(x => x.Id == itemStore.ItemId);
                            throw new ValidationException(
                                $"Item {itemMaster?.ItemDescriptionEn ?? "unknown"} does not belong to the selected store.");
                        }

                        var detail = new SoInvoiceDebitNoteDetail()
                        {
                            ItemStoreId = itemStore.Id,
                            Qty = dtoDetail.Qty,
                            BatchNumber = dtoDetail.BatchNumber,
                            ExpiryDate = dtoDetail.ExpiryDate,
                            SoInvoiceCreditNoteDetailId = dtoDetail.SoInvoiceCreditNoteDetailId

                        };

                        payload.SoInvoiceDebitNoteDetails.Add(detail);
                    }
                }

                await _context.SaveChangesAsync();
                await _cacheService.DeleteByPrefixAsync("sales_debit_note:list:*");
            });

            return await GetByIdAsync(payload.Id);
        }

        public async Task<SaleDebitNoteReadDto> UpdateAsync(int id, SaleDebitNoteUpdateDto dto)
        {
            try
            { 
                await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.SoInvoiceDebitNoteHeaders
                    .Include(x => x.SoInvoiceDebitNoteDetails)  // Load navigation

                    .FirstOrDefaultAsync(x => x.Id == id);

                var payloadDetails = payload.SoInvoiceDebitNoteDetails.ToList();
                var dtoDetails = dto.SoInvoiceDebitNoteDetails.ToList();

                // Map DTO by Id for quick lookup
                var dtoById = dtoDetails
                    .Where(d => d.Id != 0)
                    .ToDictionary(d => d.Id);

                // 1) Update existing details (in payload)
                foreach (var dbDetail in payloadDetails)
                {
                    var MathDetail = dtoDetails.First(x => x.Id == dbDetail.Id);

                         var CNDetail = await _context.SoInvoiceCreditNoteDetails
                        .FirstOrDefaultAsync(x => x.Id == dbDetail.SoInvoiceCreditNoteDetailId);


                    if (CNDetail != null && MathDetail.Qty > CNDetail.Qty)
                    {
                        throw new ValidationException($"item Code -{MathDetail.ItemCode} Debit Qty {MathDetail.Qty} exceeds credit Note Qty {CNDetail.Qty}");
                    }
                    


                    if (dtoById.TryGetValue(dbDetail.Id, out var dtoDetail))
                    {
                
                        dbDetail.Qty = dtoDetail.Qty;
                        dbDetail.IsDeleted = dtoDetail.Qty == 0;   
                    }
                    else
                    {
    
                        dbDetail.Qty = 0;
                        dbDetail.IsDeleted = true;
                    }
                }

                _mapper.Map(dto, payload);  // Map header changes last
               
                    await _context.SaveChangesAsync();
                    await _cacheService.DeleteByPrefixAsync("sales_debit_note:list:*");
                
           
            });
            }
            catch(Exception ex)
            {
                throw new ValidationException($"Update failed: {ex.Message}");
            }

            // Return updated DTO (reload or map fresh)
            return await GetByIdAsync(id);
        }

        public async Task<SaleDebitNoteReadDto> RequestForApprovalStatusAsync(
            int id,
            SaleDebitNoteStatusUpdate dto)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
                throw new ValidationException($"Employee {userId} not found.");

            int dbUserId = userMaster.Id;

            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.SoInvoiceDebitNoteHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Sales Debit Note with ID {id} not found");

                if (payload.Status != "DRAFT")
                    throw new ValidationException(
                        $"Sales Debit Note {payload.Id} has already been submitted or completed.");

                payload.Status = "SUBMITTED";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "SO_DEBIT_NOTE",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "SUBMIT",
                    remark: $"Sales Debit Note {payload.Id} has been submitted by {userMaster.Username}" +
                            (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                );

                await _context.SaveChangesAsync();

                await _context.Database.ExecuteSqlRawAsync(
                    "SELECT fn_workflow_create(@module, @id, @userId, @remark)",
                    new NpgsqlParameter("module", "SO_DEBIT_NOTE"),
                    new NpgsqlParameter("id", payload.Id),
                    new NpgsqlParameter("userId", dbUserId),
                    new NpgsqlParameter("remark", dto.Remark ?? "")
                );

                await _cacheService.DeleteByPrefixAsync("sales_debit_note:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<SaleDebitNoteReadDto> ApproveStatusAsync(
            int id,
            SaleDebitNoteStatusUpdate dto)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
                throw new ValidationException($"Employee {userId} not found.");

            int dbUserId = userMaster.Id;

            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.SoInvoiceDebitNoteHeaders
                    .Include(x=>x.SoInvoiceDebitNoteDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);
            

                if (payload == null)
                    throw new KeyNotFoundException($"Sales Debit Note with ID {id} not found");
                payload.Status = "UPDATED";
                if (payload.Status != "UPDATED")
                    throw new ValidationException(
                        $"Sales Debit Note {payload.Id} has already been approved or has not been submitted yet.");

                bool isFinal;
                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_approve(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "SO_DEBIT_NOTE"));
                    command.Parameters.Add(new NpgsqlParameter("id", id));
                    command.Parameters.Add(new NpgsqlParameter("userId", dbUserId));
                    command.Parameters.Add(new NpgsqlParameter("remark", dto.Remark ?? ""));

                    if (command.Connection.State != ConnectionState.Open)
                        await command.Connection.OpenAsync();

                    isFinal = (bool)await command.ExecuteScalarAsync();
                }

                if (!isFinal)
                {
                    await WorkflowHistoryHelper.AddAsync(
                        _context,
                        _httpContextAccessor,
                        entityType: "SO_DEBIT_NOTE",
                        entityId: payload.Id,
                        status: "UPDATED",
                        action: "APPROVE",
                        remark: $"Sales Debit Note {payload.Id} has been approved by {userMaster.Username} (step approval)" +
                                (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                    );

                    await _context.SaveChangesAsync();
                }

                if (isFinal)
                {
                    // payload.Status = "UPDATED";

                    await WorkflowHistoryHelper.AddAsync(
                        _context,
                        _httpContextAccessor,
                        entityType: "SO_DEBIT_NOTE",
                        entityId: payload.Id,
                        status: "UPDATED",
                        action: "APPROVE",
                        remark: $"Sales Debit Note {payload.Id} has been approved by {userMaster.Username}" +
                                (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                    );

                    await _context.SaveChangesAsync();
                }
                // Process stock out for the debit note
                await BeginProcessStockOutForDebitNote(payload.SoInvoiceDebitNoteDetails);

                await _cacheService.DeleteByPrefixAsync("sales_debit_note:list:*");
            });

            return await GetByIdAsync(id);
        }


        private async Task BeginProcessStockOutForDebitNote(IEnumerable<SoInvoiceDebitNoteDetail> details)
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
                int? GetBatchId = (int?)_context.InventoryStockBalances.Include(x => x.Batch).FirstOrDefault(x => x.Batch != null
                && x.Batch.BatchNo == dt.BatchNumber)?.BatchId ?? null;

                try
                {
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
                       new NpgsqlParameter("p_reference_type", "SALE_DEBIT_NOTE"),
                       new NpgsqlParameter("p_reference_id", dt.SoInvoiceDebitNoteId),
                       new NpgsqlParameter("p_batch_id", (object?)GetBatchId ?? DBNull.Value),   // or actual batch id
                       new NpgsqlParameter("p_affect_avg_cost", true)
                   );

                }
                catch (PostgresException ex)
                {
                    // message raised inside PostgreSQL function
                    var errorMessage = ex.MessageText;

                    throw new ValidationException($"Inventory error: {errorMessage}");
                }
            }
        }



        public async Task<SaleDebitNoteReadDto> RejectStatusAsync(
            int id,
            SaleDebitNoteStatusUpdate dto)
        {
            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
                throw new ValidationException($"Employee {userId} not found.");

            int dbUserId = userMaster.Id;

            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.SoInvoiceDebitNoteHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Sales Debit Note with ID {id} not found");

                if (payload.Status != "SUBMITTED")
                    throw new ValidationException(
                        $"Sales Debit Note {payload.Id} has already been processed or has not been submitted yet.");

                payload.Status = "REJECTED";

                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_reject(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "SO_DEBIT_NOTE"));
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
                    entityType: "SO_DEBIT_NOTE",
                    entityId: payload.Id,
                    status: "REJECTED",
                    action: "REJECT",
                    remark: $"Sales Debit Note {payload.Id} has been rejected by {userMaster.Username}" +
                            (string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". Remark: {dto.Remark}")
                );

                await _context.SaveChangesAsync();
                await _cacheService.DeleteByPrefixAsync("sales_debit_note:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<IEnumerable<SelectedInvoiceReadDto>> GetAllInvoiceAsync()
        {
            var queryable = _context.SaleOrderInvoiceHeaders
                .Where(so => so.Status == "UPDATED");

            var resultList = await queryable
                .OrderByDescending(x => x.Id)
                .AsSplitQuery()
                .ToListAsync();

            return _mapper.Map<IEnumerable<SelectedInvoiceReadDto>>(resultList);
        }
        
        
          public async Task<SaleCreditNoteReadDto> GetCreditNoteAsync(string CNNumber)
        {
            // Get sales order entity with all related data
            var entity = await _context.SoInvoiceCreditNoteHeaders
                .AsNoTracking()
                .AsSplitQuery()
                .Include(s => s.SoInvoiceCreditNoteDetails)
                .ThenInclude(x=>x.ItemStore.Item)
                .Include(s => s.Customer)

                .Include(s => s.SoInvoiceCreditNoteDetails)
                .ThenInclude(x=>x.ItemStore.Item.Uom)
                
                .Include(s => s.SoInvoiceCreditNoteDetails)
                .ThenInclude(x=>x.ItemStore.Item.WholesalePrice.TaxRate)
                // 1. Include Delivery Order and its Store
                .Include(x => x.OriginalInvoice.DeliveryOrder)
                .ThenInclude(d => d.Store)
                .Include(x => x.OriginalInvoice.DeliveryOrder)
                .ThenInclude(d => d.Company)
                .Include(x => x.OriginalInvoice.DeliveryOrder)
                .ThenInclude(d => d.SalePersonUser)

              
                // 2. Include DO Details -> SO Detail -> Item Data
                .Include(x => x.OriginalInvoice.DeliveryOrder)
                .ThenInclude(d => d.DeliveryOrderDetails)
                .ThenInclude(dod => dod.SoDetail)
                .ThenInclude(so => so.ItemStore)
                .ThenInclude(istore => istore.Item)
                .ThenInclude(item => item.Uom)
                
                
               .Include(x => x.OriginalInvoice.DeliveryOrder)
                .ThenInclude(d => d.DeliveryOrderDetails)
                .ThenInclude(dod => dod.SoDetail)    
                .ThenInclude(x=>x.RetailTax)
                
                // 3. Include DO Details -> SO Detail -> Retail Tax
                .Include(x => x.OriginalInvoice.DeliveryOrder)
                .ThenInclude(d => d.SaleOrder)
                .ThenInclude(dod => dod.SaleOrderDetails)
                .ThenInclude(dostore => dostore.ItemStore)
                .ThenInclude(doditem => doditem.Item)
                .ThenInclude(x=>x.Uom)

                   .Include(x => x.OriginalInvoice.DeliveryOrder)
                .ThenInclude(d => d.SaleOrder)
                .ThenInclude(dod => dod.SaleOrderDetails)
                .ThenInclude(dostore => dostore.ItemStore)
                .ThenInclude(doditem => doditem.Item)
                .ThenInclude(x => x.WholesalePrice)

                .Include(x => x.OriginalInvoice.DeliveryOrder)
                .ThenInclude(d => d.SaleOrder)
                .ThenInclude(dod => dod.SaleOrderDetails)
                .ThenInclude(x=>x.RetailTax)
                .FirstOrDefaultAsync(c=>c.CreditNoteNumber == CNNumber);

            if (entity == null)
            {
                throw new NotFoundException($"Sales Credit Note with {CNNumber} not found.");
            }
            

            try
            {
                var CreatedBy = _context.UserMasters
                    .FirstOrDefault(u => entity.CreatedByUserId == u.Id);
                
                var UpdatedBy = _context.UserMasters
                    .FirstOrDefault(u => entity.UpdatedByUserId == u.Id);
                
                var company = _context.CompanyMasters
                    .FirstOrDefault(u => entity.CompanyId == u.Id);
                
                var Store = _context.StoreMasters
                    .FirstOrDefault(u => entity.StoreId == u.Id);
                
  
                var readDto = _mapper.Map<SaleCreditNoteReadDto>(entity);

                readDto.CreatedByUserName = CreatedBy?.Username;
                readDto.UpdatedByUserName = UpdatedBy?.Username;
                readDto.StoreName = Store.StoreNameEn;
                //
                // var DoDetailQuery = _context.DeliveryOrderDetails.Where(x=>x.DeliveryOrderId == readDto.DeliveryOrderId);
                //
                //var doDetails = entity?.OriginalInvoice?.DeliveryOrder?.DeliveryOrderDetails;

                //if (doDetails != null && readDto.SoInvoiceCreditNoteDetails != null)
                //{
                //    foreach (var detailDto in readDto.SoInvoiceCreditNoteDetails)
                //    {
                //        foreach (var doDetail in doDetails)
                //        {
                //            // If you need nested data:
                //            detailDto.UnitPriceExclTax = (decimal)doDetail.SoDetail.UnitPriceExclTax;
                //            detailDto.UnitPriceIncTax = doDetail.SoDetail.UnitPriceIncTax;
                //            detailDto.RetailTaxCode = doDetail.SoDetail.RetailTax.TaxCode;
                //            detailDto.UomDescription = doDetail.SoDetail.ItemStore.Item.Uom.UomDescription;
                //            detailDto.ExpiryDate =  doDetail.SoDetail.ExpiryDate;
                //            detailDto.UnitCost = doDetail.SoDetail.UnitCost;
                //            detailDto.Margin = doDetail.SoDetail.Margin;
                //            detailDto.TaxAmount = detailDto.TaxAmount;
                //            detailDto.TotalAmount = detailDto.TotalAmount;
                //        }
                            
                //    }
                //}
                
                
                return readDto;
            }
            catch (Exception e)
            {
                throw;
            }
        }
    }
}