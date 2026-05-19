using CMG_Retail_ERP_Service.Exceptions;
using System.Net;
using CMG_Retail_ERP_Service.Repositories.Report.InventoryReport;
using CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.CreditNoteMatchingReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.DisposalReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.GoodReturnReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.ImplodeExplodeReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.InvoiceMatchingReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.ReceivingReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.StockTakeVarianceReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.StockTakeAuditReportDto;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]

    [Tags("13.1.1 Report - Inventory Management Report")]
    public class InventoryReportController(IInventoryReportRepository _reportRepository) : ControllerBase
    {

        [HttpGet("ImplodedExploded")]
        public async Task<FileResult> ImplodeExplodeAsync([FromQuery] ImplodeExplodeFilterModel filter)
        {
            var stream = await _reportRepository.ImplodeExplodeAsync(filter);
            var fileName = $"ImplodeExplode_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            //return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            return File(stream, "application/octet-stream", fileName);
        }

        [HttpGet("Receiving")]
        public async Task<FileResult> ReceivingAsync([FromQuery] ReceivingFilterModel filter)
        {
            var stream = await _reportRepository.ReceivingAsync(filter);
            var fileName = $"Receiving_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(stream, "application/octet-stream", fileName);
        }

        [HttpGet("InvoiceMatching")]
        public async Task<FileResult> InvoiceMatchingAsync([FromQuery] InvoiceMatchingFilterModel filter)
        {
            var stream = await _reportRepository.InvoiceMatchingAsync(filter);
            var fileName = $"InvoiceMatching_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(stream, "application/octet-stream", fileName);
        }

        [HttpGet("GoodReturn")]
        public async Task<FileResult> GoodReturnAsync([FromQuery] GoodReturnFilterModel filter)
        {
            var stream = await _reportRepository.GoodReturnAsync(filter);
            var fileName = $"GoodReturn_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(stream, "application/octet-stream", fileName);
        }

        [HttpGet("CreditNoteMatching")]
        public async Task<FileResult> CreditNoteMatchingAsync([FromQuery] CreditNoteMatchingFilterModel filter)
        {
            var stream = await _reportRepository.CreditNoteMatchingAsync(filter);
            var fileName = $"CreditNoteMatching_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(stream, "application/octet-stream", fileName);
        }

        [HttpGet("Disposal")]
        public async Task<FileResult> DisposalAsync([FromQuery] DisposalFilterModel filter)
        {
            var stream = await _reportRepository.DisposalAsync(filter);
            var fileName = $"Disposal_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(stream, "application/octet-stream", fileName);
        }

        [HttpGet("StockTakeVariance")]
        public async Task<IActionResult> StockTakeVarianceAsync([FromQuery] StockTakeVarianceFilterModel filter)
        {
            try
            {
                var stream = await _reportRepository.StockTakeVarianceAsync(filter);
                var fileName = $"StockTakeVariance_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName
                );
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new
                {
                    message = ex.Message,
                    errors = ex.ErrorMessages
                });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, new
                {
                    message = "An unexpected error occurred while generating the Stock Take Variance report.",
                    errors = (object?)null
                });
            }
        }

        [HttpGet("StockTakeAudit")]
        public async Task<IActionResult> StockTakeAuditAsync([FromQuery] StockTakeAuditFilterModel filter)
        {
            try
            {
                var stream = await _reportRepository.StockTakeAuditAsync(filter);
                var fileName = $"StockTakeAudit_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName
                );
            }
            catch (CustomException ex)
            {
                return StatusCode((int)ex.StatusCode, new
                {
                    message = ex.Message,
                    errors = ex.ErrorMessages
                });
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, new
                {
                    message = "An unexpected error occurred while generating the Stock Take Variance report.",
                    errors = (object?)null
                });
            }
        }


    }
}
