
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.CreditNoteMatching.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;


namespace CMG_Retail_ERP_Service.Repositories.CreditNoteMatching
{
    public interface ICreditNoteMatchingRepository
    {
        Task<PagedResponse<IEnumerable<CreditNoteMatchingReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, CreditNoteMatchingFilterDto filter);
        Task<CreditNoteMatchingReadDto> GetByIdAsync(int id);
        Task<CreditNoteMatchingReadDto> CreateAsync(CreditNoteMatchingWriteDto dto);
        Task<CreditNoteMatchingReadDto> UpdateAsync(int id, CreditNoteMatchingUpdateDto dto);
        Task<CreditNoteMatchingReadDto> UpdateStatusAsync(int id, CreditNoteMatchingStatusUpdateDto dto);



    }
}
