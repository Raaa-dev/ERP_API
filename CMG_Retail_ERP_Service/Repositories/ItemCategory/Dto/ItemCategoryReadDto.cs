using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemCategory.Dto
{
    public class ItemCategoryReadDto
    {
        public int Id { get; set; }

        public int ItemDepartmentId { get; set; }

        public string CategoryCode { get; set; } = null!;

        public string CategoryDescription { get; set; } = null!;

        public bool IsActive { get; set; }

        public ItemDepartmentReadDto ItemDepartment { get; set; }

        public ItemDivisionReadDto ItemDivision { get; set; }
    }
}
