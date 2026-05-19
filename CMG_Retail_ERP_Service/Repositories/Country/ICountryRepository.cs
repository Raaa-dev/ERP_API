using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Country.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Country
{
    public interface ICountryRepository
    {
        Task<PagedResponse<IEnumerable<CountryReadDto>>> GetAllAsync(string search, PaginationFilter validFilter, CountryFilterDto filter);
        Task<CountryReadDto> GetByIdAsync(int id);
        Task<CountryReadDto> CreateAsync(CountryWriteDto dto);
        Task<CountryReadDto> UpdateAsync(int id, CountryUpdateDto dto);
    }
}
