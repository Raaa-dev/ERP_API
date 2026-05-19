using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Rebate.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Rebate
{
    public interface IRebateRepository
    {
        Task<PagedResponse<IEnumerable<RebateReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            RebateFilterDto filter);

        Task<RebateReadDto> UpdateStausAsync(int id);
        Task<RebateReadDto> DeleteAsync(int id);
        Task<RebateReadDto> UpdateAsync(int id, RebateUpdateDto dto);
        Task<RebateReadDto> GetByIdAsync(int id);
    }
}