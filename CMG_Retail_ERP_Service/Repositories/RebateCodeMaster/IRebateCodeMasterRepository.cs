using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.RebateCodeMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.RebateCodeMaster
{
    public interface IRebateCodeMasterRepository
    {
        Task<PagedResponse<IEnumerable<RebateCodeMasterReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            RebateCodeMasterFilterDto filter);

        Task<RebateCodeMasterReadDto> GetByIdAsync(int id);

        Task<RebateCodeMasterReadDto> CreateAsync(RebateCodeMasterWriteDto dto);

        Task<RebateCodeMasterReadDto> UpdateAsync(int id, RebateCodeMasterUpdateDto dto);
    }
}
