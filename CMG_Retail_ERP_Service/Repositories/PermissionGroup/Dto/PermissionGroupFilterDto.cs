using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.PermissionGroup.Dto
{
    public class PermissionGroupFilterDto
    {
        public bool? IsActive { get; set; }

        public int? ParentId { get; set; }
    }
}
