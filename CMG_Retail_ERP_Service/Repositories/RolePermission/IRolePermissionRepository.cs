using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using CMG_Retail_ERP_Service.Repositories.RolePermission.Dto;
using CMG_Retail_ERP_Service.Repositories.UserRole.Dto;

namespace CMG_Retail_ERP_Service.Repositories.RolePermission
{
    public interface IRolePermissionRepository
    {
        Task<List<RolePermissionReadDto>> ListRolePermissionAsync(int roleId);
        Task<bool> AssignRoleMultiPermissionAsync(RolePermissionWriteMultiDto writeDto);

        //Task<RolePermissionReadDto> CreateAsync(RolePermissionWriteDto dto);
    }
}
