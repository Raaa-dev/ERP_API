
using CMG_Retail_ERP_Service.Repositories.ItemCategory.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemSubCategory.Dto
{
    public class ItemSubCategoryReadDto
    {
        public int Id { get; set; }

        public int ItemCategoryId { get; set; }

        public string SubCategoryCode { get; set; } = null!;

        public string SubCategoryDescription { get; set; } = null!;

        public bool IsActive { get; set; }

        public ItemCategoryReadDto ItemCategory { get; set; }

        public ItemDepartmentReadDto ItemDepartment { get; set; }

        public ItemDivisionReadDto ItemDivision { get; set; }


    }
}
