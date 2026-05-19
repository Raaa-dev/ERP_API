using System.Data;
using System.Numerics;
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
using CMG_Retail_ERP_Service.Repositories.Voucher.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using OfficeOpenXml;
using OfficeOpenXml.DataValidation;
using OfficeOpenXml.Style;
using static Azure.Core.HttpHeader;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;



namespace CMG_Retail_ERP_Service.Repositories.Voucher
{
    public class VoucherRepository : BaseRepository, IVoucherRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public VoucherRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository, IRedisCacheService cacheService, ICurrentUserService currentUserService, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _currentUserService = currentUserService;
            _webHostEnvironment = webHostEnvironment;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, VoucherHeaderFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"voucher_header:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "voucher_header:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<VoucherHeaderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, VoucherHeaderFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<VoucherHeaderReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.VoucherHeaders
                    .Include(x => x.Company)
                    .Include(x => x.CreatedByUser)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.VoucherName).ToLower().Contains(val));
                }

                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }



                if (filter.VoucherId != null)
                {

                    queryable = queryable.Where(x => (x.VoucherId).ToLower().Contains(filter.VoucherId));

                }


                if (filter.VoucherName != null)
                {

                    queryable = queryable.Where(x => (x.VoucherName).ToLower().Contains(filter.VoucherName));

                }


                if (filter.StartDate.HasValue)
                {
                    var start = filter.StartDate?
                        .ToDateTime(TimeOnly.MinValue);

                    queryable = queryable.Where(x =>
                       (!start.HasValue || x.StartDate >= start)
                   );
                }

                if (filter.EndDate.HasValue)
                {
                    var end = filter.EndDate?
                    .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                       (!end.HasValue || x.EndDate <= end)
                   );
                }


                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }

                

                if (filter.CreatedByUserId != null)
                {
                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedByUserId);
                }



                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<VoucherHeaderReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<VoucherHeaderReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<VoucherHeaderReadDto> GetByIdAsync(int id)
        {
            var readDto = new VoucherHeaderReadDto();



            var entity = await _context.VoucherHeaders
                .Include(x => x.Company)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .Include(x => x.VoucherDetails)
                .Include(x => x.VoucherStoreMaps)
                    .ThenInclude(x => x.Store)
                //.ProjectTo<StockTakePlanDivisionMapReadDto>(_mapper.ConfigurationProvider)

                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Voucher with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<VoucherHeaderReadDto>(entity);



            }
            catch (Exception e)
            {

                throw;
            }

            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(VoucherHeaderWriteDto dto)
        {



            // ==========================
            // STORE MAP VALIDATION
            // ==========================
            //    if (dto.VoucherStoreMaps == null || !dto.VoucherStoreMaps.Any())
            //    {
            //        throw new ValidationException("At least one store mapping is required.");
            //    }


            //    var requestedStoreIds = dto.VoucherStoreMaps
            //        .Select(x => x.StoreId)
            //        .Distinct()
            //        .ToList();


            //    var stores = await _context.StoreMasters
            //            .Where(x => requestedStoreIds.Contains(x.Id))
            //            .ToListAsync();


            //    if (!stores.Any())
            //        throw new NotFoundException("Store not found.");

            //    if (dto.VoucherStoreMaps != null && dto.VoucherStoreMaps.Any())
            //    {
            //        foreach (var ccs in dto.VoucherStoreMaps)
            //        {
            //            var store = stores.FirstOrDefault(x => x.Id == ccs.StoreId);

            //            if (store == null)
            //                throw new NotFoundException($"Store with ID {ccs.StoreId} not found.");
            //        }

            //    }



        }


        public async Task<VoucherHeaderReadDto> CreateAsync(VoucherHeaderWriteDto dto)
        {
            await ValidateCreateDto(dto);

            var payload = _mapper.Map<Models.VoucherHeader>(dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // ===============================
                // STORE → COMPANY
                // ===============================
                var requestedStoreIds = dto.VoucherStoreMaps
                    .Select(x => x.StoreId)
                    .Distinct()
                    .ToList();

                var stores = await _context.StoreMasters
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();

                var storeMaster = stores.FirstOrDefault();
                if (storeMaster == null)
                    throw new NotFoundException("Store not found.");

                payload.CompanyId = storeMaster.CompanyId;
                payload.IsActive = true;

                // ===============================
                // CREATE HEADER FIRST
                // ===============================
                var masterEntry = await _context.VoucherHeaders.AddAsync(payload);
                await _context.SaveChangesAsync();

                var voucherHeaderId = masterEntry.Entity.Id;

                // ===============================
                // STORE MAP
                // ===============================
                if (dto.VoucherStoreMaps != null && dto.VoucherStoreMaps.Any())
                {
                    var storeMaps = dto.VoucherStoreMaps
                        .Select(x => new VoucherStoreMap
                        {
                            VoucherId = voucherHeaderId,
                            StoreId = x.StoreId
                        })
                        .ToList();

                    await _context.VoucherStoreMaps.AddRangeAsync(storeMaps);
                }

              

                await _context.SaveChangesAsync();

                // ===============================
                // CLEAR CACHE
                // ===============================
                const string ListCachePrefix = "voucher_header:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

            return await GetByIdAsync(payload.Id);
        }


        private async Task ValidateUpdateDto(int id, VoucherHeaderUpdateDto dto)
        {
            //var voucher = await _context.VoucherHeaders.FirstOrDefaultAsync(x => x.Id == id);
            //if (voucher == null)
            //    throw new NotFoundException($"Voucher with ID {id} not found.");

            //if (dto.VoucherStoreMaps == null || !dto.VoucherStoreMaps.Any())
            //    throw new ValidationException("At least one store mapping is required.");

            //var requestedStoreIds = dto.VoucherStoreMaps
            //    .Select(x => x.StoreId)
            //    .Distinct()
            //    .ToList();

            //var stores = await _context.StoreMasters
            //    .Where(x => requestedStoreIds.Contains(x.Id))
            //    .ToListAsync();

            //if (!stores.Any())
            //    throw new NotFoundException("Store not found.");

            //foreach (var storeMap in dto.VoucherStoreMaps)
            //{
            //    var store = stores.FirstOrDefault(x => x.Id == storeMap.StoreId);
            //    if (store == null)
            //        throw new NotFoundException($"Store with ID {storeMap.StoreId} not found.");
            //}
        }
        public async Task<VoucherHeaderReadDto> UpdateAsync(int id, VoucherHeaderUpdateDto dto)
        {
            //await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                var payload = await _context.VoucherHeaders
                    .Include(x => x.VoucherStoreMaps)
                    .Include(x => x.VoucherDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Voucher with ID {id} not found.");

                if (payload.Status != "ISSUED")
                    throw new ValidationException("Invalid Coupon status. Only 'ISSUED' are allowed.");

                // ===============================
                // STORE → COMPANY
                // ===============================
                var requestedStoreIds = dto.VoucherStoreMaps
                    .Select(x => x.StoreId)
                    .Distinct()
                    .ToList();

                var stores = await _context.StoreMasters
                    .Where(x => requestedStoreIds.Contains(x.Id))
                    .ToListAsync();

                var storeMaster = stores.FirstOrDefault();
                if (storeMaster == null)
                    throw new NotFoundException("Store not found.");

                payload.CompanyId = storeMaster.CompanyId;

                // ===============================
                // UPDATE HEADER
                // ===============================
                _mapper.Map(dto, payload);

                // ===============================
                // REPLACE STORE MAPS
                // ===============================
                if (payload.VoucherStoreMaps != null && payload.VoucherStoreMaps.Any())
                {
                    _context.VoucherStoreMaps.RemoveRange(payload.VoucherStoreMaps);
                }

                if (dto.VoucherStoreMaps != null && dto.VoucherStoreMaps.Any())
                {
                    var storeMaps = dto.VoucherStoreMaps
                        .Select(x => new VoucherStoreMap
                        {
                            VoucherId = payload.Id,
                            StoreId = x.StoreId
                        })
                        .ToList();

                    await _context.VoucherStoreMaps.AddRangeAsync(storeMaps);
                }

               
                await _context.SaveChangesAsync();

                // ===============================
                // CLEAR CACHE
                // ===============================
                const string ListCachePrefix = "voucher_header:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

            return await GetByIdAsync(id);
        }

       

        public async Task<Stream> DownloadVoucherTemplate()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Files", "Template", "VoucherTemplate.xlsx");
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
            worksheet.Cells[1, 1].Value = "Voucher Number";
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
            validation.ErrorTitle = "Invalid Voucher Number";
            validation.Error = "Voucher Number must not contain spaces and must be ≤ 100 characters.";

            validation.ShowInputMessage = true;
            validation.PromptTitle = "Voucher Number";
            validation.Prompt = "Enter voucher number without spaces. Max 100 characters.";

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

        public async Task<string> UploadVoucherExcel(int voucherId, IFormFile file)
        {
            var importData = new List<UploadVoucherDto>();
            var errorRows = new List<ImportErrorRow>();

            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Files",
                "ImportLogs",
                "Voucher"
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
                ImportType = "VOUCHER",
                FilePath = fullPath,
                ImportStatus = false,
            };
            _context.ImportLogs.Add(importLog);


            try
            {
                var voucher = await _context.VoucherHeaders
                    .FirstOrDefaultAsync(x => x.Id == voucherId);

                if (voucher == null)
                    throw new NotFoundException($"Voucher with ID {voucherId} not found.");

                if (voucher.Status != "ISSUED")
                    throw new ValidationException("Invalid Coupon status. Only 'ISSUED' are allowed.");


                using var workbook = new XLWorkbook(fullPath);
                var worksheet = workbook.Worksheet(1);

                var rows = worksheet.RangeUsed().RowsUsed().ToList();

                if (rows.Count <= 1)
                    throw new ValidationException("Excel file contains no data.");

                importLog.TotalRows = rows.Count - 1;


                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];

                    var voucherNumber = row.Cell(1).GetString()?.Trim();
                    


                    importData.Add(new UploadVoucherDto
                    {
                        VoucherNumber = voucherNumber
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
               

                var existingDetails = await _context.VoucherDetails
                    .Where(x => x.VoucherId == voucherId)
                    .ToListAsync();

                var voucherNumberList = importData.Select(x => x.VoucherNumber).Distinct().ToList();


                var toRemoveDetails = await _context.VoucherDetails
                    .Where(x => x.VoucherId == voucherId)
                    .Where(x => !voucherNumberList.Contains(x.VoucherNumber)).ToListAsync();

                _context.VoucherDetails.RemoveRange(toRemoveDetails);


                // =========================
                // PREPARE LIST
                // =========================
                var insertVoucherDetailList = new List<VoucherDetail>();
                ////////ADD TO STOCK TAKE PLAN DETAIL END/////////
                ///


                foreach (var data in importData)
                {
                    var voucherExist = existingDetails.FirstOrDefault(x => x.VoucherNumber == data.VoucherNumber);

                    if (voucherExist == null)
                    {
                        insertVoucherDetailList.Add(new VoucherDetail
                        {
                            VoucherId = voucherId,
                            VoucherNumber = data.VoucherNumber
                        });
                    }
                }

                // =========================
                // BULK INSERT COUPON DETAIL START
                // =========================
                if (insertVoucherDetailList.Any())
                {
                    await _context.VoucherDetails.AddRangeAsync(insertVoucherDetailList);
                }

                // =========================
                // BULK INSERT PLAN DETAIL END
                // =========================


                await _context.SaveChangesAsync();

                importLog.ImportStatus = true;
                importLog.SuccessFilePath = fullPath;

                await _context.SaveChangesAsync();

                return "Voucher imported successfully.";
            }
            catch (Exception ex)
            {
                importLog.ImportStatus = false;
                importLog.ErrorFilePath = ex.Message;

                await _context.SaveChangesAsync();

                throw;
            }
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


    }
}

