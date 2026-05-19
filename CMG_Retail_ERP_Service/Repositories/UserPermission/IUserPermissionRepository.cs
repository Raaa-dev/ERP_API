using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.UserDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.UserPermission.Dto;

namespace CMG_Retail_ERP_Service.Repositories.UserPermission
{
    public interface IUserPermissionRepository
    {
        Task<UserPermissionReadDetailDto> GetByIdAsync(int? userId, int? permissionId);
        Task<UserPermissionReadDto> CreateAsync(UserPermissionWriteDto dto);
    }
}
