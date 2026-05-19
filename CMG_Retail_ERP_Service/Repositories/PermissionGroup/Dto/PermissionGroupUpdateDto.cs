using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.PermissionGroup.Dto
{
    public class PermissionGroupUpdateDto
    {
        public string NameEn { get; set; } = null!;

        public string? NameKh { get; set; }

        public bool? IsActive { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

    }
}
