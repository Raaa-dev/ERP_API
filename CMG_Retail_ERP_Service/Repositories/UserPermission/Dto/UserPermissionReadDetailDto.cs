using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.PermissionGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.UserPermission.Dto
{
    public class UserPermissionReadDetailDto
    {
        public UserReadDto? User { get; set; }

        public PermissionReadDto? UserPermission { get; set; }
    }
}
