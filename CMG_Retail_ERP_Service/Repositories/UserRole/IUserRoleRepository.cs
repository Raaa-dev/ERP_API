using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.UserDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.UserPermission.Dto;
using CMG_Retail_ERP_Service.Repositories.UserRole.Dto;

namespace CMG_Retail_ERP_Service.Repositories.UserRole
{
    public interface IUserRoleRepository
    {
        Task<UserRoleReadDetailDto> GetByIdAsync(int? userId, int? roleId);
        Task<UserRoleReadDto> CreateAsync(UserRoleWriteDto dto);
    }
}
