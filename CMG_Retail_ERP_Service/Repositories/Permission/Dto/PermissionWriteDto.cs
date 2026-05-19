using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Permission.Dto
{
    public class PermissionWriteDto
    {
        public string NameEn { get; set; } = null!;

        public string? NameKh { get; set; }

        public int? PermissionGroupId { get; set; }

        public bool? IsActive { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

    }
}
 