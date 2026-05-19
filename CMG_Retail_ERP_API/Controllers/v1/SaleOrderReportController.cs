using System.Net;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.SaleOrder;
using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleReport;
using CMG_Retail_ERP_Service.Repositories.SaleReport.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TL;

namespace CMG_Retail_ERP_API.Controllers.v1
{
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Tags("02.8 Wholesale Reporting - Sale Order Report")]
    public class SaleOrderReportController : ControllerBase
    {
        private readonly ISaleOrderReportRepository _saleOrderReportRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SaleOrderReportController(
            ISaleOrderReportRepository SaleOrderReportRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _saleOrderReportRepository = SaleOrderReportRepository;
            _httpContextAccessor = httpContextAccessor;
        }


        [HttpGet("export")]
        public async Task<IActionResult> Export([FromQuery] SaleOrderReportFilterDto filter)
        {
            var fileBytes = await _saleOrderReportRepository.FilterAndExportAsExcel(null, null, filter);
            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"SaleOrder_{filter.ReportType}_{DateTime.Now:yyyyMMdd}.xlsx"
            );
        }








    }
}