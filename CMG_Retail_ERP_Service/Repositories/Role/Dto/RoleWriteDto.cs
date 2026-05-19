using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Role.Dto
{
    public class RoleWriteDto
    {
        public string NameEn { get; set; } = null!;

        //public string? NameKh { get; set; }

        //public bool? IsActive { get; set; }

        public List<int> PermissionIdList { get; set; } = new List<int>();




    }
}
