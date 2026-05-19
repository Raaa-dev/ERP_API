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
using CMG_Retail_ERP_Service.Repositories.ItemGroup;
using CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.PriceChange.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Office;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using ClosedXML.Excel;
using CMG_Retail_ERP_Service.Repositories.StockTakeSubmission.Dto;
using System.Linq;


namespace CMG_Retail_ERP_Service.Repositories.PriceChange
{
    public class ItemGroupRepository : BaseRepository, IItemGroupRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IFileLocationRepository _fileLocationRepository;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public ItemGroupRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
            IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository,
            IRedisCacheService cacheService, IWebHostEnvironment webHostEnvironment,
            IFileLocationRepository fileLocationRepository)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _webHostEnvironment = webHostEnvironment;
            _fileLocationRepository = fileLocationRepository;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, ItemGroupFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"item_group:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "item_group:list:" + Convert.ToHexString(hashBytes);
            }
        }


        public async Task<PagedResponse<IEnumerable<ItemGroupReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ItemGroupFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<ItemGroupReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.ItemGroupHeaders
                    .Include(x => x.CreatedByUser)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.ItemGroupName).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }



                if (filter.ItemGroupId != null)
                {

                    queryable = queryable.Where(x => (x.ItemGroupId).ToLower().Contains(filter.ItemGroupId));

                }


                if (filter.ItemGroupName != null)
                {

                    queryable = queryable.Where(x => (x.ItemGroupName).ToLower().Contains(filter.ItemGroupName));

                }


               

                if (filter.CreatedByUserId != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedByUserId);
                }



                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<ItemGroupReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<ItemGroupReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<ItemGroupReadDto> GetByIdAsync(int id)
        {
            var readDto = new ItemGroupReadDto();

            var entity = await _context.ItemGroupHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.ItemGroupDetails)
                        .ThenInclude(x => x.Item)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Item Group with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<ItemGroupReadDto>(entity);


            }
            catch (Exception e)
            {

                throw;
            }



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(ItemGroupWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================


            if (dto.ItemGroupDetails == null || !dto.ItemGroupDetails.Any())
            {
                throw new ValidationException("At least one detail is required.");
            }

            var requestedItemIds = dto.ItemGroupDetails
                .Select(x => x.ItemId)
                .Distinct()
                .ToList();


            var itemMasters = await _context.ItemMasters
                    .Where(x => requestedItemIds.Contains(x.Id))
                    .ToListAsync();

            if (!itemMasters.Any())
            {
                throw new NotFoundException("Item master not found.");
            }

            if (dto.ItemGroupDetails != null && dto.ItemGroupDetails.Any())
            {
                foreach (var ccd in dto.ItemGroupDetails)
                {
                    var item = itemMasters.FirstOrDefault(x => x.Id == ccd.ItemId);

                    if (item == null)
                        throw new NotFoundException($"Item with ID {ccd.ItemId} not found.");

                }
            }







        }



        public async Task<ItemGroupReadDto> CreateAsync(ItemGroupWriteDto dto)
        {
            await ValidateCreateDto(dto);

            var payload = _mapper.Map<Models.ItemGroupHeader>(dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // ===============================
                // ADD HEADER
                // ===============================

                payload.IsActive = true;

                _context.ItemGroupHeaders.Add(payload);
                await _context.SaveChangesAsync(); // ✅ get Id

                // ===============================
                // DETAILS
                // ===============================
                var requestedItemIds = dto.ItemGroupDetails
                    .Select(x => x.ItemId)
                    .Distinct()
                    .ToList();

                var itemMasters = await _context.ItemMasters
                    .Where(x => requestedItemIds.Contains(x.Id))
                    .ToListAsync();

                var details = dto.ItemGroupDetails
                    .Select(x =>
                    {
                        var item = itemMasters.FirstOrDefault(i => i.Id == x.ItemId);
                        if (item == null)
                            throw new NotFoundException($"Item Master with ID {x.ItemId} not found.");

                        return new ItemGroupDetail
                        {
                            ItemId = x.ItemId,
                            ItemGroupId = payload.Id
                        };
                    }).ToList();

                await _context.ItemGroupDetails.AddRangeAsync(details); // ✅ IMPORTANT

                await _context.SaveChangesAsync();

                // ===============================
                // CACHE
                // ===============================
                await _cacheService.DeleteByPrefixAsync("item_group:list:*");

                await _cacheService.SetObjectAsync(
                    $"item_group:{payload.Id}",
                    _mapper.Map<ItemGroupReadDto>(payload),
                    TimeSpan.FromSeconds(1)
                );
            });

            return await GetByIdAsync(payload.Id);
        }




        private async Task ValidateUpdateDto(int id, ItemGroupUpdateDto dto)
        {

 
          

            if (dto.ItemGroupDetails == null || !dto.ItemGroupDetails.Any())
            {
                throw new ValidationException("At least one detail is required.");
            }

            var requestedItemIds = dto.ItemGroupDetails
                .Select(x => x.ItemId)
                .Distinct()
                .ToList();


            var itemMasters = await _context.ItemMasters
                    .Where(x => requestedItemIds.Contains(x.Id))
                    .ToListAsync();

            if (!itemMasters.Any())
            {
                throw new NotFoundException("Item master not found.");
            }

            if (dto.ItemGroupDetails != null && dto.ItemGroupDetails.Any())
            {
                foreach (var ccd in dto.ItemGroupDetails)
                {
                    var item = itemMasters.FirstOrDefault(x => x.Id == ccd.ItemId);

                    if (item == null)
                        throw new NotFoundException($"Item with ID {ccd.ItemId} not found.");




                }
            }






        }

        public async Task<ItemGroupReadDto> UpdateAsync(int id, ItemGroupUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.ItemGroupHeaders
                    .Include(x => x.ItemGroupDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Item Group with ID {id} not found");


                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


                // ============================
                // 3️⃣ REMOVE deleted items
                // ============================
                if (dto.ItemGroupDetails == null || !dto.ItemGroupDetails.Any())
                {
                    throw new ValidationException("At least one detail is required.");
                }


                // DTO is the source of truth
                var dtoItemIds = dto.ItemGroupDetails
                    .Select(x => x.ItemId)
                    .ToHashSet();


                // Get tracked children from payload
                var toRemoveDetail = payload.ItemGroupDetails
                    .Where(x => !dtoItemIds.Contains(x.ItemId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.ItemGroupDetails.RemoveRange(toRemoveDetail);



                var itemMasters = await _context.ItemMasters
                    .Include(x => x.ItemSupplierPrimary)
                    .Where(x => dtoItemIds.Contains(x.Id))
                    .ToListAsync();





                var requestedItemIds = dto.ItemGroupDetails.Select(x => x.ItemId).Distinct().ToList();



                foreach (var dtoDetail in dto.ItemGroupDetails)
                {
                    var itemMaster = itemMasters.FirstOrDefault(x => x.Id == dtoDetail.ItemId);
                    if (itemMaster == null)
                    {
                        throw new NotFoundException($"Item Master with ID {dtoDetail.ItemId} not found.");

                    }


                    var existing = payload.ItemGroupDetails
                        .FirstOrDefault(x => x.ItemId == dtoDetail.ItemId);



                    decimal currentPrice = itemMaster.OutletPrice?.PriceExcTax2dp ?? 0;
                    decimal wholesalePrice = itemMaster.WholesalePrice?.PriceExcTax2dp ?? 0;
                    decimal deliveryMartPrice = itemMaster.DeliveryMartPrice?.PriceExcTax2dp ?? 0;



                    if (existing != null)
                    {

                    
                    }
                    else
                    {
                        // INSERT
                        payload.ItemGroupDetails.Add(new ItemGroupDetail
                        {
                            ItemId = dtoDetail.ItemId,

                         

                        });
                    }
                }

                if (payload.ItemGroupDetails.Count() <= 0)
                {
                    throw new NotFoundException($"Item Group details is required.");
                }

                
                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("item_group:list:*");
            });

            return await GetByIdAsync(id);
        }



        public async Task<Stream> DownloadItemGroupTemplate()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Files", "Template", "ItemGroupTemplate.xlsx");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(new FileInfo(filePath));

            var worksheet = package.Workbook.Worksheets[0];
            if (worksheet == null)
                throw new InvalidOperationException("The required worksheet was not found.");

            const int maxRows = 5000;

            // Clear old data
            if (worksheet.Dimension != null)
            {
                worksheet.Cells.Clear();
            }

            // Header
            worksheet.Cells[1, 1].Value = "Item Code";
            worksheet.Cells[1, 1].Style.Font.Bold = true;

            // Lock all cells first
            worksheet.Cells.Style.Locked = true;

            // Unlock input area only
            var inputRange = worksheet.Cells[$"A2:A{maxRows}"];
            inputRange.Style.Locked = false;

            // Force text format
            inputRange.Style.Numberformat.Format = "@";

            // Border for visible input area
            using (var range = worksheet.Cells[$"A1:A{maxRows}"])
            {
                range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }

            // Clear old validations
            worksheet.DataValidations.Clear();

            // Custom validation: no space + max 100 chars
            var validation = worksheet.DataValidations.AddCustomValidation($"A2:A{maxRows}");
            validation.ShowErrorMessage = true;
            validation.ErrorTitle = "Invalid Item Code";
            validation.Error = "Item Code must not contain spaces and must be ≤ 100 characters.";

            validation.ShowInputMessage = true;
            validation.PromptTitle = "Item Code";
            validation.Prompt = "Enter Item number without spaces. Max 100 characters.";

            // Formula: no space + length <= 100
            validation.Formula.ExcelFormula = @"AND(LEN(A2)<=100,ISERROR(FIND("" "",A2)))";

            // Optional: make other columns narrow / hidden if only column A is needed
            for (int col = 2; col <= 20; col++)
            {
                worksheet.Column(col).Hidden = true;
            }

            // Protect sheet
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

        private string GenerateErrorExcel(List<ImportItemGroupErrorRow> errors, string folderPath)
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
                ws.Cell(row, 4).Value = e.ErrorMessage;

                ws.Range(row, 1, row, 4)
                  .Style.Fill.BackgroundColor = XLColor.LightPink;

                row++;
            }

            ws.Columns().AdjustToContents();

            workbook.SaveAs(fullPath);

            return fullPath;
        }

        public async Task<string> UploadItemGroupExcel(int itemGroupId, IFormFile file)
        {
            var importData = new List<UploadItemGroupDto>();
            var errorRows = new List<ImportItemGroupErrorRow>();

            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Files",
                "ImportLogs",
                "ItemGroup"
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
                ImportType = "ITEM_GROUP",
                FilePath = fullPath,
                ImportStatus = false,
            };
            _context.ImportLogs.Add(importLog);

            try
            {
                // 1. Validate ItemGroup exists
                var itemGroup = await _context.ItemGroupHeaders
                    .FirstOrDefaultAsync(x => x.Id == itemGroupId);

                if (itemGroup == null)
                    throw new NotFoundException($"Item Group with ID {itemGroupId} not found.");

                // 2. Read Excel
                using var workbook = new XLWorkbook(fullPath);
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed()?.RowsUsed().ToList();

                if (rows == null || rows.Count <= 1)
                    throw new ValidationException("Excel file contains no data.");

                importLog.TotalRows = rows.Count - 1;

                // 3. Collect all ItemCodes from Excel (skip header row)
                var itemCodesFromExcel = new List<string>();
                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];
                    // ✅ Column A = column 1 (your template only has Item Code in col A)
                    var itemCode = row.Cell(1).GetString()?.Trim();

                    if (string.IsNullOrWhiteSpace(itemCode))
                        continue;

                    itemCodesFromExcel.Add(itemCode);
                }

                if (!itemCodesFromExcel.Any())
                    throw new ValidationException("No valid Item Codes found in the file.");

                // 4. Lookup all ItemMaster records by ItemCode in one query
                var distinctItemCodes = itemCodesFromExcel.Distinct().ToList();

                var itemMasterList = await _context.ItemMasters
                    .Where(x => distinctItemCodes.Contains(x.ItemCode))
                    .Select(x => new { x.Id, x.ItemCode })
                    .ToListAsync();

                var itemMasterLookup = itemMasterList.ToDictionary(x => x.ItemCode, x => x.Id);

                // 5. Validate each row — check if ItemCode exists in ItemMaster
                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];
                    var itemCode = row.Cell(1).GetString()?.Trim();

                    if (string.IsNullOrWhiteSpace(itemCode))
                        continue;

                    if (!itemMasterLookup.ContainsKey(itemCode))
                    {
                        errorRows.Add(new ImportItemGroupErrorRow
                        {
                            RowNumber = i + 1,
                            ItemCode = itemCode,
                            ErrorMessage = $"Item Code '{itemCode}' not found in Item Master."
                        });
                    }
                    else
                    {
                        importData.Add(new UploadItemGroupDto
                        {
                            ItemCode = itemCode
                        });
                    }
                }

                // 6. If any errors, stop and return error file
                if (errorRows.Any())
                {
                    var errorFile = GenerateErrorExcel(errorRows, folderPath);
                    importLog.ImportStatus = false;
                    importLog.ErrorFilePath = errorFile;
                    await _context.SaveChangesAsync();
                    throw new ValidationException($"Import failed. {errorRows.Count} rows contain errors.");
                }

                // 7. Get valid itemIds to upsert into ItemGroupDetail
                var importedItemIds = importData
                    .Select(x => itemMasterLookup[x.ItemCode])
                    .Distinct()
                    .ToList();

                // 8. Get existing ItemGroupDetails for this group
                var existingDetails = await _context.ItemGroupDetails
                    .Where(x => x.ItemGroupId == itemGroupId)
                    .ToListAsync();

                // 9. Remove details that are no longer in the new import
                var toRemove = existingDetails
                    .Where(x => !importedItemIds.Contains(x.ItemId))
                    .ToList();

                if (toRemove.Any())
                    _context.ItemGroupDetails.RemoveRange(toRemove);

                // 10. Add new details that don't exist yet
                var existingItemIds = existingDetails.Select(x => x.ItemId).ToHashSet();

                var toInsert = importedItemIds
                    .Where(itemId => !existingItemIds.Contains(itemId))
                    .Select(itemId => new Models.ItemGroupDetail
                    {
                        ItemGroupId = itemGroupId,
                        ItemId = itemId
                    })
                    .ToList();

                if (toInsert.Any())
                    await _context.ItemGroupDetails.AddRangeAsync(toInsert);

                // 11. Save all changes
                await _context.SaveChangesAsync();

                importLog.ImportStatus = true;
                importLog.SuccessFilePath = fullPath;
                await _context.SaveChangesAsync();

                return "ItemGroup imported successfully.";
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

