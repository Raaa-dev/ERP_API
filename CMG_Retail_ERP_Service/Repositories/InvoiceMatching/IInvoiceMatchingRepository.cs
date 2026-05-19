using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.InvoiceMatching.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.InvoiceMatching
{
    public interface IInvoiceMatchingRepository
    {
        Task<PagedResponse<IEnumerable<InvoiceMatchingHeaderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, InvoiceMatchingHeaderFilterDto filter);
        Task<InvoiceMatchingHeaderReadDto> GetByIdAsync(int id);
        Task<InvoiceMatchingHeaderReadDto> CreateAsync(InvoiceMatchingHeaderWriteDto dto);
        Task<InvoiceMatchingHeaderReadDto> UpdateAsync(int id, InvoiceMatchingHeaderUpdateDto dto);
        Task<InvoiceMatchingHeaderReadDto> SubmitStatusAsync(int id, InvoiceMatchingHeaderStatusDto dto);
        Task<InvoiceMatchingHeaderReadDto> ApproveStatusAsync(int id, InvoiceMatchingHeaderStatusDto dto);
        Task<InvoiceMatchingHeaderReadDto> RejectStatusAsync(int id, InvoiceMatchingHeaderStatusDto dto);


    }
}
