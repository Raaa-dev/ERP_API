using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ExchangeRateMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ExchangeRateMaster
{
    public interface IExchangeRateMasterRepository
    {
        Task<PagedResponse<IEnumerable<ExchangeRateMasterReadDto>>> GetAllAsync(string search, PaginationFilter pageFilter, ExchangeRateMasterFilterDto filter);
        Task<ExchangeRateMasterReadDto> GetByIdAsync(int id);
        Task<ExchangeRateMasterReadDto> CreateAsync(ExchangeRateMasterWriteDto dto);
        Task<ExchangeRateMasterReadDto> UpdateAsync(int id, ExchangeRateMasterUpdateDto dto);
    }
}
