using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;


namespace CMG_Retail_ERP_Service.Repositories.SaleOrder
{
    public interface ISalesOrderRepository
    {
       
        Task<PagedResponse<IEnumerable<SalesOrderReadDto>>> GetAllAsync(
            string? search,
            string? searchbyitem, 
            PaginationFilter pageFilter,
            SalesOrderFilterDto filter);
        Task<SalesOrderReadDto> GetByIdAsync(int id);
        
        Task<SaleOrderInvoiceReadDto> GetInvoiceNumber(string invoiceNumber);
        
        Task<PagedResponse<IEnumerable<SaleOrderInvoiceReadDto>>> GetAllSaleOrderInvoice(
            string? search,
            string? searchbyitem, 
            PaginationFilter pageFilter,
            SalesOrderFilterDto filter);
        Task<SaleOrderInvoiceReadDto> GetbySaleOrderInvoicebyId(int id);
        
        Task<SalesOrderReadDto> CreateAsync(SalesOrderCreateDto dto);
        Task<SalesOrderReadDto> UpdateAsync(int id, SalesOrderUpdateDto dto);
        
        Task<SaleOrderInvoiceReadDto> UpdateInvoiceAsync(int id, SaleInvoiceUpdate dto);
        Task<SalesOrderReadDto> RequestForApprovalStatusAsync(int id, SalesOrderStatusUpdateDto dto);
        Task<SalesOrderReadDto> ApproveStatusAsync(int id, SalesOrderStatusUpdateDto dto);
        Task<SalesOrderReadDto> RejectStatusAsync(int id, SalesOrderStatusUpdateDto dto);
        Task<SalesOrderReadDto> CancelStatusAsync(int id, SalesOrderStatusUpdateDto dto);
        
    }
}