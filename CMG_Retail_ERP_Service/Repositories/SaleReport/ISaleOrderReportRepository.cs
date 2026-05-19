using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleReport.Dto;


namespace CMG_Retail_ERP_Service.Repositories.SaleReport
{
    public interface ISaleOrderReportRepository
    {

        Task<byte[]> FilterAndExportAsExcel(
            string? search,
            string? searchbyitem,
            SaleOrderReportFilterDto filter);
        //Task<SaleOrderReportReadDto> GetByIdAsync(int id);
       

    }
}