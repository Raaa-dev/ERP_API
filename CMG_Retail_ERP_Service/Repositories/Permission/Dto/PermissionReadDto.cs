using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Permission.Dto
{
    public class PermissionReadDto
    {
        public int Id { get; set; }

        public string NameEn { get; set; } = null!;

        public string? NameKh { get; set; }

        public int? PermissionGroupId { get; set; }

        public bool? IsActive { get; set; }

        public string? Code { get; set; }

     
    }
}
