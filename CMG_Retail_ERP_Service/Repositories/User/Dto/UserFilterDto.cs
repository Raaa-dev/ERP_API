using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.User.Dto
{
    public class UserFilterDto
    {
        public bool? IsActive { get; set; }

        public int? RoleId { get; set; }

        public string? UserType { get; set; }
    }
}
