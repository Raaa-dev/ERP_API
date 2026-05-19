using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using ClosedXML.Excel;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ImportLog.Dto;
using CMG_Retail_ERP_Service.Repositories.RebateCodeMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.RebateUpload.Dto;
using CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment.Dto;
using CMG_Retail_ERP_Service.Repositories.StockTakeSubmission.Dto;
using CMG_Retail_ERP_Service.Repositories.StoreTransferVariance.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace CMG_Retail_ERP_Service.Repositories.RebateUpload
{
    public class RebateUploadRepository : BaseRepository, IRebateUploadRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        protected override DbContext Context => _context;

        public RebateUploadRepository(
            RetailErpContext context,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository,
            IRedisCacheService cacheService,
            IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _webHostEnvironment = webHostEnvironment;
        }

        private string CreateCacheKey(string? search, PaginationFilter pageFilter, RebateUploadFilterDto filter)
        {
            var input =
                $"rebate_upload:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "rebate_upload:list:" + Convert.ToHexString(hash);
        }


        public async Task<PagedResponse<IEnumerable<ImportLogReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            RebateUploadFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse =
                    await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<ImportLogReadDto>>>(
                        cacheKey);

                if (cachedResponse != null)
                    return cachedResponse;

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

                var queryable = RelationalQueryableExtensions
                    .AsSplitQuery(_context.ImportLogs) // Recommended for heavy includes
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.ImportType == "REBATE")
                    .AsNoTracking().AsQueryable();

                // ✅ SEARCH
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.Trim().ToLower();

                    queryable = queryable.Where(x =>
                        x.FileName.ToLower().Contains(search));
                }

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.ImportStatus == filter.Status);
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

                // =========================
                // PAGINATION
                // =========================

                var totalRecord = await queryable.CountAsync();

                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery()
                    .ToListAsync();

                var result = _mapper.Map<IEnumerable<ImportLogReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<ImportLogReadDto>(
                    result,
                    pageFilter,
                    totalRecord,
                    _uriRepository,
                    route ?? "");

                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromMinutes(5));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<Stream> DownloadTemplate()
        {
            var filePath = Path.Combine(_webHostEnvironment.ContentRootPath, "Files", "Template",
                "RebateTemplate.xlsx");

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Template file not found: {filePath}");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(new FileInfo(filePath));

            var worksheet = package.Workbook.Worksheets[0];
            if (worksheet == null)
                throw new InvalidOperationException("The required worksheet was not found in the template.");

            var stream = new MemoryStream();
            await package.SaveAsAsync(stream);
            stream.Position = 0;

            return stream;
        }

        public async Task<(Stream Stream, string FileName)> DownloadSuccessFile(int importLogId)
        {
            var importLog = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLogId);
            var filePath = importLog?.SuccessFilePath;
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException($"Success file not found for import log ID {importLogId}.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(new FileInfo(filePath));

            var stream = new MemoryStream();
            await package.SaveAsAsync(stream);
            stream.Position = 0;

            var fileName = filePath.Split(['\\', '/'], StringSplitOptions.RemoveEmptyEntries).Last();

            return (stream, fileName);
        }

        public async Task<(Stream Stream, string FileName)> DownloadErrorFile(int importLogId)
        {
            var importLog = await _context.ImportLogs.FirstOrDefaultAsync(x => x.Id == importLogId);
            var filePath = importLog?.ErrorFilePath;
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException($"Error file not found for import log ID {importLogId}.");

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage(new FileInfo(filePath));

            var stream = new MemoryStream();
            await package.SaveAsAsync(stream);
            stream.Position = 0;
            var fileName = filePath.Split(['\\', '/'], StringSplitOptions.RemoveEmptyEntries).Last();

            return (stream, fileName);
        }

        private string GenerateErrorExcel(List<UploadRebateErrorDto> errors, string folderPath)
        {
            var fileName = $"error_rebate_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            var fullPath = Path.Combine(folderPath, fileName);

            using var workbook = new XLWorkbook();
            var ws = workbook.AddWorksheet("Errors");

            ws.Cell(1, 1).Value = "Row";
            ws.Cell(1, 2).Value = "Store";
            ws.Cell(1, 3).Value = "Supplier";
            ws.Cell(1, 4).Value = "Supplier Contract";
            ws.Cell(1, 5).Value = "Rebate Period Type";
            ws.Cell(1, 6).Value = "Rebate Code";
            ws.Cell(1, 7).Value = "Period";
            ws.Cell(1, 8).Value = "Item Group";
            ws.Cell(1, 9).Value = "Net Purchase";
            ws.Cell(1, 10).Value = "Rebate Amount without Tax";
            ws.Cell(1, 11).Value = "Ref. Invoice Number";
            ws.Cell(1, 12).Value = "Error";


            int row = 2;

            foreach (var e in errors)
            {
                ws.Cell(row, 1).Value = e.RowNumber;
                ws.Cell(row, 2).Value = e.Upload.StoreCode;
                ws.Cell(row, 3).Value = e.Upload.SupplierCode;
                ws.Cell(row, 4).Value = e.Upload.SupplierContractCode;
                ws.Cell(row, 5).Value = e.Upload.RebatePeriodType;
                ws.Cell(row, 6).Value = e.Upload.RebateCode;
                ws.Cell(row, 7).Value = e.Upload.Period;
                ws.Cell(row, 8).Value = e.Upload.ItemGroup;
                ws.Cell(row, 9).Value = e.Upload.NetPurchase;
                ws.Cell(row, 10).Value = e.Upload.RebateAmountWithoutTax;
                ws.Cell(row, 11).Value = e.Upload.RefInvoiceNumber;
                ws.Cell(row, 12).Value = e.ErrorMessage;


                ws.Range(row, 1, row, 12)
                    .Style.Fill.BackgroundColor = XLColor.LightPink;

                row++;
            }

            ws.Columns().AdjustToContents();

            workbook.SaveAs(fullPath);

            return fullPath;
        }

        public async Task<string> UploadRebateExcel(IFormFile file)
        {
            var importData = new List<UploadRebateDto>();
            var errorRows = new List<UploadRebateErrorDto>();

            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Files",
                "ImportLogs",
                "Rebate"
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
                FileName = file.FileName, ImportType = "REBATE", FilePath = fullPath, ImportStatus = false,
            };
            await _context.ImportLogs.AddAsync(importLog);

            var suppliers = _context.SupplierMasters.Include(x => x.CustomerMasters).Where(x => x.IsActive)
                .Select(x => new { x.Id, x.SupplierCode, x.CustomerMasters })
                .ToHashSet();
            var contracts = _context.SupplierContractMasters.Where(x => x.IsActive).Include(x => x.Supplier)
                .Select(x => new { x.Id, x.ContractCode, x.Supplier.SupplierCode })
                .ToHashSet();
            var stores = _context.StoreMasters.Where(x => x.IsActive)
                .Select(x => new { x.Id, x.StoreCode, x.CompanyId }).ToHashSet();
            var rebates = _context.RebateCodeMasters.Where(x => x.IsActive).Select(x => new { x.Id, x.RebateCode })
                .ToHashSet();
            var divisions = _context.ItemDivisions.Where(x => x.IsActive).Select(x => new { x.Id, x.DivisionCode })
                .ToHashSet();

            var customers = _context.CustomerMasters.Where(x => x.IsActive && x.CustomerType == "SUPPLIER_REBATE")
                .Select(x => new
                {
                    x.Id, x.Supplier!.SupplierCode, SupplierContractCode = x.SupplierContract!.ContractCode
                })
                .ToHashSet();

            var invoiceNumbers = _context.SupplierRebates.Where(x =>
                    x.RebateAmountWithoutTax >= 0 && string.IsNullOrWhiteSpace(x.RefInvoiceNumber) && !string.IsNullOrWhiteSpace(x.InvoiceNumber))
                .Select(x => x.InvoiceNumber!).ToHashSet();

            try
            {
                using var workbook = new XLWorkbook(fullPath);
                var worksheet = workbook.Worksheet(1);

                var rows = worksheet.RangeUsed().RowsUsed().ToList();

                if (rows.Count <= 1)
                    throw new ValidationException("Excel file contains no data.");

                importLog.TotalRows = rows.Count - 1;

                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];

                    var storeCode = row.Cell(1).GetString()?.Trim();
                    var supplierCode = row.Cell(2).GetString()?.Trim();
                    var supplierContractCode = row.Cell(3).GetString()?.Trim();
                    var periodType = row.Cell(4).GetString()?.Trim();
                    var rebateCode = row.Cell(5).GetString()?.Trim();
                    var period = row.Cell(6).GetString()?.Trim();
                    var itemGroup = row.Cell(7).GetString()?.Trim();
                    var netPurchase = row.Cell(8).GetValue<decimal?>();
                    var rebateAmount = row.Cell(9).GetValue<decimal?>();
                    var refInvoiceNumber = row.Cell(10).GetString()?.Trim();

                    var uploadRebate = new UploadRebateDto()
                    {
                        SupplierCode = supplierCode,
                        SupplierContractCode = supplierContractCode,
                        StoreCode = storeCode,
                        RebateCode = rebateCode,
                        RebatePeriodType = periodType,
                        Period = period,
                        ItemGroup = itemGroup,
                        NetPurchase = netPurchase,
                        RebateAmountWithoutTax = rebateAmount,
                        RefInvoiceNumber = refInvoiceNumber
                    };

                    var mandatoryFields = new Dictionary<string, (string? value, bool mandatory)>
                    {
                        { "Store", (uploadRebate.StoreCode, true) },
                        { "Supplier", (uploadRebate.SupplierCode, true) },
                        { "Supplier Contract", (uploadRebate.SupplierContractCode, true) },
                        { "Rebate Period Type", (uploadRebate.RebatePeriodType, true) },
                        { "Rebate Code", (uploadRebate.RebateCode, true) },
                        { "Item Group", (uploadRebate.ItemGroup, true) },
                        { "Rebate Amount without Tax", (uploadRebate.RebateAmountWithoutTax?.ToString(), true) },
                        {
                            "Ref. Invoice Number",
                            (uploadRebate.RefInvoiceNumber, uploadRebate.RebateAmountWithoutTax < 0)
                        }
                    };

                    var mandatoryFieldErrors = new List<string>();

                    foreach (var field in mandatoryFields)
                    {
                        if (field.Value.mandatory && string.IsNullOrWhiteSpace(field.Value.value))
                        {
                            mandatoryFieldErrors.Add($"{field.Key} is required.");
                        }
                    }

                    if (mandatoryFieldErrors.Any())
                    {
                        errorRows.Add(new UploadRebateErrorDto
                        {
                            RowNumber = i + 1,
                            Upload = uploadRebate,
                            ErrorMessage = string.Join(" ", mandatoryFieldErrors)
                        });
                        continue;
                    }

                    if (suppliers.All(x => x.SupplierCode != uploadRebate.SupplierCode))
                    {
                        errorRows.Add(new UploadRebateErrorDto
                        {
                            RowNumber = i + 1,
                            Upload = uploadRebate,
                            ErrorMessage = $"Supplier ID {uploadRebate.SupplierCode} does not exist."
                        });
                        continue;
                    }

                    var supplier = suppliers.First(x => x.SupplierCode == uploadRebate.SupplierCode);
                    if (supplier.CustomerMasters.Count == 0 || supplier.CustomerMasters.All(x => !x.IsActive))
                    {
                        errorRows.Add(new UploadRebateErrorDto
                        {
                            RowNumber = i + 1,
                            Upload = uploadRebate,
                            ErrorMessage =
                                $"Supplier {uploadRebate.SupplierCode} is not linked to any active customer."
                        });
                        continue;
                    }

                    if (supplier.CustomerMasters.All(x => x.CustomerType != "SUPPLIER_REBATE"))
                    {
                        errorRows.Add(new UploadRebateErrorDto
                        {
                            RowNumber = i + 1,
                            Upload = uploadRebate,
                            ErrorMessage =
                                $"Supplier {uploadRebate.SupplierCode} customer type is not SUPPLIER_REBATE."
                        });
                    }

                    if (contracts.All(x => x.ContractCode != uploadRebate.SupplierContractCode))
                    {
                        errorRows.Add(new UploadRebateErrorDto
                        {
                            RowNumber = i + 1,
                            Upload = uploadRebate,
                            ErrorMessage =
                                $"Supplier Contract Code {uploadRebate.SupplierContractCode} does not exist."
                        });
                        continue;
                    }

                    if (contracts.All(x =>
                            x.ContractCode != uploadRebate.SupplierContractCode &&
                            x.SupplierCode == uploadRebate.SupplierCode))
                    {
                        errorRows.Add(new UploadRebateErrorDto
                        {
                            RowNumber = i + 1,
                            Upload = uploadRebate,
                            ErrorMessage =
                                $"Supplier Contract Code {uploadRebate.SupplierContractCode} does not exist for Supplier {uploadRebate.SupplierCode}."
                        });
                        continue;
                    }

                    if (stores.All(x => x.StoreCode != uploadRebate.StoreCode))
                    {
                        errorRows.Add(new UploadRebateErrorDto
                        {
                            RowNumber = i + 1,
                            Upload = uploadRebate,
                            ErrorMessage = $"Store Code {uploadRebate.StoreCode} does not exist."
                        });
                        continue;
                    }

                    if (rebates.All(x => x.RebateCode != uploadRebate.RebateCode))
                    {
                        errorRows.Add(new UploadRebateErrorDto
                        {
                            RowNumber = i + 1,
                            Upload = uploadRebate,
                            ErrorMessage = $"Rebate Code {uploadRebate.RebateCode} does not exist."
                        });
                        continue;
                    }

                    if (divisions.All(x => x.DivisionCode != uploadRebate.ItemGroup))
                    {
                        errorRows.Add(new UploadRebateErrorDto
                        {
                            RowNumber = i + 1,
                            Upload = uploadRebate,
                            ErrorMessage = $"Item Group {uploadRebate.ItemGroup} does not exist."
                        });
                        continue;
                    }

                    if (customers.All(x =>
                            x.SupplierCode != uploadRebate.SupplierCode &&
                            x.SupplierContractCode != uploadRebate.SupplierContractCode))
                    {
                        errorRows.Add(new UploadRebateErrorDto
                        {
                            RowNumber = i + 1,
                            Upload = uploadRebate,
                            ErrorMessage =
                                $"The combination of Supplier {uploadRebate.SupplierCode} and Supplier Contract {uploadRebate.SupplierContractCode} is not linked to any active customer."
                        });
                        continue;
                    }

                    if (uploadRebate.RebateAmountWithoutTax < 0 &&
                        string.IsNullOrWhiteSpace(uploadRebate.RefInvoiceNumber))
                    {
                        errorRows.Add(new UploadRebateErrorDto
                        {
                            RowNumber = i + 1,
                            Upload = uploadRebate,
                            ErrorMessage =
                                $"Ref. Invoice Number is required when Rebate Amount without Tax is negative."
                        });
                        continue;
                    }

                    if (uploadRebate.RebateAmountWithoutTax < 0 &&
                        !string.IsNullOrWhiteSpace(uploadRebate.RefInvoiceNumber))
                    {
                        if (!invoiceNumbers.Contains(uploadRebate.RefInvoiceNumber!))
                        {
                            errorRows.Add(new UploadRebateErrorDto
                            {
                                RowNumber = i + 1,
                                Upload = uploadRebate,
                                ErrorMessage =
                                    $"Ref. Invoice Number {uploadRebate.RefInvoiceNumber} does not exist."
                            });
                            continue;
                        }
                    }


                    importData.Add(uploadRebate);
                }

                if (errorRows.Any())
                {
                    var errorFile = GenerateErrorExcel(errorRows, folderPath);

                    importLog.ImportStatus = false;
                    importLog.ErrorFilePath = errorFile;

                    await _context.SaveChangesAsync();

                    throw new ValidationException($"Import failed. {errorRows.Count} rows contain errors.");
                }


                foreach (var data in importData)
                {
                    var supplierId = suppliers.First(x => x.SupplierCode == data.SupplierCode).Id;
                    var supplierContractId = contracts.First(x =>
                        x.ContractCode == data.SupplierContractCode && x.SupplierCode == data.SupplierCode).Id;
                    var store = stores.First(x => x.StoreCode == data.StoreCode);
                    var rebateCodeId = rebates.First(x => x.RebateCode == data.RebateCode).Id;
                    var divisionId = divisions.First(x => x.DivisionCode == data.ItemGroup).Id;
                    var customerId = customers.First(x =>
                        x.SupplierCode == data.SupplierCode &&
                        x.SupplierContractCode == data.SupplierContractCode).Id;

                    var rebateUpload = new Models.SupplierRebate()
                    {
                        CompanyId = store.CompanyId,
                        SupplierId = supplierId,
                        SupplierContractId = supplierContractId,
                        StoreId = store.Id,
                        RebateCodeId = rebateCodeId,
                        PeriodType = data.RebatePeriodType!,
                        RebatePeriod = data.Period!,
                        DivisionId = divisionId,
                        NetPurchaseAmount = data.NetPurchase,
                        RebateAmountWithoutTax = data.RebateAmountWithoutTax!.Value,
                        RefInvoiceNumber = data.RefInvoiceNumber,
                        CustomerId = customerId,
                        ImportLog = importLog
                    };

                    await _context.SupplierRebates.AddAsync(rebateUpload);
                }

                importLog.ImportStatus = true;
                importLog.SuccessFilePath = fullPath;

                return "Rebate imported successfully.";
            }
            catch (Exception ex)
            {
                importLog.ImportStatus = false;
                importLog.ErrorLogs = ex.Message;

                throw;
            }
            finally
            {
                await _context.SaveChangesAsync();

                const string ListCachePrefix = "rebate_upload:list:*";
                const string ListCachePrefix2 = "rebate:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix2);
            }
        }
    }
}