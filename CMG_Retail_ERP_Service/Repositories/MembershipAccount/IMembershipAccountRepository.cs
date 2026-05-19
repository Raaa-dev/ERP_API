using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.MembershipAccount.Dto;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.MembershipAccount
{
    public interface IMembershipAccountRepository
    {
        Task<PagedResponse<IEnumerable<MembershipAccountReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter page,
            MembershipAccountFilterDto filter);

        Task<MembershipAccountReadDto> GetByIdAsync(int id);

        Task<MembershipAccountReadDto> CreateAsync(MembershipAccountWriteDto dto);

        Task<MembershipAccountReadDto> UpdateAsync(int id, MembershipAccountUpdateDto dto);
    }
}
