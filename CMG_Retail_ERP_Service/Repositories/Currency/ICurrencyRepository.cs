
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Country.Dto;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Currency
{
    public interface ICurrencyRepository
    {
        Task<PagedResponse<IEnumerable<CurrencyReadDto>>> GetAllAsync(string search, PaginationFilter validFilter, CurrencyFilterDto filter);
        Task<CurrencyReadDto> GetByIdAsync(int id);
        Task<CurrencyReadDto> CreateAsync(CurrencyWriteDto dto);
        Task<CurrencyReadDto> UpdateAsync(int id, CurrencyUpdateDto dto);
    }
}
