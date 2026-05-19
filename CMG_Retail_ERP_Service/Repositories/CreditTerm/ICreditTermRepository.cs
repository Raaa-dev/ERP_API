
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto;


namespace CMG_Retail_ERP_Service.Repositories.CreditTerm
{
    public interface ICreditTermRepository
    {
        Task<PagedResponse<IEnumerable<CreditTermReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, CreditTermFilterDto filter);
        Task<CreditTermReadDto> GetByIdAsync(int id);
        Task<CreditTermReadDto> CreateAsync(CreditTermWriteDto dto);
        Task<CreditTermReadDto> UpdateAsync(int id, CreditTermUpdateDto dto);

    }
}
