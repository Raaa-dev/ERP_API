using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.SaleReport.Dto
{
    public class SaleOrderReportExportDto
    {

    public IEnumerable<SaleOrderReportHeaderDto> Headers { get; set; } = Enumerable.Empty<SaleOrderReportHeaderDto>();
    public IEnumerable<SaleOrderReportDetailReadDto> Details { get; set; } = Enumerable.Empty<SaleOrderReportDetailReadDto>();
    public IEnumerable<SaleOrderReportSummaryDto> Summaries { get; set; } = Enumerable.Empty<SaleOrderReportSummaryDto>();

    }
}

