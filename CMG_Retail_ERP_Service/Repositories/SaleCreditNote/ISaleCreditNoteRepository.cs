using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.SaleCreditNote.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;

namespace CMG_Retail_ERP_Service.Repositories.SaleCreditNote
{
    public interface ISaleCreditNoteRepository
    {
        Task<PagedResponse<IEnumerable<SaleCreditNoteReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            SaleCreditNoteFilterDto filter);
        Task<SaleCreditNoteReadDto> GetByIdAsync(int id);
        
        
        Task<IEnumerable<SelectedInvoiceReadDto>> GetAllInvoiceAsync();
        
        Task<SaleCreditNoteReadDto> CreateAsync(SaleCreditNoteCreateDto dto); 
        Task<SaleCreditNoteReadDto> UpdateAsync(int id, SaleCreditNoteUpdateDto dto);
         Task<SaleCreditNoteReadDto> RequestForApprovalStatusAsync(int id, SaleCreditNoteStatusUpdate dto);
        Task<SaleCreditNoteReadDto> ApproveStatusAsync(int id, SaleCreditNoteStatusUpdate dto);
        Task<SaleCreditNoteReadDto> RejectStatusAsync(int id, SaleCreditNoteStatusUpdate dto);
        // Task<SaleCreditNoteReadDto> CancelStatusAsync(int id, SalesOrderStatusUpdateDto dto);
    }
}