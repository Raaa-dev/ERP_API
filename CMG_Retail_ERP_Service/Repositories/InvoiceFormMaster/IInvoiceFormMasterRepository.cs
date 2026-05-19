using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.InvoiceFormMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.InvoiceFormMaster
{
    public interface IInvoiceFormMasterRepository
    {
        Task<PagedResponse<IEnumerable<InvoiceFormMasterReadDto>>> GetAllAsync(string search, PaginationFilter pageFilter, InvoiceFormMasterFilterDto filter);
        Task<InvoiceFormMasterReadDto> GetByIdAsync(int id);
        Task<InvoiceFormMasterReadDto> CreateAsync(InvoiceFormMasterWriteDto dto);
    }
}
