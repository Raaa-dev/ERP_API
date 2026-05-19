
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
using CMG_Retail_ERP_Service.Helpers.ExcelHelper.cs;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto;
using CMG_Retail_ERP_Service.Repositories.LandingCostAllocation.Dto;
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
using static CMG_Retail_ERP_Service.Repositories.LandingCostAllocation.Report.Dto.LandingCostAllocationReportDto;


namespace CMG_Retail_ERP_Service.Repositories.LandingCostAllocation
{
    public class LandingCostAllocationRepository : BaseRepository, ILandingCostAllocationRepository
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
        private readonly IExcelHelper _excelHelper;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public LandingCostAllocationRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
            IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository,
            IRedisCacheService cacheService, IWebHostEnvironment webHostEnvironment,
            IFileLocationRepository fileLocationRepository,
            ICurrentUserService currentUserService,
            IExcelHelper excelHelper)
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
            _excelHelper = excelHelper;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, LandingCostAllocationFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"landing_cost_allocation:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "landing_cost_allocation:list:" + Convert.ToHexString(hashBytes);
            }
        }


        public async Task<PagedResponse<IEnumerable<LandingCostAllocationReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, LandingCostAllocationFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<LandingCostAllocationReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.LandingCostAllocationHeaders
                    .Include(x => x.Company)
                    .Include(x => x.Store)
                    .Include(x => x.Gr)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.ApprovedByUser)
                    .AsQueryable();

                // --- Original Filtering Logic ---


                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }

                if (filter.StoreId != null)
                {
                    queryable = queryable.Where(x => x.StoreId == filter.StoreId);
                }

                if (filter.GrId != null)
                {
                    queryable = queryable.Where(x => x.GrId == filter.GrId);
                }

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.SupplierId != null)
                {

                    queryable = queryable.Where(x =>
                        x.Gr != null &&
                        x.Gr.SupplierId == filter.SupplierId
                    );
                }

                if (filter.SupplierContractId != null)
                {

                    queryable = queryable.Where(x =>
                        x.Gr != null &&
                        x.Gr.SupplierContractId == filter.SupplierContractId
                    );
                }

                if (!string.IsNullOrEmpty(filter.DocumentNo))
                {
                    var val = filter.DocumentNo.ToLower();
                    queryable = queryable.Where(x => (x.DocumentNo).ToLower().Contains(val));
                }

                if (!string.IsNullOrWhiteSpace(filter.ReceivingNo))
                {
                    var grNumber = filter.ReceivingNo.ToLower();

                    queryable = queryable.Where(x =>
                        x.Gr != null &&
                        x.Gr.GrNumber.ToLower().Contains(grNumber)
                    );
                }



                if (filter.ApprovedDateStart.HasValue || filter.ApprovedDateEnd.HasValue)
                {
                    var start = filter.ApprovedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.ApprovedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.ApprovedDate >= start) &&
                        (!end.HasValue || x.ApprovedDate <= end)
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
                    if (filter.IsAwaitingApproval == true)
                    {
                        queryable = queryable.Where(x => x.Status == "PENDING");

                    }

                }


                        var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<LandingCostAllocationReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<LandingCostAllocationReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<LandingCostAllocationReadDto> GetByIdAsync(int id)
        {
            var readDto = new LandingCostAllocationReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "LANDING_COST_ALLOCATION"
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

            var entity = await _context.LandingCostAllocationHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.Store)
                    .Include(x => x.Gr)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.LandingCostAllocationDetails)
                        .ThenInclude(x => x.SupplierContract)
                    .Include(x => x.LandingCostAllocationDetails)
                        .ThenInclude(x => x.Supplier)
                    .Include(x => x.LandingCostAllocationDetails)
                        .ThenInclude(x => x.LandingCostFactor)

                //    .ThenInclude(x => x.Supplier)
                //.Include(x => x.LandingCostAllocationDetails)
                //    .ThenInclude(x => x.LandingCostFactor)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Landing Cost Allocation with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<LandingCostAllocationReadDto>(entity);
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
        private async Task ValidateCreateDto(LandingCostAllocationWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");


            var gr = await _context.GoodReceivingHeaders.FirstOrDefaultAsync(x => x.Id == dto.GrId);

            if (gr == null)
                throw new NotFoundException($"Good Receiving with ID {dto.GrId} not found.");

            if (gr.Status != "PENDING_LCF")
            {
                throw new ValidationException(
                    $"Good Receiving {gr.GrNumber} cannot be received. Status: {gr.Status}."
                );

            }



            var requestedSupplierContractIds = dto.LandingCostAllocationDetails
                .Select(x => x.SupplierContractId)
                .Distinct()
                .ToList();

            var requestedLandingCostFactorIds = dto.LandingCostAllocationDetails
               .Select(x => x.LandingCostFactorId)
               .Distinct()
               .ToList();

            var supplierContracts = await _context.SupplierContractMasters.Where(x => requestedSupplierContractIds.Contains(x.Id))
                .ToListAsync();

            var landingCostFactors = await _context.LandingCostFactors.Where(x => requestedLandingCostFactorIds.Contains(x.Id))
                .ToListAsync();



            // ==========================
            // DETAIL VALIDATION
            // ==========================


            if (dto.LandingCostAllocationDetails != null && dto.LandingCostAllocationDetails.Any())
            {
                foreach (var lcad in dto.LandingCostAllocationDetails)
                {
                    var supplierContract = supplierContracts.FirstOrDefault(x => x.Id == lcad.SupplierContractId);

                    if (supplierContract == null)
                        throw new NotFoundException($"Supplier Contract with ID {lcad.SupplierContractId} not found.");

                    var landingCostFactor = landingCostFactors.FirstOrDefault(x => x.Id == lcad.LandingCostFactorId);

                    if (landingCostFactor == null)
                        throw new NotFoundException($"Landing Cost Factor with ID {lcad.LandingCostFactorId} not found.");




                }
            }






        }



        public async Task<LandingCostAllocationReadDto> CreateAsync(LandingCostAllocationWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // Map DTO → entity
            var payload = _mapper.Map<LandingCostAllocationHeader>(dto);



            await ExecuteInTransactionAsync(async () =>
            {
                var storeMaster = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.StoreId);
                if (storeMaster != null)
                {
                    payload.CompanyId = storeMaster.CompanyId;
                }

                // Add header, EF tracks it but does not save yet
                _context.LandingCostAllocationHeaders.Add(payload);

                var requestedSupplierContractIds = dto.LandingCostAllocationDetails
                    .Select(x => x.SupplierContractId)
                    .Distinct()
                    .ToList();

                var requestedLandingCostFactorIds = dto.LandingCostAllocationDetails
                   .Select(x => x.LandingCostFactorId)
                   .Distinct()
                   .ToList();

                var supplierContracts = await _context.SupplierContractMasters.Where(x => requestedSupplierContractIds.Contains(x.Id))
                    .ToListAsync();

                var landingCostFactors = await _context.LandingCostFactors.Where(x => requestedLandingCostFactorIds.Contains(x.Id))
                    .ToListAsync();

                var supplierIds = supplierContracts.Select(x => x.SupplierId)
                    .Distinct()
                    .ToList();

                var suppliers = await _context.SupplierMasters.Where(x => supplierIds.Contains(x.Id)).ToListAsync();


                if (dto.LandingCostAllocationDetails != null && dto.LandingCostAllocationDetails.Any())
                {


                    foreach (var lcad in payload.LandingCostAllocationDetails)
                    {
                        var supplierContract = supplierContracts.FirstOrDefault(x => x.Id == lcad.SupplierContractId);
                        if (supplierContract == null)
                            throw new NotFoundException($"Supplier Contract with ID {lcad.SupplierContractId} not found.");

                        var supplier = suppliers.FirstOrDefault(x => x.Id == supplierContract.SupplierId);
                        if (supplier == null)
                            throw new NotFoundException($"Supplier with ID {supplierContract.SupplierId} not found.");

                        if (supplier.IsLandingCostFactor == false)
                        {
                            throw new ValidationException(
                                $"Supplier '{supplier.SupplierNameEn}' (ID: {supplier.Id}) is not configured for Landing Cost allocation."
                            );
                        }
                        lcad.SupplierId = supplierContract.SupplierId;

                    }


                }

                // Save everything at once
                await _context.SaveChangesAsync();

                // Clear cache & optionally cache the entity
                await _cacheService.DeleteByPrefixAsync("landing_cost_allocation:list:*");


            });


            //
            // ============================================
            // 8. RETURN CREATED DETAIL
            // ============================================
            //
            return await GetByIdAsync(payload.Id);
        }




        private async Task ValidateUpdateDto(int id, LandingCostAllocationUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");


            var gr = await _context.GoodReceivingHeaders.FirstOrDefaultAsync(x => x.Id == dto.GrId);

            if (gr == null)
                throw new NotFoundException($"Good Receiving with ID {dto.GrId} not found.");

            if (gr.Status != "PENDING_LCF")
            {
                throw new ValidationException(
                    $"Good Receiving {gr.GrNumber} cannot be received. Status: {gr.Status}."
                );

            }



            var requestedSupplierContractIds = dto.LandingCostAllocationDetails
                .Select(x => x.SupplierContractId)
                .Distinct()
                .ToList();

            var requestedLandingCostFactorIds = dto.LandingCostAllocationDetails
               .Select(x => x.LandingCostFactorId)
               .Distinct()
               .ToList();

            var supplierContracts = await _context.SupplierContractMasters.Where(x => requestedSupplierContractIds.Contains(x.Id))
                .ToListAsync();

            var landingCostFactors = await _context.LandingCostFactors.Where(x => requestedLandingCostFactorIds.Contains(x.Id))
                .ToListAsync();



            // ==========================
            // DETAIL VALIDATION
            // ==========================


            var usedSupplierContractIds = new HashSet<int>();

            foreach (var lcad in dto.LandingCostAllocationDetails)
            {
                if (!usedSupplierContractIds.Add(lcad.SupplierContractId))
                {
                    throw new ValidationException(
                        $"Supplier Contract ID {lcad.SupplierContractId} is duplicated."
                    );
                }

                var supplierContract = supplierContracts
                    .FirstOrDefault(x => x.Id == lcad.SupplierContractId);

                if (supplierContract == null)
                    throw new NotFoundException(
                        $"Supplier Contract with ID {lcad.SupplierContractId} not found."
                    );

                var landingCostFactor = landingCostFactors
                    .FirstOrDefault(x => x.Id == lcad.LandingCostFactorId);

                if (landingCostFactor == null)
                    throw new NotFoundException(
                        $"Landing Cost Factor with ID {lcad.LandingCostFactorId} not found."
                    );
            }




        }

        public async Task<LandingCostAllocationReadDto> UpdateAsync(int id, LandingCostAllocationUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.LandingCostAllocationHeaders
                    .Include(x => x.LandingCostAllocationDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Landing Cost Allocation with ID {id} not found");
                

                if (payload.Status != "PENDING")
                    throw new ValidationException(
                        $"Landing Cost Allocation has already been submitted and cannot be edited."
                    );

                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================

                // DTO is the source of truth
                var dtoDetailId = dto.LandingCostAllocationDetails
                    .Select(x => x.Id)
                    .ToHashSet();

                // Get tracked children from payload
                var toRemove = payload.LandingCostAllocationDetails
                    .Where(x => !dtoDetailId.Contains(x.Id))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.LandingCostAllocationDetails.RemoveRange(toRemove);


                // ============================
                // 4️⃣ Lookup data
                // ============================


                // ============================
                // 5️⃣ UPDATE / INSERT
                // ============================
                var requestedSupplierContractIds = dto.LandingCostAllocationDetails
                    .Select(x => x.SupplierContractId)
                    .Distinct()
                    .ToList();

                var requestedLandingCostFactorIds = dto.LandingCostAllocationDetails
                   .Select(x => x.LandingCostFactorId)
                   .Distinct()
                   .ToList();

                var supplierContracts = await _context.SupplierContractMasters.Where(x => requestedSupplierContractIds.Contains(x.Id))
                    .ToListAsync();

                var landingCostFactors = await _context.LandingCostFactors.Where(x => requestedLandingCostFactorIds.Contains(x.Id))
                    .ToListAsync();

                var supplierIds = supplierContracts.Select(x => x.SupplierId)
                    .Distinct()
                    .ToList();

                var suppliers = await _context.SupplierMasters.Where(x => supplierIds.Contains(x.Id)).ToListAsync();

                foreach (var lcad in dto.LandingCostAllocationDetails)
                {


                    var supplierContract = supplierContracts.FirstOrDefault(x => x.Id == lcad.SupplierContractId);
                    if (supplierContract == null)
                        throw new NotFoundException($"Supplier Contract with ID {lcad.SupplierContractId} not found.");

                    var supplier = suppliers.FirstOrDefault(x => x.Id == supplierContract.SupplierId);
                    if (supplier == null)
                        throw new NotFoundException($"Supplier with ID {supplierContract.SupplierId} not found.");

                    if (supplier.IsLandingCostFactor == false)
                    {
                        throw new ValidationException(
                            $"Supplier '{supplier.SupplierNameEn}' (ID: {supplier.Id}) is not configured for Landing Cost Allocation."
                        );
                    }

                    var existing = payload.LandingCostAllocationDetails
                       .FirstOrDefault(x => x.Id == lcad.Id);


                    if (existing != null)
                    {
                        existing.SupplierContractId = lcad.SupplierContractId;
                        existing.LandingCostFactorId = lcad.LandingCostFactorId;
                        existing.Amount = lcad.Amount;
                        existing.SupplierId = supplier.Id;
                       
                    }
                    else
                    {
                        payload.LandingCostAllocationDetails.Add(new LandingCostAllocationDetail
                        {
                            SupplierContractId = lcad.SupplierContractId,
                            LandingCostFactorId = lcad.LandingCostFactorId,
                            Amount = lcad.Amount,
                            SupplierId = supplier.Id
                        });
                    }



                }

                if (payload.LandingCostAllocationDetails.Count() <= 0)
                {
                    throw new ValidationException(
                          $"Landing Cost Allocation Details is required."
                      );
                }

                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("landing_cost_allocation:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<LandingCostAllocationReadDto> SubmitStatusAsync(int id, LandingCostAllocationStatusDto dto)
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
                var payload = await _context.LandingCostAllocationHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Landing Cost Allocation with ID {id} not found");

                var gr = await _context.GoodReceivingHeaders.FirstOrDefaultAsync(x => x.Id == payload.GrId);

                if (gr == null)
                    throw new NotFoundException($"Good Receiving with ID {payload.GrId} not found.");

                if (payload.Status != "PENDING")
                {
                    throw new ValidationException($"Landing Cost Allocation with receiving number {gr.GrNumber} is already submitted.");

                }

                payload.Status = "PROCESSING";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "LANDING_COST_ALLOCATION",
                    entityId: payload.Id,
                    status: "PROCESSING",
                    action: "SUBMIT",
                    remark: $"Landing Cost Allocation with receiving number {gr.GrNumber} has been submitted by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );



                // SAVE ONCE
                await _context.SaveChangesAsync();


                await _context.Database.ExecuteSqlRawAsync(
                    "SELECT fn_workflow_create(@module, @id, @userId, @remark)",
                    new NpgsqlParameter("module", "LANDING_COST_ALLOCATION"),
                    new NpgsqlParameter("id", payload.Id),
                    new NpgsqlParameter("userId", dbUserId),
                    new NpgsqlParameter("remark", dto.Remark)
                );


                // Clear cache
                await _cacheService.DeleteByPrefixAsync("landing_cost_allocation:list:*");
            });

            return await GetByIdAsync(id);


        }

        public async Task<LandingCostAllocationReadDto> ApproveStatusAsync(int id, LandingCostAllocationStatusDto dto)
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
                var payload = await _context.LandingCostAllocationHeaders
                    .Include(x => x.LandingCostAllocationDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);


                if (payload == null)
                    throw new NotFoundException($"Landing Cost Allocation with ID {id} not found");

                var gr = await _context.GoodReceivingHeaders
                    .Include(x => x.GoodReceivingDetails)
                    .FirstOrDefaultAsync(x => x.Id == payload.GrId);

                if (gr == null)
                    throw new NotFoundException($"Good Receiving with ID {payload.GrId} not found.");


                if (payload.Status != "PENDING")
                {
                    throw new ValidationException(
                        $"Landing Cost Allocation with receiving number {gr.GrNumber} has already been updated.");
                }

                payload.Status = "UPDATED";

                payload.ApprovedByUserId = dbUserId;
                var datetime = DateTime.UtcNow.AddHours(7);
                payload.ApprovedDate = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);

                //UPDATE GOOD RECEIVING DATA
                gr.Status = "COMPLETED_RECEIVED";

                var supplier = await _context.SupplierMasters.FirstOrDefaultAsync(x => x.Id == gr.SupplierId);
                if (supplier == null)
                {
                    throw new NotFoundException(
                        $"Supplier ID {gr.SupplierId} not found.");
                }

                var po = await _context.PurchaseOrderHeaders.Include(x => x.PurchaseOrderDetails).FirstOrDefaultAsync(x => x.Id == gr.PoId);
                var poDetails = po.PurchaseOrderDetails.ToList();

                var itemStoreIds = gr.GoodReceivingDetails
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


                foreach (var dt in gr.GoodReceivingDetails)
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



                    // 1️⃣ OUT from pending LCF stock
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
                        new NpgsqlParameter("p_transaction_date", gr.GrDate),
                        new NpgsqlParameter("p_company_id", gr.CompanyId),
                        new NpgsqlParameter("p_store_id", gr.ReceivingStoreId),
                        new NpgsqlParameter("p_item_id", itemStoreMap.ItemId),
                        new NpgsqlParameter("p_qty", dt.ReceivingQty),
                        new NpgsqlParameter("p_unit_cost", currentCost),
                        new NpgsqlParameter("p_transaction_type", "OUT"),
                        new NpgsqlParameter("p_reference_type", "GOOD_RECEIVED_PENDING_LCF"),
                        new NpgsqlParameter("p_reference_id", gr.Id),
                        new NpgsqlParameter("p_line_reference_id", dt.Id),
                        new NpgsqlParameter("p_batch_id", DBNull.Value),
                        new NpgsqlParameter("p_batch_no", (object?)dt.BatchNo ?? DBNull.Value),
                        new NpgsqlParameter("p_expiry_date", (object?)dt.ExpiryDate ?? DBNull.Value)
                    );


                    // 2️⃣ IN to normal stock on hand
                    await _context.Database.ExecuteSqlRawAsync(
                        @"SELECT public.fn_inventory_movement(
                        @p_transaction_date,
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
                        new NpgsqlParameter("p_transaction_date", gr.GrDate),
                        new NpgsqlParameter("p_store_id", gr.ReceivingStoreId),
                        new NpgsqlParameter("p_item_id", itemStoreMap.ItemId),
                        new NpgsqlParameter("p_qty", dt.ReceivingQty),
                        new NpgsqlParameter("p_unit_cost", currentCost),
                        new NpgsqlParameter("p_transaction_type", "IN"),
                        new NpgsqlParameter("p_reference_type", "GOOD_RECEIVED"),
                        new NpgsqlParameter("p_reference_id", gr.Id),
                        new NpgsqlParameter("p_line_reference_id", dt.Id),
                        new NpgsqlParameter("p_batch_id", DBNull.Value),
                        new NpgsqlParameter("p_batch_no", (object?)dt.BatchNo ?? DBNull.Value),
                        new NpgsqlParameter("p_expiry_date", (object?)dt.ExpiryDate ?? DBNull.Value)
                    );


                    var poDt = poDetails.FirstOrDefault(x => x.Id == dt.PoLineId);
                    poDt.LineReceivedQty += dt.ReceivingQty;
                    poDt.LineFocReceivedQty += dt.FocQty ?? 0;
                }



                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "LANDING_COST_ALLOCATION",
                    entityId: payload.Id,
                    status: "UPDATED",
                    action: "APPROVE",
                    remark: $"Landing Cost Allocation with receiving number {gr.GrNumber} has been updated by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                );

                await _context.SaveChangesAsync();

                await _cacheService.DeleteByPrefixAsync("landing_cost_allocation:list:*");
                await _cacheService.DeleteByPrefixAsync("good_receiving:list:*");


                // 2️⃣ Call workflow approve
                //bool isFinal;
                //await using (var command = _context.Database.GetDbConnection().CreateCommand())
                //{
                //    command.CommandText = "SELECT fn_workflow_approve(@module, @id, @userId, @remark)";
                //    command.Parameters.Add(new NpgsqlParameter("module", "LANDING_COST_ALLOCATION"));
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
                //        entityType: "LANDING_COST_ALLOCATION",
                //        entityId: payload.Id,
                //        status: "PROCESSING",
                //        action: "SUBMIT",
                //        remark: $"Landing Cost Allocation with receiving number {gr.GrNumber} has been approved by {userMaster.Username} (step approval){(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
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

        public async Task<LandingCostAllocationReadDto> RejectStatusAsync(int id, LandingCostAllocationStatusDto dto)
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
                var payload = await _context.LandingCostAllocationHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Landing Cost Allocation with ID {id} not found");

                var gr = await _context.GoodReceivingHeaders.FirstOrDefaultAsync(x => x.Id == payload.GrId);

                if (gr == null)
                    throw new NotFoundException($"Good Receiving with ID {payload.GrId} not found.");

                if (payload.Status != "PENDING")
                {
                    throw new ValidationException(
                        $"Landing Cost Allocation with receiving number {gr.GrNumber} has already been approved or has not been submitted yet.");
                }

                payload.Status = "CANCELLED";

                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_reject(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "LANDING_COST_ALLOCATION"));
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
                    entityType: "LANDING_COST_ALLOCATION",
                    entityId: payload.Id,
                    status: "CANCELLED",
                    action: "REJECT",
                    remark: $"Landing Cost Allocation with receiving number {gr.GrNumber} has been rejected by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("landing_cost_allocation:list:*");
            });

            return await GetByIdAsync(id);


        }



        public async Task<List<LandingCostAllocationReportExcelModel>> LandingCostAllocationReportPreviewAsync(
      LandingCostAllocationReportFilterModel filter)
        {
            if (filter.CompanyId.HasValue &&
                !await _context.CompanyMasters.AnyAsync(x => x.Id == filter.CompanyId.Value))
                throw new NotFoundException($"Company with ID {filter.CompanyId} not found.");

            if (filter.StoreId.HasValue &&
                !await _context.StoreMasters.AnyAsync(x => x.Id == filter.StoreId.Value))
                throw new NotFoundException($"Store with ID {filter.StoreId} not found.");

            if (filter.SupplierId.HasValue &&
                !await _context.SupplierMasters.AnyAsync(x => x.Id == filter.SupplierId.Value))
                throw new NotFoundException($"Supplier with ID {filter.SupplierId} not found.");

            if (filter.ContractId.HasValue &&
                !await _context.SupplierContractMasters.AnyAsync(x => x.Id == filter.ContractId.Value))
                throw new NotFoundException($"Supplier Contract with ID {filter.ContractId} not found.");

            var documentNo = filter.DocumentNo?.Trim();
            var receivingNo = filter.ReceivingNo?.Trim();
            var skuCode = filter.SkuCode?.Trim();

            var query =
                from header in _context.LandingCostAllocationHeaders.AsNoTracking()
                join grHeader in _context.GoodReceivingHeaders.AsNoTracking()
                    on header.GrId equals grHeader.Id
                join grDetail in _context.GoodReceivingDetails.AsNoTracking()
                    on grHeader.Id equals grDetail.GrId
                select new
                {
                    header,
                    grHeader,
                    grDetail
                };

            if (filter.CompanyId.HasValue)
                query = query.Where(x => x.header.CompanyId == filter.CompanyId.Value);

            if (filter.StoreId.HasValue)
                query = query.Where(x => x.header.StoreId == filter.StoreId.Value);

            if (!string.IsNullOrWhiteSpace(documentNo))
                query = query.Where(x => EF.Functions.ILike(x.header.DocumentNo, $"%{documentNo}%"));

            if (!string.IsNullOrWhiteSpace(receivingNo))
                query = query.Where(x => EF.Functions.ILike(x.grHeader.GrNumber, $"%{receivingNo}%"));

            if (!string.IsNullOrWhiteSpace(skuCode))
                query = query.Where(x => EF.Functions.ILike(x.grDetail.Item.ItemCode, $"%{skuCode}%"));

            if (filter.SupplierId.HasValue)
                query = query.Where(x => x.header.LandingCostAllocationDetails
                    .Any(d => d.SupplierId == filter.SupplierId.Value));

            if (filter.ContractId.HasValue)
                query = query.Where(x => x.header.LandingCostAllocationDetails
                    .Any(d => d.SupplierContractId == filter.ContractId.Value));

            if (filter.CreatedDateStart.HasValue)
            {
                var start = filter.CreatedDateStart.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(x => x.header.CreatedAt >= start);
            }

            if (filter.CreatedDateEnd.HasValue)
            {
                var end = filter.CreatedDateEnd.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(x => x.header.CreatedAt <= end);
            }

            if (filter.UpdatedDateStart.HasValue)
            {
                var start = filter.UpdatedDateStart.Value.ToDateTime(TimeOnly.MinValue);
                query = query.Where(x => x.header.UpdatedAt >= start);
            }

            if (filter.UpdatedDateEnd.HasValue)
            {
                var end = filter.UpdatedDateEnd.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(x => x.header.UpdatedAt <= end);
            }

            var result = await query
                .Select(x => new LandingCostAllocationReportExcelModel
                {
                    Store = x.header.Store.StoreNameEn,

                    CreatedDate = x.header.CreatedAt.HasValue
                        ? x.header.CreatedAt.Value.ToString("yyyy-MM-dd")
                        : null,

                    UpdatedDate = x.header.UpdatedAt.HasValue
                        ? x.header.UpdatedAt.Value.ToString("yyyy-MM-dd")
                        : null,

                    CreatedBy = x.header.CreatedByUser != null ? x.header.CreatedByUser.Username : null,
                    UpdatedBy = x.header.UpdatedByUser != null ? x.header.UpdatedByUser.Username : null,

                    DocumentNumber = x.header.DocumentNo,
                    ReceivingNumber = x.grHeader.GrNumber,

                    ItemCode = x.grDetail.Item.ItemCode,
                    ItemName = x.grDetail.Item.ItemDescriptionEn,
                    Barcode = x.grDetail.Item.ItemBarcodePrimary.Barcode,
                    UOM = x.grDetail.Item.Uom.UomDescription,

                    Quantity = x.grDetail.ReceivingQty.ToString(),
                    UnitCost = x.grDetail.UnitCost.ToString(),
                    TotalReceivedCost = x.grHeader.TotalCostExclTax.ToString(),

                    LCFCostAllocation = x.header.TotalAmount.ToString(),
                    FinalItemCost = x.grDetail.FinalItemCost.ToString()
                })
                .ToListAsync();

            return result;
        }

        public async Task<Stream> LandingCostAllocationReportAsync(LandingCostAllocationReportFilterModel filter)
        {
            var excelData = await LandingCostAllocationReportPreviewAsync(filter);
            return _excelHelper.WriteToStream(excelData);
        }


    }
}

