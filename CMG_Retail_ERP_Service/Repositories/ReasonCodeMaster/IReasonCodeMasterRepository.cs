using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster
{
    public interface IReasonCodeMasterRepository
    {
        Task<PagedResponse<IEnumerable<ReasonCodeMasterReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            ReasonCodeMasterFilterDto filter);
        Task<ReasonCodeMasterReadDto> CreateAsync(ReasonCodeMasterWriteDto dto);
        Task<ReasonCodeMasterReadDto> UpdateAsync(int id, ReasonCodeMasterUpdateDto dto);
        Task<ReasonCodeMasterReadDto> GetByIdAsync(int id);
    }
}
