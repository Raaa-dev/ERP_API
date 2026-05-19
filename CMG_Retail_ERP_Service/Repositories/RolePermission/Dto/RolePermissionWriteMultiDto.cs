using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.RolePermission.Dto
{
    public class RolePermissionWriteMultiDto
    {
        public int RoleId { get; set; }
        public List <int> PermissionIdList { get; set; } = new List<int>();
        public bool ClearExisting { get; set; } = false;
    }
}
