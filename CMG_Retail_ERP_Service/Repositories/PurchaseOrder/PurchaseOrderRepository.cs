
using System.Data;
using System.Linq.Dynamic.Core;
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
using CMG_Retail_ERP_Service.Repositories.PurchaseOrder;
using CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Jobs;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;


namespace CMG_Retail_ERP_Service.Repositories.ItemMaster
{
    public class PurchaseOrderRepository : BaseRepository, IPurchaseOrderRepository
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
        private readonly ITelegramQueueService<RedisTelegramJob> _telegramQueue;
        private readonly IEmailQueueService _emailQueue;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public PurchaseOrderRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
            IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository,
            IRedisCacheService cacheService, IWebHostEnvironment webHostEnvironment,
            IFileLocationRepository fileLocationRepository,
            ICurrentUserService currentUserService, ITelegramQueueService<RedisTelegramJob> telegramQueue,
            IEmailQueueService emailQueue
            )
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
            _telegramQueue = telegramQueue;
            _emailQueue = emailQueue;

        }

        private string CreateCacheKey(
            string? search,
            PaginationFilter pageFilter,
            PurchaseOrderFilterDto filter,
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

            return $"purchase_order:list:{Convert.ToHexString(hashBytes)}";
        }



        public async Task<PagedResponse<IEnumerable<PurchaseOrderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PurchaseOrderFilterDto filter)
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
                        .GetObjectAsync<PagedResponse<IEnumerable<PurchaseOrderReadDto>>>(cacheKey);

                    if (cachedResponse != null)
                        return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.PurchaseOrderHeaders
                    .Include(x => x.Company)
                    .Include(x => x.Store)
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.Currency)
                    .Include(x => x.DeliveryLocation)
                    .Include(x => x.PurchaseTaxRate)
                    .Include(x => x.SubmittedByUser)
                    .Include(x => x.ApprovedByUser)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.PurchaseOrderNo).ToLower().Contains(val) || (x.PurchaseRequestNo).ToLower().Contains(val));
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

                if (filter.SupplierContractId != null)
                {
                    queryable = queryable.Where(x => x.SupplierContractId == filter.SupplierContractId);
                }

                if (filter.SupplierId != null)
                {
                    queryable = queryable.Where(x => x.SupplierId == filter.SupplierId);
                }


                if (filter.PurchaseOrderNo != null)
                {
                    queryable = queryable.Where(x => (x.PurchaseOrderNo).ToLower().Contains(filter.PurchaseOrderNo));

                }


                if (filter.PurchaseRequestNo != null)
                {
                    queryable = queryable.Where(x => (x.PurchaseRequestNo).ToLower().Contains(filter.PurchaseRequestNo));

                }

                if (filter.PoExpiryDate != null)
                {
                    queryable = queryable.Where(x => x.PoExpiryDate == filter.PoExpiryDate);
                }

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.IsRemainingStock != null)
                {
                    if (filter.IsRemainingStock == true)
                    {
                        queryable = queryable.Where(x => x.Status == "FIRST_LEVEL_RECEIVED" || x.Status == "PARTIAL_DELIVERED" || x.Status == "RELEASED");

                    }
                }

                if (filter.ReleasedDateStart.HasValue || filter.ReleasedDateEnd.HasValue)
                {
                    var start = filter.ReleasedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.ReleasedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.ReleasedDate >= start) &&
                        (!end.HasValue || x.ReleasedDate <= end)
                    );
                }

                if (filter.IsPartialDelivered != null)
                {
                    if (filter.IsPartialDelivered == true)
                    {
                        var allowedStatuses = new[]
                        {
                            "RELEASED",
                            "FIRST_LEVEL_RECEIVED",
                            "PARTIAL_DELIVERED"
                        };

                        queryable = queryable.Where(x => allowedStatuses.Contains(x.Status));
                       

                    }
                }

                if (filter.CreatedById != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedById);
                }


                if (filter.IsAwaitingApproval != null)
                {
                    if (filter.IsAwaitingApproval == true)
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
                                wi.ModuleCode == "PURCHASE_ORDER" &&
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
                var result = _mapper.Map<IEnumerable<PurchaseOrderReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<PurchaseOrderReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

                // 5. 🆕 CACHE WRITE: Store the final, complete PagedResponse object in Redis
                // Roles change infrequently, so use a longer TTL (e.g., 30 minutes to 1 hour).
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


        public async Task<PurchaseOrderReadDto> GetByIdAsync(int id)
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
                            wi.ModuleCode == "PURCHASE_ORDER" &&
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

            var readDto = new PurchaseOrderReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "PURCHASE_ORDER"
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

            var entity = await _context.PurchaseOrderHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                  
                    .Include(x => x.Store)
                    .Include(x => x.Company)
                    .Include(x => x.DeliveryLocation)
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.PurchaseTaxRate)
                    .Include(x => x.Currency)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.SubmittedByUser)
                    .Include(x => x.ApprovedByUser)
                    .Include(x => x.PurchaseOrderDetails)
                        .ThenInclude(x => x.ItemStore)
                    .Include(x => x.PurchaseOrderDetails)
                        .ThenInclude(x => x.OrderUom)
                    .Include(x => x.PurchaseOrderDetails)
                        .ThenInclude(x => x.Item)
                            .ThenInclude(x => x.ItemBarcodePrimary)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Purchase Order with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<PurchaseOrderReadDto>(entity);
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




   
        public async Task<PurchaseOrderReadDto> UpdateAsync(int id, PurchaseOrderUpdateDto dto)
        {

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.PurchaseOrderHeaders
                    //.Include(x => x.PurchaseOrderDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Purchase Order with ID {id} not found");

                if (payload.Status != "HELD")
                    throw new ValidationException(
                        $"Purchase Order {payload.PurchaseOrderNo} is already submitted or released and cannot be modified."
                    );

                // 2️⃣ Map HEADER ONLY
                //_mapper.Map(dto, payload);

                if (!dto.PurchaseOrderDetails.Any())
                {
                    throw new KeyNotFoundException($"Purchase Order details not found");

                }

                var payloadDetails = await _context.PurchaseOrderDetails
                    .Where(x => x.PoId == id)
                    .ToListAsync();

                if (!payloadDetails.Any())
                {
                    throw new KeyNotFoundException($"Purchase Order details not found");

                }

                // DTO is the source of truth
                var dtoDetailIds = dto.PurchaseOrderDetails
                    .ToHashSet();

                // ============================
                // UPDATE ONLY
                // ============================

                foreach (var detail in payloadDetails)
                {
                    var dtoDetail = dtoDetailIds.FirstOrDefault(x => x.Id == detail.Id);

                    if(dtoDetail == null)
                    {
                        throw new ValidationException($"Purchase Order details id {detail.Id} not found");

                    }
                    if (dtoDetail != null)
                    {
                        if (dtoDetail.FocQty > 0)
                        {
                            detail.FocQty = dtoDetail.FocQty;
                            detail.LineFocRemainingQty = dtoDetail.FocQty;

                        }

                        if(dtoDetail.OrderQty != detail.OrderQty)
                        {
                            detail.OrderQty = dtoDetail.OrderQty;
                        }
                    }
                   
                }

                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("purchase_order:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<PurchaseOrderReadDto> RequestForApprovalStatusAsync(int id, PurchaseOrderStatusUpdateDto dto)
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
                var payload = await _context.PurchaseOrderHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Purchase Order with ID {id} not found");


                // ✅ VALIDATION HERE
                if (payload.OrderThreshold < 0)
                {
                    throw new ValidationException(
                        $"Purchase Order {payload.PurchaseOrderNo} cannot be submitted because order threshold is below zero."
                    );
                }

                if (payload.Status != "HELD")
                    throw new ValidationException($"Purchase Order {payload.PurchaseOrderNo} has already been submitted or released.");

                payload.Status = "REQUEST_FOR_APPROVAL";

                payload.SubmittedByUserId = dbUserId;

                var dt = DateTime.UtcNow.AddHours(7);
                payload.SubmittedDate = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);


                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "PURCHASE_ORDER",
                    entityId: payload.Id,
                    status: "REQUEST_FOR_APPROVAL",
                    action: "SUBMIT",
                    remark: $"Purchase Order with number {payload.PurchaseOrderNo} has been submitted by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                );

              

                // SAVE ONCE
                await _context.SaveChangesAsync();

                await _context.Database.ExecuteSqlRawAsync(
                     "SELECT fn_workflow_create(@module, @id, @userId, @remark)",
                     new NpgsqlParameter("module", "PURCHASE_ORDER"),
                     new NpgsqlParameter("id", payload.Id),
                     new NpgsqlParameter("userId", dbUserId),
                     new NpgsqlParameter("remark", dto.Remark)
                 );


                // Clear cache
                await _cacheService.DeleteByPrefixAsync("purchase_order:list:*");
            });

            return await GetByIdAsync(id);


        }

        public async Task<PurchaseOrderReadDto> ReleasedStatusAsync(int id, PurchaseOrderStatusUpdateDto dto)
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
                var payload = await _context.PurchaseOrderHeaders
                    .Include(x => x.PurchaseOrderDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Purchase Request with ID {id} not found");

                if (payload.Status != "REQUEST_FOR_APPROVAL")
                {
                    throw new ValidationException(
                        $"Purchase Order {payload.PurchaseRequestNo} has already been approved or has not been submitted yet.");
                }

                // 2️⃣ Call workflow approve
                bool isFinal;
                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_approve(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "PURCHASE_ORDER"));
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
                      entityType: "PURCHASE_ORDER",
                      entityId: payload.Id,
                      status: "RELEASED",
                      action: "APPROVE",
                      remark: $"Purchase Order with number {payload.PurchaseOrderNo} has been approved by {userMaster.Username} (step approval){(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                  );

                    await _context.SaveChangesAsync();

                }

                if (isFinal)
                {
                    payload.Status = "RELEASED";

                    var dt = DateTime.UtcNow.AddHours(7);
                    payload.ReleasedDate = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);
                    payload.ApprovedByUserId = dbUserId;

                    await WorkflowHistoryHelper.AddAsync(
                        _context,
                        _httpContextAccessor,
                        entityType: "PURCHASE_ORDER",
                        entityId: payload.Id,
                        status: "RELEASED",
                        action: "APPROVE",
                        remark: $"Purchase Order with number {payload.PurchaseOrderNo} has been approved by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                    );


                    /////////////////////STOCK ON ORDER////////////

                    var itemIds = payload.PurchaseOrderDetails
                          .Select(x => x.ItemId)
                          .ToList();

                    var itemCosts = await InventoryHelper.GetUnitCostAsync(_context, itemIds);

                    foreach (var detail in payload.PurchaseOrderDetails)
                    {
                        if (!itemCosts.TryGetValue(detail.ItemId, out var currentCost))
                        {
                            throw new ValidationException(
                                $"Current cost not found for ItemId {detail.ItemId}"
                            );
                        }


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

                            new NpgsqlParameter("p_transaction_date", payload.ReleasedDate),
                            new NpgsqlParameter("p_company_id", payload.CompanyId),
                            new NpgsqlParameter("p_store_id", payload.StoreId),
                            new NpgsqlParameter("p_item_id", detail.ItemId),
                            new NpgsqlParameter("p_qty", detail.TotalOrder),
                            new NpgsqlParameter("p_unit_cost", currentCost),
                            new NpgsqlParameter("p_transaction_type", "IN"),
                            new NpgsqlParameter("p_reference_type", "PURCHASE_ORDER"),
                            new NpgsqlParameter("p_reference_id", payload.Id),
                            new NpgsqlParameter("p_line_reference_id", detail.Id),
                            new NpgsqlParameter("p_batch_id", DBNull.Value),
                            new NpgsqlParameter("p_batch_no", DBNull.Value),
                            new NpgsqlParameter("p_expiry_date", DBNull.Value),
                            new NpgsqlParameter("p_stock_type", "QTY_ON_ORDER")
                        );


                    }





                    /////////////SEND SUPPLIER NOTIFY METHOD//////////////

                    var supplier = await _context.SupplierMasters
                        .Include(x => x.Currency)
                        .FirstOrDefaultAsync(x => x.Id == payload.SupplierId);
                    var company = await _context.CompanyMasters.FirstOrDefaultAsync(x => x.Id == payload.CompanyId);

                    if (supplier.PoSendMethod == "TELEGRAM")
                    {
                        if (!string.IsNullOrWhiteSpace(supplier.TelegramPhoneNumber))
                        {
                            var message = $@"
                                Dear {supplier.SupplierNameEn},

                                Please find our Purchase Order details:

                                PO No: {payload.PurchaseOrderNo}
                                PR No: {payload.PurchaseRequestNo}
                                Release Date: {payload.ReleasedDate:dd/MM/yyyy}
                                Total Amount: {supplier.Currency.CurrencyCode} {payload.GrandTotal:N2}

                                Kindly confirm receipt of this PO.

                                Thank you for your cooperation.

                                Best regards,
                                {company.CompanyNameEn}
                                ";

                            await _telegramQueue.EnqueueAsync(new RedisTelegramJob
                            {
                                PhoneNumber = supplier.TelegramPhoneNumber,
                                Message = message.Trim()
                            });
                        }
                    }

                    if (supplier.PoSendMethod == "EMAIL")
                    {
                        if (!string.IsNullOrWhiteSpace(supplier.NotificationEmail))
                        {
                            var subject = $"PO Released - {payload.PurchaseOrderNo}";

                            var bodyHtml = $@"
                                <div style='font-family: Arial, sans-serif; font-size:14px;'>
                                    <p>Dear {supplier.SupplierNameEn},</p>

                                    <p>Please find below our Purchase Order details:</p>

                                    <table style='border-collapse: collapse;'>
                                        <tr>
                                            <td><strong>PO No:</strong></td>
                                            <td>{payload.PurchaseOrderNo}</td>
                                        </tr>
                                        <tr>
                                            <td><strong>PR No:</strong></td>
                                            <td>{payload.PurchaseRequestNo}</td>
                                        </tr>
                                        <tr>
                                            <td><strong>Release Date:</strong></td>
                                            <td>{payload.ReleasedDate:dd/MM/yyyy}</td>
                                        </tr>
                                        <tr>
                                            <td><strong>Total Amount:</strong></td>
                                            <td>{supplier.Currency.CurrencyCode} {payload.GrandTotal:N2}</td>
                                        </tr>
                                    </table>

                                    <p>Kindly confirm receipt of this PO.</p>

                                    <p>
                                        Thank you for your cooperation.<br/>
                                        <br/>
                                        Best regards,<br/>
                                        {company.CompanyNameEn}
                                    </p>
                                </div>";

                            await _emailQueue.EnqueueAsync(new RedisEmailJob
                            {
                                To = supplier.NotificationEmail,
                                Subject = subject,
                                BodyHtml = bodyHtml,
                            });
                        }
                    }




                    // SAVE ONCE
                    await _context.SaveChangesAsync();

                }
             

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("purchase_order:list:*");
            });

            return await GetByIdAsync(id);


        }
       

        public async Task<PurchaseOrderReadDto> RejectStatusAsync(int id, PurchaseOrderStatusUpdateDto dto)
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
                var payload = await _context.PurchaseOrderHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Purchase Order with ID {id} not found");

                if (payload.Status != "REQUEST_FOR_APPROVAL")
                {
                    throw new ValidationException(
                        $"Purchase Order {payload.PurchaseRequestNo} has already been approved or has not been submitted yet.");
                }

                payload.Status = "REJECTED";
                var dt = DateTime.UtcNow.AddHours(7);
                payload.ReleasedDate = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);

                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_reject(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "PURCHASE_ORDER"));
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
                    entityType: "PURCHASE_ORDER",
                    entityId: payload.Id,
                    status: "REJECTED",
                    action: "REJECT",
                    remark: $"Purchase Order with number {payload.PurchaseOrderNo} has been rejected by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("purchase_order:list:*");
            });

            return await GetByIdAsync(id);


        }

    }
}

