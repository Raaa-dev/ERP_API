using System.Data;
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using AutoMapper.QueryableExtensions;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StockTakePlan.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using static System.Net.WebRequestMethods;



namespace CMG_Retail_ERP_Service.Repositories.StockTakePlan
{
    public class StockTakePlanRepository : BaseRepository, IStockTakePlanRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ICurrentUserService _currentUserService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public StockTakePlanRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository, IRedisCacheService cacheService, ICurrentUserService currentUserService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _currentUserService = currentUserService;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, StockTakePlanFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"stock_take_plan:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "stock_take_plan:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<StockTakePlanReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, StockTakePlanFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<StockTakePlanReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.StockTakePlanHeaders
                    .Include(x => x.Store)
                    .Include(x => x.Company)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.StockTakePlanDivisionMaps)
                        .ThenInclude(x => x.Division)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.PlanName).ToLower().Contains(val));
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }


                if (filter.StoreId != null)
                {
                    queryable = queryable.Where(x => x.StoreId == filter.StoreId);
                }

                if (filter.PlanName != null)
                {
                    queryable = queryable.Where(x => (x.PlanName).ToLower().Contains(filter.PlanName));
                }

                if (filter.PlanId != null)
                {
                    queryable = queryable.Where(x => (x.PlanId).ToLower().Contains(filter.PlanId));
                }


                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.StockTakeType != null)
                {
                    queryable = queryable.Where(x => x.StockTakeType == filter.StockTakeType);

                }

                if (filter.ExecutedByUserId != null)
                {
                    queryable = queryable.Where(x => x.ExecutedByUserId == filter.ExecutedByUserId);
                }

                if (filter.CreatedByUserId != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedByUserId);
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

                if (filter.FreezingDateStart.HasValue)
                {
                    queryable = queryable.Where(x => x.FreezingDate >= filter.FreezingDateStart.Value);
                }

                if (filter.FreezingDateEnd.HasValue)
                {
                    queryable = queryable.Where(x => x.FreezingDate <= filter.FreezingDateEnd.Value);
                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<StockTakePlanReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<StockTakePlanReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<StockTakePlanReadDto> GetByIdAsync(int id)
        {
            var readDto = new StockTakePlanReadDto();

            var histories = await _context.WorkflowStatusHistories
                .Include(x => x.CreatedByUser)
                .Where(x => x.EntityType == "STOCK_TAKE_PLAN"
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

            var entity = await _context.StockTakePlanHeaders
                .Include(x => x.Company)
                .Include(x => x.Store)
                //.Include(x => x.StockTakePlanDivisionMaps)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                //.ProjectTo<StockTakePlanDivisionMapReadDto>(_mapper.ConfigurationProvider)

                .Include(x => x.StockTakePlanDivisionMaps)
                .ThenInclude( x => x.Division)

                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Stock Take Plan with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<StockTakePlanReadDto>(entity);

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
        private async Task ValidateCreateDto(StockTakePlanWriteDto dto)
        {
            
         
            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");


            var requestedDivisionIds = dto.StockTakePlanDivisionMaps
               .Select(x => x.DivisionId)
               .Distinct()
               .ToList();


            var itemDivisions = await _context.ItemDivisions
                    .Where(x => requestedDivisionIds.Contains(x.Id))
                    .ToListAsync();

            // ==========================
            // DETAIL VALIDATION
            // ==========================


            if (!itemDivisions.Any())
                throw new NotFoundException("Division mapping not found.");


            if (dto.StockTakePlanDivisionMaps != null && dto.StockTakePlanDivisionMaps.Any())
            {
                foreach (var stp in dto.StockTakePlanDivisionMaps)
                {


                    var division = itemDivisions.FirstOrDefault(x => x.Id == stp.DivisionId);

                    if (division == null)
                        throw new NotFoundException($"Division with ID {stp.DivisionId} not found.");


                }
            }




        }


        public async Task<StockTakePlanReadDto> CreateAsync(StockTakePlanWriteDto dto)
        {

            await ValidateCreateDto(dto);



            // Map DTO to entity
            var payload = _mapper.Map<Models.StockTakePlanHeader>(dto);


            await ExecuteInTransactionAsync(async () =>
            {
                var storeMaster = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.StoreId);

                if (storeMaster == null)
                {
                    throw new NotFoundException($"Store master with id {dto.StoreId} not found.");

                }

                var today = DateOnly.FromDateTime(DateTime.Today);

                if (payload.FreezingDate < today)
                {
                    throw new ValidationException(
                        $"The freezing date must be today or a future date for Stock Take Plan '{payload.PlanId}'."
                    );
                }

                payload.CompanyId = storeMaster.CompanyId;

                // 1. STAGE: Add the new entity
                var masterEntry = await _context.StockTakePlanHeaders.AddAsync(payload);

           

                await _context.SaveChangesAsync();

                var newId = masterEntry.Entity.Id;

                //
                // ============================================
                // 2. CREATE MAPS ROLE START
                // ============================================
                //
                var itemDivisionIds = dto.StockTakePlanDivisionMaps.Select(x => x.DivisionId);

                var divisionMapToInsert = new List<StockTakePlanDivisionMap>();
                var stockTakePlanDetailToInsert = new List<StockTakePlanDetail>();

                var itemByDivisions = await _context.ItemMasters.Where(x => itemDivisionIds.Contains(x.ItemDivisionId)).ToListAsync();
                var itemDivisions = await _context.ItemDivisions.Where(x => itemDivisionIds.Contains(x.Id)).ToListAsync();


                if (dto.StockTakePlanDivisionMaps != null && dto.StockTakePlanDivisionMaps.Any())
                {
                    foreach (var stp in dto.StockTakePlanDivisionMaps)
                    {

                        var newMap = new StockTakePlanDivisionMap
                        {
                            DivisionId = stp.DivisionId,
                            StockTakePlanId = newId
                        };

                        divisionMapToInsert.Add(newMap);

                        var itemByDivision = itemByDivisions.Where(x => x.ItemDivisionId == stp.DivisionId).ToList();

                        var itemDivision = itemDivisions.FirstOrDefault(x => x.Id == stp.DivisionId);

                        if (!itemByDivision.Any())
                        {
                            throw new ValidationException(
                                $"No items found for division '{itemDivision.DivisionDescription}'."
                            );
                        }


                        foreach (var ibd in itemByDivision)
                        {
                            var newDetail = new StockTakePlanDetail
                            {
                                StockTakePlanId = newId,
                                ItemId = ibd.Id,
                                DivisionId = ibd.ItemDivisionId
                            };

                            stockTakePlanDetailToInsert.Add(newDetail);

                        }



                    }

                }

                _context.StockTakePlanDivisionMaps.AddRange(divisionMapToInsert);

                _context.StockTakePlanDetails.AddRange(stockTakePlanDetailToInsert);



                // Save everything at once
                await _context.SaveChangesAsync();

                if (payload.StockTakePlanDivisionMaps.Count() <= 0)
                {
                    throw new ValidationException($"Stock Take Plan Division is required.");

                }


                // Clear redis cache
                const string ListCachePrefix = "stock_take_plan:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);





            });


            // 4. Return the created user
            if (payload == null)
            {
                throw new InternalServerException("Internal error: object was not created after commit.");

            }




            // Return the created
            return await GetByIdAsync(payload.Id);
        }


        private async Task ValidateUpdateDto(StockTakePlanUpdateDto dto)
        {

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");


            var requestedDivisionIds = dto.StockTakePlanDivisionMaps
               .Select(x => x.DivisionId)
               .Distinct()
               .ToList();


            var itemDivisions = await _context.ItemDivisions
                    .Where(x => requestedDivisionIds.Contains(x.Id))
                    .ToListAsync();

            // ==========================
            // DETAIL VALIDATION
            // ==========================


            if (!itemDivisions.Any())
                throw new NotFoundException("Division mapping not found.");


            if (dto.StockTakePlanDivisionMaps != null && dto.StockTakePlanDivisionMaps.Any())
            {
                foreach (var stp in dto.StockTakePlanDivisionMaps)
                {


                    var division = itemDivisions.FirstOrDefault(x => x.Id == stp.DivisionId);

                    if (division == null)
                        throw new NotFoundException($"Division with ID {stp.DivisionId} not found.");


                }
            }


        }

        public async Task<StockTakePlanReadDto> UpdateAsync(int id, StockTakePlanUpdateDto dto)
        {

            await ValidateUpdateDto(dto);


            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.StockTakePlanHeaders
                    .Include(x => x.StockTakePlanDivisionMaps)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Stock Take Plan with ID {id} not found");

                if (payload.Status != "DRAFTED")
                    throw new ValidationException(
                        $"Stock Take Plan {payload.PlanName} has already been effected and cannot be edited."
                    );

                var today = DateOnly.FromDateTime(DateTime.Today);

                if (payload.FreezingDate < today)
                {
                    throw new ValidationException(
                        $"The freezing date must be today or a future date for Stock Take Plan '{payload.PlanId}'."
                    );
                }

                var storeMaster = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.StoreId);

                if (storeMaster == null)
                {
                    throw new NotFoundException($"Store master with id {dto.StoreId} not found.");

                }

                payload.CompanyId = storeMaster.CompanyId;


                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                await _context.SaveChangesAsync();

                //
                // ============================================
                // 2. CREATE MAPS ROLE START
                // ============================================
                //
                var dtoDivisionIds = dto.StockTakePlanDivisionMaps
                       .Select(x => x.DivisionId)
                       .ToHashSet();

                // Get tracked children from payload
                var toRemove = payload.StockTakePlanDivisionMaps
                    .Where(x => !dtoDivisionIds.Contains(x.DivisionId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.StockTakePlanDivisionMaps.RemoveRange(toRemove);

                var existingMaps = await _context.StockTakePlanDivisionMaps
                       .Where(x => x.StockTakePlanId == id)
                       .ToListAsync();

                var divisionMapToInsert = new List<StockTakePlanDivisionMap>();

                if (dto.StockTakePlanDivisionMaps != null && dto.StockTakePlanDivisionMaps.Any())
                {
                    foreach (var stp in dto.StockTakePlanDivisionMaps)
                    {
                        var existing = existingMaps.FirstOrDefault(x =>
                           x.DivisionId == stp.DivisionId
                        );

                        if (existing != null)
                        {
                           

                        }
                        else
                        {
                            // -------------------------
                            // INSERT NEW RECORD
                            // -------------------------
                            var newMap = new StockTakePlanDivisionMap
                            {
                                DivisionId = stp.DivisionId,
                                StockTakePlanId = id
                            };

                            divisionMapToInsert.Add(newMap);
                        }
                    }
                }

                if (divisionMapToInsert.Any())
                    await _context.StockTakePlanDivisionMaps.AddRangeAsync(divisionMapToInsert);

                // Save everything at once
                await _context.SaveChangesAsync();

                if (payload.StockTakePlanDivisionMaps.Count() <= 0)
                {
                    throw new ValidationException($"Stock Take Plan Division is required.");

                }


                // Clear redis cache
                const string ListCachePrefix = "stock_take_plan:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);





            });



            return await GetByIdAsync(id);



            // Return the created
        }

        public async Task<StockTakePlanReadDto> ExecuteStatusAsync(int id, StockTakePlanStatusDto dto)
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
                var payload = await _context.StockTakePlanHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Stock Take Plan with ID {id} not found");

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException(
                        $"Stock Take Plan {payload.PlanName} has already been Executed.");
                }


                var today = DateOnly.FromDateTime(DateTime.Today);

                if (payload.FreezingDate < today)
                {
                    throw new ValidationException(
                        $"The freezing date must be today or a future date for Stock Take Plan '{payload.PlanId}'."
                    );
                }


                payload.Status = "EXECUTED";


                var datetime = DateTime.UtcNow.AddHours(7);
                payload.ExecutionDate = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);
                payload.ConfirmByUserId = dbUserId;

                var stockTakeDetails = await _context.StockTakePlanDetails.Where(x => x.StockTakePlanId == id).ToListAsync();
                var requestedItemIds = await _context.ItemMasters
                        .Where(x => stockTakeDetails.Select(s => s.ItemId).Contains(x.Id))
                        .Select(x => x.Id)
                        .Distinct()
                        .ToListAsync();

                var avgCost = await InventoryHelper.GetAvgCostAsync(_context, requestedItemIds, payload.StoreId);
                var remainingQty = await InventoryHelper.GetRemainingStockQtyAsync(_context, requestedItemIds, payload.StoreId);

                foreach (var std in stockTakeDetails)
                {
                    var itemCost = avgCost.TryGetValue(std.ItemId, out var cost) ? cost : 0;
                    var itemQty = remainingQty.TryGetValue(std.ItemId, out var qty) ? qty : 0;

                    std.UnitCost = itemCost;
                    std.BookedValueQty = itemQty;
                }


                await WorkflowHistoryHelper.AddAsync(
                   _context,
                    _httpContextAccessor,
                    entityType: "STOCK_TAKE_PLAN",
                    entityId: payload.Id,
                    status: "EXECUTED",
                    action: "APPROVE",
                    remark: $"Stock Take Plan with name {payload.PlanName} has been Excecuted by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("stock_take_plan:list:*");
            });

            return await GetByIdAsync(id);


        }

        public async Task<StockTakePlanReadDto> ConfirmStatusAsync(int id, StockTakePlanStatusDto dto)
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
                var payload = await _context.StockTakePlanHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Stock Take Plan with ID {id} not found");

                if (payload.Status != "EXECUTED")
                {
                    throw new ValidationException(
                        $"Stock Take Plan '{payload.PlanId}' is not in EXECUTED status. Only executed plans can proceed."
                    );
                }


                payload.Status = "CLOSED";


                var datetime = DateTime.UtcNow.AddHours(7);
                payload.ConfirmDate = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);
                payload.ConfirmByUserId = dbUserId;



                await WorkflowHistoryHelper.AddAsync(
                   _context,
                    _httpContextAccessor,
                    entityType: "STOCK_TAKE_PLAN",
                    entityId: payload.Id,
                    status: "CLOSED",
                    action: "APPROVE",
                    remark: $"Stock Take Plan with name {payload.PlanName} has been Confirmed by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("stock_take_plan:list:*");
            });

            return await GetByIdAsync(id);


        }

    }
}

