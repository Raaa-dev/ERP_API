using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ImplodeExplode.Dto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.CreditNoteMatchingReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.DisposalReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.GoodReturnReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.ImplodeExplodeReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.InvoiceMatchingReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.ReceivingReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.StockTakeAuditReportDto;
using static CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto.StockTakeVarianceReportDto;

namespace CMG_Retail_ERP_Service.Repositories.Report.InventoryReport
{
    public interface IInventoryReportRepository
    {
        Task<List<ImplodeExplodeExcelModel>> ImplodeExplodePreviewAsync(ImplodeExplodeFilterModel filter);
        Task<Stream> ImplodeExplodeAsync(ImplodeExplodeFilterModel filter);

        Task<List<ReceivingExcelModel>> ReceivingPreviewAsync(ReceivingFilterModel filter);
        Task<Stream> ReceivingAsync(ReceivingFilterModel filter);
        Task<List<InvoiceMatchingExcelModel>> InvoiceMatchingPreviewAsync(InvoiceMatchingFilterModel filter);
        Task<Stream> InvoiceMatchingAsync(InvoiceMatchingFilterModel filter);
        Task<List<GoodReturnExcelModel>> GoodReturnPreviewAsync(GoodReturnFilterModel filter);
        Task<Stream> GoodReturnAsync(GoodReturnFilterModel filter);
        Task<List<CreditNoteMatchingExcelModel>> CreditNoteMatchingPreviewAsync(CreditNoteMatchingFilterModel filter);
        Task<Stream> CreditNoteMatchingAsync(CreditNoteMatchingFilterModel filter);

        Task<List<DisposalExcelModel>> DisposalPreviewAsync(DisposalFilterModel filter);
        Task<Stream> DisposalAsync(DisposalFilterModel filter);

        Task<List<StockTakeVarianceExcelModel>> StockTakeVariancePreviewAsync(StockTakeVarianceFilterModel filter);
        Task<Stream> StockTakeVarianceAsync(StockTakeVarianceFilterModel filter);

        Task<List<StockTakeAuditExcelModel>> StockTakeAuditPreviewAsync(StockTakeAuditFilterModel filter);
        Task<Stream> StockTakeAuditAsync(StockTakeAuditFilterModel filter);

    }
}
