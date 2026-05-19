using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using AutoMapper.Internal;
using ClosedXML.Excel;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.SaleReport.Builders;
using CMG_Retail_ERP_Service.Repositories.SaleReport.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using CsvHelper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.SaleReport

{
    public class SaleOrderReportRepository : BaseRepository, ISaleOrderReportRepository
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

        public SaleOrderReportRepository(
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


    public async Task<byte[]> FilterAndExportAsExcel(
     string? search,
     string? searchByItem,
     SaleOrderReportFilterDto filter)
    {
        IEnumerable<object>? dataToExport = filter.ReportType switch
        {
            //"HEADER" => await GetSaleOrderReportHeader(search, searchByItem, filter),
            "DETAIL" => await GetSaleOrderReportDetail(search, searchByItem, filter),
            "SUMMARY" => await GetSaleOrderReportSummary(search, searchByItem, filter),
            _ => throw new Exception("Invalid Report Type")
    };

            var dataList = dataToExport?.ToList()
                ?? throw new Exception("No Data to Export");

            if (dataList.Count == 0)
                throw new Exception("No Data to Export");

            var properties = dataList[0].GetType().GetProperties();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add(filter.ReportType);

            var documentTypes = dataList
            .Select(x => x.GetType().GetProperty("DocumentType")?.GetValue(x)?.ToString())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .ToList();

            var documentTypeDisplay = string.Join(", ", documentTypes);
            int currentRow = 1;

            var CompanyInfo = await _context.CompanyMasters
                .Where(x => x.Id == filter.CompanyId)
                .FirstOrDefaultAsync();

            var StoreInfo = await _context.StoreMasters
           .Where(x => x.Id == filter.StoreId)
           .FirstOrDefaultAsync();



            var userId = _currentUserService.UserId ?? null;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();


            var StoreType = dataList
            .Select(x => x.GetType().GetProperty("Store")?.GetValue(x)?.ToString())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .ToList();

            var StoreTypeDisplay = string.Join(", ", StoreType);

            // Title
            ws.Cell(currentRow, 1).Value = "Title";
            ws.Cell(currentRow, 2).Value = $"Sales Order Listing Report - by {filter.ReportType}";
            currentRow++;

            // Company
            ws.Cell(currentRow, 1).Value = "Company";
            ws.Cell(currentRow, 2).Value = CompanyInfo?.CompanyNameEn ;
            currentRow++;

            // Store
            ws.Cell(currentRow, 1).Value = "Store";
            ws.Cell(currentRow, 2).Value = StoreTypeDisplay;
            currentRow++;

            // Document Type
            ws.Cell(currentRow, 1).Value = "Document Type";
            ws.Cell(currentRow, 2).Value = documentTypeDisplay;
            currentRow++;

            // From Date
            ws.Cell(currentRow, 1).Value = "From Transaction Date";
            ws.Cell(currentRow, 2).Value = filter.CreateDate;
            currentRow++;

            // To Date
            ws.Cell(currentRow, 1).Value = "To Transaction Date";
            ws.Cell(currentRow, 2).Value = filter.UpdatedDate;
            currentRow++;

            // Printed By
            ws.Cell(currentRow, 1).Value = "Printed By";
            ws.Cell(currentRow, 2).Value = userMaster.Username;
            currentRow++;

            // Printed Date
            ws.Cell(currentRow, 1).Value = "Printed Date";
            ws.Cell(currentRow, 2).Value = DateTime.Now;
            currentRow++;

            // Leave one empty row
            currentRow++;
            int headerRow = currentRow;

            // ── ROW 1: Column Headers ─────────────────────────────────────────────
            for (int i = 0; i < properties.Length; i++)
            {
                var cell = ws.Cell(headerRow, i + 1);
                cell.Value = properties[i].Name;
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2C3E50");
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Column(i + 1).Width = 20; // fixed width
            }

            // ── ROW 2+: Data Rows ─────────────────────────────────────────────────
            for (int rowIdx = 0; rowIdx < dataList.Count; rowIdx++)
            {
                var item = dataList[rowIdx];
                for (int colIdx = 0; colIdx < properties.Length; colIdx++)
                {
                    var value = properties[colIdx].GetValue(item);
                    ws.Cell(headerRow + rowIdx + 1, colIdx + 1).Value = value switch
                    {
                        null => XLCellValue.FromObject(""),
                        decimal d => XLCellValue.FromObject(d),
                        int n => XLCellValue.FromObject(n),
                        DateOnly date => XLCellValue.FromObject(date.ToDateTime(TimeOnly.MinValue)),
                        _ => XLCellValue.FromObject(value.ToString())
                    };
                }
            }

            // ── Formatting ────────────────────────────────────────────────────────
            //ws.Columns().AdjustToContents();

            ws.SheetView.FreezeRows(headerRow);
            ws.Range(headerRow, 1, headerRow, properties.Length).SetAutoFilter();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }


        public async Task<List<SaleOrderReportDetailReadDto>> GetSaleOrderReportDetail(
        string? search,
        string? searchByItem,
        SaleOrderReportFilterDto filter)
        {
            DateOnly? fromDate = string.IsNullOrEmpty(filter.CreateDate)
                ? null
                : DateOnly.Parse(filter.CreateDate);

            DateOnly? toDate = string.IsNullOrEmpty(filter.UpdatedDate)
                ? null
                : DateOnly.Parse(filter.UpdatedDate);

            var builder = new SaleOrderQueryBuilder(_context)
                .WithFilter(filter)
                .WithDateRange(fromDate, toDate);

            var docType = filter.DocumentType?.ToUpper();

            IEnumerable<SaleOrderReportDetailReadDto> result;

            if (string.IsNullOrWhiteSpace(docType))
            {
                try
                {
                    var saleOrders = await builder.BuildSaleOrderByDetail().AsNoTracking().ToListAsync();
                    var deliveryOrders = await builder.BuildDeliveryOrderByDetail().AsNoTracking().ToListAsync();
                    var invoices = await builder.BuildInvoiceByDetail().AsNoTracking().ToListAsync();
                    var creditNotes = await builder.BuildCreditNoteByDetail().AsNoTracking().ToListAsync();
                    var debitNotes = await builder.BuildDebitNoteByDetail().AsNoTracking().ToListAsync();

                    result = saleOrders
                        .Concat(deliveryOrders)
                        .Concat(invoices)
                        .Concat(creditNotes)
                        .Concat(debitNotes)
                        .ToList();
                }
                catch (Exception ex)
                {
                    // Log or handle as needed
                    throw new InvalidOperationException("Failed to load sale order report details.", ex);
                }
            }
            else
            {
                try
                {

                    var query = docType switch
                    {
                        "SALEORDER" => builder.BuildSaleOrderByDetail(),
                        "DELIVERYORDER" => builder.BuildDeliveryOrderByDetail(),
                        "INVOICE" => builder.BuildInvoiceByDetail(),
                        "CREDITNOTE" => builder.BuildCreditNoteByDetail(),
                        "DEBITNOTE" => builder.BuildDebitNoteByDetail(),
                        _ => builder.BuildSaleOrderByDetail()
                    };

                    result = await query.AsNoTracking().ToListAsync();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to load report for document type '{docType}'.", ex);
                }
            }

            return result.ToList();
        }




        public async Task<List<SaleOrderReportSummaryDto>> GetSaleOrderReportSummary(
        string? search,
        string? searchByItem,
        SaleOrderReportFilterDto filter)
        {
            DateOnly? fromDate = string.IsNullOrEmpty(filter.CreateDate)
                ? null
                : DateOnly.Parse(filter.CreateDate);

            DateOnly? toDate = string.IsNullOrEmpty(filter.UpdatedDate)
                ? null
                : DateOnly.Parse(filter.UpdatedDate);

            var builder = new SaleOrderQueryBuilder(_context)
                .WithFilter(filter)
                .WithDateRange(fromDate, toDate);

            var docType = filter.DocumentType?.ToUpper();

            IEnumerable<SaleOrderReportSummaryDto> result;

            if (string.IsNullOrWhiteSpace(docType))
            {
                try
                {
                    var saleOrders = await builder.BuildSaleOrderBySummary().AsNoTracking().ToListAsync();
                    var deliveryOrders = await builder.BuildDeliveryOrderBySummary().AsNoTracking().ToListAsync();
                    var invoices = await builder.BuildInvoiceBySummary().AsNoTracking().ToListAsync();
                    var creditNotes = await builder.BuildCreditNoteBySummary().AsNoTracking().ToListAsync();
                    var debitNotes = await builder.BuildDebitNoteBySummary().AsNoTracking().ToListAsync();

                    result = saleOrders
                        .Concat(deliveryOrders)
                        .Concat(invoices)
                        .Concat(creditNotes)
                        .Concat(debitNotes)
                        .ToList();
                }
                catch (Exception ex)
                {
                    // Log or handle as needed
                    throw new InvalidOperationException("Failed to load sale order report details.", ex);
                }
            }
            else
            {
                try
                {

                    var query = docType switch
                    {
                        "SALEORDER" => builder.BuildSaleOrderBySummary(),
                        "DELIVERYORDER" => builder.BuildDeliveryOrderBySummary(),
                        "INVOICE" => builder.BuildInvoiceBySummary(),
                        "CREDITNOTE" => builder.BuildCreditNoteBySummary(),
                        "DEBITNOTE" => builder.BuildDebitNoteBySummary(),
                        _ => builder.BuildSaleOrderBySummary()
                    };

                    result = await query.AsNoTracking().ToListAsync();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to load report for document type '{docType}'.", ex);
                }
            }

            return result.ToList();
        }













    }
}