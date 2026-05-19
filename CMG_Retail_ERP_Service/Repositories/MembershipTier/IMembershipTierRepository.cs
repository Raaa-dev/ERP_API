using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.MembershipTier.Dto;

namespace CMG_Retail_ERP_Service.Repositories.MembershipTier
{
    public interface IMembershipTierRepository
    {
        Task<PagedResponse<IEnumerable<MembershipTierReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            MembershipTierFilterDto filter);

        Task<MembershipTierReadDto> GetByIdAsync(int id);
        Task<MembershipTierReadDto> CreateAsync(MembershipTierWriteDto dto);
        Task<MembershipTierReadDto> UpdateAsync(int id, MembershipTierUpdateDto dto);
    }
}
