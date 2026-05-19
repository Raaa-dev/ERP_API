using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.UserRole.Dto
{
    public class UserRoleReadDetailDto
    {
        public UserReadDto? User { get; set; } = null!;
        public RoleReadDto? Role { get; set; } = null!;
    }
}
