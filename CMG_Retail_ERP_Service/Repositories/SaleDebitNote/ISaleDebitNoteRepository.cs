using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.SaleCreditNote.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleDebitNote.Dto;
using SelectedInvoiceReadDto = CMG_Retail_ERP_Service.Repositories.SaleDebitNote.Dto.SelectedInvoiceReadDto;

namespace CMG_Retail_ERP_Service.Repositories.SaleDebitNote
{
    public interface ISaleDebitNoteRepository
    {
        Task<PagedResponse<IEnumerable<SaleDebitNoteReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            SaleDebitNoteFilterDto filter);
        Task<SaleDebitNoteReadDto> GetByIdAsync(int id);
        
        
        Task<IEnumerable<SelectedInvoiceReadDto>> GetAllInvoiceAsync();

 
        Task<SaleCreditNoteReadDto> GetCreditNoteAsync(string CNNumber);
        Task<SaleDebitNoteReadDto> CreateAsync(SaleDebitNoteCreateDto dto); 
        Task<SaleDebitNoteReadDto> UpdateAsync(int id, SaleDebitNoteUpdateDto dto);
         Task<SaleDebitNoteReadDto> RequestForApprovalStatusAsync(int id, SaleDebitNoteStatusUpdate dto);
        Task<SaleDebitNoteReadDto> ApproveStatusAsync(int id, SaleDebitNoteStatusUpdate dto);
        Task<SaleDebitNoteReadDto> RejectStatusAsync(int id, SaleDebitNoteStatusUpdate dto);
        // Task<SaleCreditNoteReadDto> CancelStatusAsync(int id, SalesOrderStatusUpdateDto dto);
    }
}