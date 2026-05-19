using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using CMG_Retail_ERP_Service.Repositories.UserPermission.Dto;
using CMG_Retail_ERP_Service.Repositories.UserRole.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Role
{
    public interface IRoleRepository
    {
        Task<PagedResponse<IEnumerable<RoleReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, RoleFilterDto filter);
        Task<RoleReadDto> GetByIdAsync(int id);
        Task<RoleReadDto> CreateAsync(RoleWriteDto dto);
        Task<RoleReadDto> UpdateAsync(int id, RoleUpdateDto dto);
        Task<List<UserRoleReadDto>> ListUserRoleAsync(int userId);
        Task<bool> AssignUserMultiRoleAsync(UserRoleWriteMultiDto writeDto);

    }
}
