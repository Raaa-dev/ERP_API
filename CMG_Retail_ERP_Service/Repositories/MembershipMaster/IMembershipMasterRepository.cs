using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.MembershipMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.MembershipMaster
{
    public interface IMembershipMasterRepository
    {
        Task<PagedResponse<IEnumerable<MembershipMasterReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter page,
            MembershipMasterFilterDto filter);

        Task<MembershipMasterReadDto> GetByIdAsync(int id);
        Task<MembershipMasterReadDto> CreateAsync(MembershipMasterWriteDto dto);
        Task<MembershipMasterReadDto> UpdateAsync(int id, MembershipMasterUpdateDto dto);
    }
}
