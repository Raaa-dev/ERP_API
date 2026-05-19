using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PermissionGroup.Dto
{
    public class PermissionGroupReadDto
    {
        public int Id { get; set; }

        public string NameEn { get; set; } = null!;

        public string? NameKh { get; set; }

        public bool? IsActive { get; set; }

        public ICollection<PermissionReadDto>? Permissions { get; set; }

        public ICollection<PermissionGroupReadDto>? InverseParent { get; set; }


    }
}
