
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;


namespace CMG_Retail_ERP_Service.Repositories.Tax
{
    public interface ITaxRepository
    {
        Task<PagedResponse<IEnumerable<TaxReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, TaxFilterDto filter);
        Task<TaxReadDto> GetByIdAsync(int id);
        Task<TaxReadDto> CreateAsync(TaxWriteDto dto);
        Task<TaxReadDto> UpdateAsync(int id, TaxUpdateDto dto);

    }
}
