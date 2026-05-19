using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto
{
    public class ItemDepartmentReadDto
    {
        public int Id { get; set; }

        public int ItemDivisionId { get; set; }

        public string DepartmentCode { get; set; } = null!;

        public string DepartmentDescription { get; set; } = null!;

        public bool IsActive { get; set; }

        public ItemDivisionReadDto ItemDivision { get; set; }

    }
}
