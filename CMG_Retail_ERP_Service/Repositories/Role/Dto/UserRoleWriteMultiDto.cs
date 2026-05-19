using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Role.Dto
{
    public class UserRoleWriteMultiDto
    {
        public int UserId { get; set; }

        public List<int> RoleIdList { get; set; } = new List<int>();

        public bool ClearExisting { get; set; } = false;
    }
}
