using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.UserPermission.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Permission
{
    public interface IPermissionRepository
    {
        Task<PagedResponse<IEnumerable<PermissionReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PermissionFilter filter);
        Task<PermissionReadDto> GetByIdAsync(int id);
        Task<PermissionReadDto> CreateAsync(PermissionWriteDto dto);
        Task<PermissionReadDto> UpdateAsync(int id, PermissionUpdateDto dto);
        Task<List<UserPermissionReadDto>> ListUserPermissionsAsync(int userId);
        Task<bool> AssignUserMultiPermissionAsync(UserPermissionWriteMultiDto writeDto);

    }
}
