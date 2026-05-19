using System.Data;
using System.Reflection;
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using AutoMapper.QueryableExtensions;
using ClosedXML.Excel;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ImportLog.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.StockTakePlan.Dto;
using CMG_Retail_ERP_Service.Repositories.StockTakeSubmission;
using CMG_Retail_ERP_Service.Repositories.StockTakeSubmission.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using OfficeOpenXml;
using OfficeOpenXml.DataValidation;
using OfficeOpenXml.Style;



namespace CMG_Retail_ERP_Service.Repositories.StockTakePlan
{
    public class StockTakeSubmissionRepository : BaseRepository, IStockTakeSubmissionRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<StockTakeSubmissionRepository> _logger;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public StockTakeSubmissionRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository, IRedisCacheService cacheService, ICurrentUserService currentUserService, IWebHostEnvironment webHostEnvironment, ILogger<StockTakeSubmissionRepository> logger)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _currentUserService = currentUserService;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, StockTakeSubmissionFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"stock_take_submission:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "stock_take_submission:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<StockTakeSubmissionReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, StockTakeSubmissionFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<StockTakeSubmissionReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.StockTakeSubmissionHeaders
                    .Include(x => x.Store)
                    .Include(x => x.Company)
                    .Include(x => x.StockTakePlan)
                    .Include(x => x.CreatedByUser)
                    .AsQueryable();

                if (filter.PlanId != null)
                {

                    queryable = queryable.Where(x =>
                        x.StockTakePlan != null &&
                        x.StockTakePlan.PlanId.ToLower().Contains(filter.PlanId)
                    );
                }

                if (filter.PlanName != null)
                {

                    queryable = queryable.Where(x =>
                        x.StockTakePlan != null &&
                        x.StockTakePlan.PlanName.ToLower().Contains(filter.PlanName)
                    );
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }


                if (filter.StoreId != null)
                {
                    queryable = queryable.Where(x => x.StoreId == filter.StoreId);
                }


                if (filter.Status != null)
                {

                    queryable = queryable.Where(x =>
                        x.StockTakePlan != null &&
                        x.StockTakePlan.Status == filter.Status
                    );
                }

                if (filter.StockTakeType != null)
                {

                    queryable = queryable.Where(x =>
                        x.StockTakePlan != null &&
                        x.StockTakePlan.StockTakeType == filter.StockTakeType
                    );
                }


                if (filter.ExecutedByUserId != null)
                {
                    queryable = queryable.Where(x =>
                                    x.StockTakePlan != null &&
                                    x.StockTakePlan.ExecutedByUserId == filter.ExecutedByUserId
                                );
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
                    queryable = queryable.Where(x => x.StockTakePlan.FreezingDate >= filter.FreezingDateStart.Value);
                }

                if (filter.FreezingDateEnd.HasValue)
                {
                    queryable = queryable.Where(x => x.StockTakePlan.FreezingDate <= filter.FreezingDateEnd.Value);
                }




                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<StockTakeSubmissionReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<StockTakeSubmissionReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<StockTakeSubmissionReadDto> GetByIdAsync(int id)
        {
            var readDto = new StockTakeSubmissionReadDto();

          

            var entity = await _context.StockTakeSubmissionHeaders
                .Include(x => x.Company)
                .Include(x => x.Store)
                .Include(x => x.StockTakePlan)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                //.ProjectTo<StockTakePlanDivisionMapReadDto>(_mapper.ConfigurationProvider)

                .Include(x => x.StockTakeSubmissionDetails)
                    .ThenInclude(x => x.Item)
                .Include(x => x.StockTakeSubmissionDetails)
                    .ThenInclude(x => x.Division)

                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Stock Take Submission with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<StockTakeSubmissionReadDto>(entity);

              

            }
            catch (Exception e)
            {

                throw;
            }

            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(StockTakeSubmissionWriteDto dto)
        {


            if (!await _context.StockTakePlanHeaders.AnyAsync(x => x.Id == dto.StockTakePlanId))
                throw new NotFoundException($"Store Take Plan with ID {dto.StockTakePlanId} not found.");


            var stockTakePlan = await _context.StockTakePlanHeaders.FirstOrDefaultAsync(x => x.Id == dto.StockTakePlanId);

            var requestedIds = dto.StockTakeSubmissionDetails
               .Select(x => x.ItemId)
               .Distinct()
               .ToList();


            var itemMaster = await _context.ItemMasters
                    .Where(x => requestedIds.Contains(x.Id))
                    .ToListAsync();

            // ==========================
            // DETAIL VALIDATION
            // ==========================


            if (!itemMaster.Any())
                throw new NotFoundException("Item not found.");


            var itemStores = await _context.ItemStoreMaps
                .Where(x => x.StoreId == stockTakePlan.StoreId)
                .ToListAsync();


            if (dto.StockTakeSubmissionDetails != null && dto.StockTakeSubmissionDetails.Any())
            {
                foreach (var sts in dto.StockTakeSubmissionDetails)
                {


                    var item = itemMaster.FirstOrDefault(x => x.Id == sts.ItemId);

                    if (item == null)
                        throw new NotFoundException($"Item with ID {sts.ItemId} not found.");

                    var itemStore = itemStores.FirstOrDefault(x => x.ItemId == sts.ItemId);

                    if (itemStore == null)
                    {
                        throw new ValidationException($"Item {item.ItemDescriptionEn} is not exist in the selected store.");

                    }


                }
            }




        }


        public async Task<StockTakeSubmissionReadDto> CreateAsync(StockTakeSubmissionWriteDto dto)
        {

            await ValidateCreateDto(dto);



            // Map DTO to entity
            var payload = _mapper.Map<Models.StockTakeSubmissionHeader>(dto);


            await ExecuteInTransactionAsync(async () =>
            {

                var stockTakePlan = await _context.StockTakePlanHeaders.FirstOrDefaultAsync(x => x.Id == dto.StockTakePlanId);

                if (stockTakePlan.Status == "CLOSED")
                {
                    throw new ValidationException(
                        $"Stock Take Plan '{stockTakePlan.PlanId}' has already been closed and cannot be modified."
                    );
                }


                payload.CompanyId = stockTakePlan.CompanyId;
                payload.StoreId = stockTakePlan.StoreId;

                // 1. STAGE: Add the new entity
                var masterEntry = await _context.StockTakeSubmissionHeaders.AddAsync(payload);




                var newId = masterEntry.Entity.Id;

                //
                // ============================================
                // 2. CREATE MAPS ROLE START
                // ============================================
                //
                var itemIds = dto.StockTakeSubmissionDetails.Select(x => x.ItemId).ToList();


                ////////ADD TO STOCK TAKE PLAN DETAIL START/////////
                var existingDetails = await _context.StockTakePlanDetails
                    .Where(x => x.StockTakePlanId == dto.StockTakePlanId)
                    .ToListAsync();

                var existingDict = existingDetails.ToDictionary(x => x.ItemId);

                // =========================
                // PREPARE LIST
                // =========================
                var insertPlanDetailList = new List<StockTakePlanDetail>();
                ////////ADD TO STOCK TAKE PLAN DETAIL END/////////

                var stockTakeSubmissionAuditToInsert = new List<StockTakeAdjustmentAudit>();

                if (dto.StockTakeSubmissionDetails != null && dto.StockTakeSubmissionDetails.Any())
                {
                    var items = await _context.ItemMasters.Where(x => itemIds.Contains(x.Id)).ToListAsync();

                    foreach (var sad in payload.StockTakeSubmissionDetails)
                    {
                        var item = items.FirstOrDefault(x => x.Id == sad.ItemId);

                        sad.StockTakePlanId = dto.StockTakePlanId;
                        sad.DivisionId = item.ItemDivisionId;


                        /////STOCK TAKE PLAN DETAIL START///////
                        if (existingDict.TryGetValue(sad.ItemId, out var existing))
                        {
                            // =====================
                            // UPDATE (tracked entity)
                            // =====================
                            existing.ActualCountQty = sad.Qty;
                        }
                        else
                        {
                            // =====================
                            // INSERT (collect only)
                            // =====================
                            insertPlanDetailList.Add(new StockTakePlanDetail
                            {
                                StockTakePlanId = dto.StockTakePlanId,
                                ItemId = sad.ItemId,
                                DivisionId = item.ItemDivisionId,
                                ActualCountQty = sad.Qty,
                            });
                        }
                        /////STOCK TAKE PLAN DETAIL END///////

                        var newDetail = new StockTakeAdjustmentAudit
                        {
                            CompanyId = stockTakePlan.CompanyId,
                            StoreId = stockTakePlan.StoreId,
                            StockTakePlanId = stockTakePlan.Id,
                            BatchNo = "",
                            ExpiryDate = null,
                            Action = "NEW",
                            ItemId = sad.ItemId,
                            CountedQty = sad.Qty,
                            ItemDivisionId = sad.DivisionId
                        };

                        stockTakeSubmissionAuditToInsert.Add(newDetail);

                    }

                    // =========================
                    // BULK INSERT
                    // =========================
                    if (insertPlanDetailList.Any())
                    {
                        await _context.StockTakePlanDetails.AddRangeAsync(insertPlanDetailList);
                    }

                    if (stockTakeSubmissionAuditToInsert.Any())
                    {
                        await _context.StockTakeAdjustmentAudits.AddRangeAsync(stockTakeSubmissionAuditToInsert);

                    }

                }




                // Save everything at once
                await _context.SaveChangesAsync();

                if (payload.StockTakeSubmissionDetails.Count() <= 0)
                {
                    throw new ValidationException($"Stock Take Submission Detail is required.");

                }


                // Clear redis cache
                const string ListCachePrefix = "stock_take_submission:list:*";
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


        private async Task ValidateUpdateDto(StockTakeSubmissionUpdateDto dto)
        {

           
            if (!await _context.StockTakePlanHeaders.AnyAsync(x => x.Id == dto.StockTakePlanId))
                throw new NotFoundException($"Store Take Plan with ID {dto.StockTakePlanId} not found.");

            var stockTakePlan = await _context.StockTakePlanHeaders.FirstOrDefaultAsync(x => x.Id == dto.StockTakePlanId);

            var requestedIds = dto.StockTakeSubmissionDetails
               .Select(x => x.ItemId)
               .Distinct()
               .ToList();


            var itemMaster = await _context.ItemMasters
                    .Where(x => requestedIds.Contains(x.Id))
                    .ToListAsync();

            // ==========================
            // DETAIL VALIDATION
            // ==========================


            if (!itemMaster.Any())
                throw new NotFoundException("Item not found.");


            var itemStores = await _context.ItemStoreMaps
                .Where(x => x.StoreId == stockTakePlan.StoreId)
                .ToListAsync();


            if (dto.StockTakeSubmissionDetails != null && dto.StockTakeSubmissionDetails.Any())
            {
                foreach (var sts in dto.StockTakeSubmissionDetails)
                {


                    var item = itemMaster.FirstOrDefault(x => x.Id == sts.ItemId);

                    if (item == null)
                        throw new NotFoundException($"Item with ID {sts.ItemId} not found.");

                    var itemStore = itemStores.FirstOrDefault(x => x.ItemId == sts.ItemId);

                    if (itemStore == null)
                    {
                        throw new ValidationException($"Item {item.ItemDescriptionEn} is not exist in the selected store.");

                    }


                }
            }


        }

        public async Task<StockTakeSubmissionReadDto> UpdateAsync(int id, StockTakeSubmissionUpdateDto dto)
        {

            await ValidateUpdateDto(dto);


            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.StockTakeSubmissionHeaders
                    .Include(x => x.StockTakeSubmissionDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Stock Take Submission with ID {id} not found");


               
                var stockTakePlan = await _context.StockTakePlanHeaders.FirstOrDefaultAsync(x => x.Id == dto.StockTakePlanId);

                if (stockTakePlan.Status == "CLOSED")
                {
                    throw new ValidationException(
                        $"Stock Take Plan '{stockTakePlan.PlanId}' has already been closed and cannot be modified."
                    );
                }


                payload.CompanyId = stockTakePlan.CompanyId;
                payload.StoreId = stockTakePlan.StoreId;


                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                await _context.SaveChangesAsync();

                //
                // ============================================
                // 2. CREATE MAPS ROLE START
                // ============================================
                //
                var dtoItemIds = dto.StockTakeSubmissionDetails
                       .Select(x => x.ItemId)
                       .ToHashSet();

                // Get tracked children from payload
                var toRemove = payload.StockTakeSubmissionDetails
                    .Where(x => !dtoItemIds.Contains(x.ItemId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.StockTakeSubmissionDetails.RemoveRange(toRemove);

                var existingDetails = await _context.StockTakeSubmissionDetails
                       .Where(x => x.StockTakeSubmissionId == id)
                       .ToListAsync();

                var detailToInsert = new List<StockTakeSubmissionDetail>();


                ////////ADD TO STOCK TAKE PLAN DETAIL START/////////
                var existingPlanDetails = await _context.StockTakePlanDetails
                    .Where(x => x.StockTakePlanId == dto.StockTakePlanId)
                    .ToListAsync();

                var existingDict = existingPlanDetails.ToDictionary(x => x.ItemId);

                // =========================
                // PREPARE LIST
                // =========================
                var insertPlanDetailList = new List<StockTakePlanDetail>();
                ////////ADD TO STOCK TAKE PLAN DETAIL END/////////
                ///

                if (dto.StockTakeSubmissionDetails != null && dto.StockTakeSubmissionDetails.Any())
                {
                    var itemIds = dto.StockTakeSubmissionDetails.Select(x => x.ItemId).ToList();

                    var items = await _context.ItemMasters.Where(x => itemIds.Contains(x.Id)).ToListAsync();

                    foreach (var sts in dto.StockTakeSubmissionDetails)
                    {
                        var item = items.FirstOrDefault(x => x.Id == sts.ItemId);

                        var existing = existingDetails.FirstOrDefault(x =>
                           x.ItemId == sts.ItemId
                        );

                        if (existing != null)
                        {
                            existing.Qty = sts.Qty;
                            existing.StockTakePlanId = dto.StockTakePlanId;
                            existing.DivisionId = item.ItemDivisionId;
                        }
                        else
                        {
                            // -------------------------
                            // INSERT NEW RECORD
                            // -------------------------
                            var newDetail = new StockTakeSubmissionDetail
                            {
                                ItemId = sts.ItemId,
                                StockTakeSubmissionId = id,
                                Qty = sts.Qty,
                                StockTakePlanId = dto.StockTakePlanId,
                                DivisionId = item.ItemDivisionId
                            };

                            detailToInsert.Add(newDetail);
                        }


                        /////STOCK TAKE PLAN DETAIL START///////
                        if (existingDict.TryGetValue(sts.ItemId, out var existingPlan))
                        {
                            // =====================
                            // UPDATE (tracked entity)
                            // =====================
                            existingPlan.ActualCountQty = sts.Qty;
                        }
                        else
                        {
                            // =====================
                            // INSERT (collect only)
                            // =====================
                            insertPlanDetailList.Add(new StockTakePlanDetail
                            {
                                StockTakePlanId = dto.StockTakePlanId,
                                ItemId = sts.ItemId,
                                DivisionId = item.ItemDivisionId,
                                ActualCountQty = sts.Qty
                            });
                        }
                        /////STOCK TAKE PLAN DETAIL END///////

                    }
                }

                // =========================
                // BULK INSERT PLAN DETAIL
                // =========================
                if (insertPlanDetailList.Any())
                {
                    await _context.StockTakePlanDetails.AddRangeAsync(insertPlanDetailList);
                }

                if (detailToInsert.Any())
                    await _context.StockTakeSubmissionDetails.AddRangeAsync(detailToInsert);

                // Save everything at once
                await _context.SaveChangesAsync();

                if (payload.StockTakeSubmissionDetails.Count() <= 0)
                {
                    throw new ValidationException($"Stock Take Submission Detail is required.");

                }


                // Clear redis cache
                const string ListCachePrefix = "stock_take_submission:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);





            });



            return await GetByIdAsync(id);



            // Return the created
        }


        public async Task<Stream> DownloadStockTakeSubmissionTemplate(int divisionId = 0, int storeId = 0)
        {
            if (divisionId <= 0)
                throw new ValidationException("Division is required.");

            if (storeId <= 0)
                throw new ValidationException("Store is required.");

            var filePath = Path.Combine(_webHostEnvironment.ContentRootPath, "Files", "Template", "StockTakeSubmissionTemplate.xlsx");

            _logger.LogInformation("StockTakeSubmissionTemplate path: {FilePath}", filePath);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Template file not found: {filePath}");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(new FileInfo(filePath));

            var worksheet = package.Workbook.Worksheets[0];
            if (worksheet == null)
                throw new InvalidOperationException("The required worksheet was not found in the template.");

            var itemStoreMaps = await _context.ItemStoreMaps
                .Where(x => x.StoreId == storeId)
                .Select(x => x.ItemId)
                .Distinct()
                .ToListAsync();

            var itemMasters = await _context.ItemMasters
                .Where(x => x.Status == "ACTIVE")
                .Where(x => x.ItemType == "GENERAL")
                .Where(x => x.ItemDivisionId == divisionId)
                .Where(x => itemStoreMaps.Contains(x.Id))
                .Select(x => new
                {
                    x.Id,
                    x.ItemDescriptionEn,
                    x.ItemCode
                })
                .Distinct()
                .ToListAsync();

            var itemDivision = await _context.ItemDivisions
                .FirstOrDefaultAsync(x => x.Id == divisionId);

            if (itemDivision == null)
                throw new NotFoundException($"Division with id {divisionId} not found.");

            var store = await _context.StoreMasters
                .FirstOrDefaultAsync(x => x.Id == storeId);

            if (store == null)
                throw new NotFoundException($"Store with id {storeId} not found.");

            var hiddenSheet = package.Workbook.Worksheets["Lookups"]
                              ?? package.Workbook.Worksheets.Add("Lookups");
            hiddenSheet.Hidden = eWorkSheetHidden.VeryHidden;

            int startRow = 2;

            foreach (var im in itemMasters)
            {
                worksheet.Cells[startRow, 1].Value = startRow - 1;
                worksheet.Cells[startRow, 2].Value = im.ItemCode;
                worksheet.Cells[startRow, 3].Value = im.ItemDescriptionEn;
                worksheet.Cells[startRow, 4].Value = itemDivision.DivisionDescription;
                worksheet.Cells[startRow, 10].Value = im.Id;

                worksheet.Column(10).Hidden = true;

                using (var range = worksheet.Cells[startRow, 1, startRow, 4])
                {
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.Locked = true;
                }

                worksheet.Cells[startRow, 5].Style.Locked = false;

                using (var range = worksheet.Cells[startRow, 1, startRow, 5])
                {
                    range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                }

                startRow++;
            }

            if (startRow > 2)
            {
                var qtyValidation = worksheet.DataValidations.AddDecimalValidation($"E2:E{startRow - 1}");
                qtyValidation.ShowErrorMessage = true;
                qtyValidation.Error = "Only numbers are allowed.";
                qtyValidation.ErrorTitle = "Invalid Quantity";
                qtyValidation.Operator = ExcelDataValidationOperator.between;
                qtyValidation.Formula.Value = 0;
                qtyValidation.Formula2.Value = 100000;
            }

            worksheet.Protection.SetPassword("123");
            worksheet.Protection.AllowSelectLockedCells = false;
            worksheet.Protection.AllowSelectUnlockedCells = true;
            worksheet.Protection.IsProtected = true;

            worksheet.Cells.AutoFitColumns();
            worksheet.View.FreezePanes(2, 1);

            var stream = new MemoryStream();
            await package.SaveAsAsync(stream);
            stream.Position = 0;

            return stream;
        }

        private string GenerateErrorExcel(List<ImportErrorRow> errors, string folderPath)
        {
            var fileName = $"error_stocktake_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            var fullPath = Path.Combine(folderPath, fileName);

            using var workbook = new XLWorkbook();
            var ws = workbook.AddWorksheet("Errors");

            ws.Cell(1, 1).Value = "Row";
            ws.Cell(1, 2).Value = "Item Code";
            ws.Cell(1, 3).Value = "Qty";
            ws.Cell(1, 4).Value = "Error";

            int row = 2;

            foreach (var e in errors)
            {
                ws.Cell(row, 1).Value = e.RowNumber;
                ws.Cell(row, 2).Value = e.ItemCode;
                ws.Cell(row, 3).Value = e.Qty;
                ws.Cell(row, 4).Value = e.ErrorMessage;

                ws.Range(row, 1, row, 4)
                  .Style.Fill.BackgroundColor = XLColor.LightPink;

                row++;
            }

            ws.Columns().AdjustToContents();

            workbook.SaveAs(fullPath);

            return fullPath;
        }

        public async Task<string> UploadStockTakeSubmissionExcel(int planId,IFormFile file)
        {
            var importData = new List<UploadStockTakeSubmissionDto>();
            var errorRows = new List<ImportErrorRow>();

            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Files",
                "ImportLogs",
                "StockTakeSubmission"
            );

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{file.FileName}";
            var fullPath = Path.Combine(folderPath, fileName);

            using (var fileStream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }


            var importLog = new Models.ImportLog
            {
                FileName = file.FileName,
                ImportType = "STOCK_TAKE_SUBMISSION",
                FilePath = fullPath,
                ImportStatus = false,
            };
            _context.ImportLogs.Add(importLog);


            try
            {
                var stockTakePlan = await _context.StockTakePlanHeaders
                    .FirstOrDefaultAsync(x => x.Id == planId);

                if (stockTakePlan == null)
                    throw new NotFoundException($"Stock Take Plan with ID {planId} not found.");

                if (stockTakePlan.Status != "DRAFTED" && stockTakePlan.Status != "EXECUTED")
                    throw new ValidationException("Invalid Stock Take Plan status. Only 'Drafted' or 'Executed' are allowed.");

                using var workbook = new XLWorkbook(fullPath);
                var worksheet = workbook.Worksheet(1);

                var rows = worksheet.RangeUsed().RowsUsed().ToList();

                if (rows.Count <= 1)
                    throw new ValidationException("Excel file contains no data.");

                importLog.TotalRows = rows.Count - 1;


                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];

                    var itemCode = row.Cell(2).GetString()?.Trim();
                    var countedQty = row.Cell(5).GetValue<decimal?>() ?? 0;
                    var itemId = row.Cell(10).GetValue<int?>();

                    if (!itemId.HasValue)
                    {
                        errorRows.Add(new ImportErrorRow
                        {
                            RowNumber = i + 1,
                            ItemCode = itemCode,
                            Qty = countedQty,
                            ErrorMessage = "ItemId missing"
                        });

                        continue;
                    }

                    importData.Add(new UploadStockTakeSubmissionDto
                    {
                        ItemCode = itemCode,
                        ActualQty = countedQty,
                        ItemId = itemId
                    });
                }

                if (errorRows.Any())
                {
                    var errorFile = GenerateErrorExcel(errorRows, folderPath);

                    importLog.ImportStatus = false;
                    importLog.ErrorFilePath = errorFile;

                    await _context.SaveChangesAsync();

                    throw new ValidationException($"Import failed. {errorRows.Count} rows contain errors.");
                }

                var itemIds = importData
                    .Select(x => x.ItemId.Value)
                    .Distinct()
                    .ToList();

                var existingHeader = await _context.StockTakeSubmissionHeaders
                        .FirstOrDefaultAsync(x => x.StockTakePlanId == planId);

                if (existingHeader == null)
                {
                   
                    existingHeader = new StockTakeSubmissionHeader
                    {
                        StockTakePlanId = planId,
                        CompanyId = stockTakePlan.CompanyId,
                        StoreId = stockTakePlan.StoreId
                    };

                    _context.StockTakeSubmissionHeaders.Add(existingHeader);
                }

                var existingDetails = await _context.StockTakeSubmissionDetails
                    .Where(x => x.StockTakePlanId == planId && itemIds.Contains(x.ItemId))
                    .ToListAsync();

                var existingMap = existingDetails.ToDictionary(x => x.ItemId);
                var items = await _context.ItemMasters.Where(x => itemIds.Contains(x.Id)).ToListAsync();


                ////////ADD TO STOCK TAKE PLAN DETAIL START/////////
                var existingPlanDetails = await _context.StockTakePlanDetails
                    .Where(x => x.StockTakePlanId == planId)
                    .ToListAsync();

                var existingDict = existingPlanDetails.ToDictionary(x => x.ItemId);

                // =========================
                // PREPARE LIST
                // =========================
                var insertPlanDetailList = new List<StockTakePlanDetail>();
                ////////ADD TO STOCK TAKE PLAN DETAIL END/////////
                ///

                foreach (var data in importData)
                {
                    var item = items.FirstOrDefault(x => x.Id == data.ItemId);

                    if (existingMap.TryGetValue(data.ItemId.Value, out var existing))
                    {
                        existing.Qty = data.ActualQty ?? 0;
                        existing.StockTakeSubmissionId = existingHeader.Id;
                        existing.DivisionId = item.ItemDivisionId;

                    }
                    else
                    {
                        _context.StockTakeSubmissionDetails.Add(new StockTakeSubmissionDetail
                        {
                            StockTakeSubmissionId = existingHeader.Id, // ⭐ THIS IS WHAT YOU NEED
                            ItemId = data.ItemId.Value,
                            Qty = data.ActualQty ?? 0,
                            StockTakePlanId = planId,
                            DivisionId = item.ItemDivisionId

                        });
                    }


                    if (existingDict.TryGetValue(data.ItemId.Value, out var existingPlan))
                    {
                        // =====================
                        // UPDATE (tracked entity)
                        // =====================
                        existingPlan.ActualCountQty = data.ActualQty ?? 0;
                    }
                    else
                    {
                        // =====================
                        // INSERT (collect only)
                        // =====================
                        insertPlanDetailList.Add(new StockTakePlanDetail
                        {
                            StockTakePlanId = planId,
                            ItemId = data.ItemId.Value,
                            DivisionId = item.ItemDivisionId,
                            ActualCountQty = data.ActualQty ?? 0
                        });
                    }


                }


                // =========================
                // BULK INSERT PLAN DETAIL START
                // =========================
                if (insertPlanDetailList.Any())
                {
                    await _context.StockTakePlanDetails.AddRangeAsync(insertPlanDetailList);
                }

                // =========================
                // BULK INSERT PLAN DETAIL END
                // =========================


                await _context.SaveChangesAsync();

                importLog.ImportStatus = true;
                importLog.SuccessFilePath = fullPath;

                await _context.SaveChangesAsync();

                return "Stock take submission imported successfully.";
            }
            catch (Exception ex)
            {
                importLog.ImportStatus = false;
                importLog.ErrorFilePath = ex.Message;

                await _context.SaveChangesAsync();

                throw;
            }
        }


    }
}

