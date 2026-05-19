
using CMG_Retail_ERP_Service.Repositories.ItemCategory.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSubCategory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemSegment.Dto
{
    public class ItemSegmentReadDto
    {
        public int Id { get; set; }

        public int ItemSubCategoryId { get; set; }

        public string SegmentCode { get; set; } = null!;

        public string SegmentDescription { get; set; } = null!;

        public bool IsActive { get; set; }

        public ItemSubCategoryReadDto ItemSubCategory { get; set; }

        //public ItemCategoryReadDto ItemCategory { get; set; }

        //public ItemDepartmentReadDto ItemDepartment { get; set; }

        //public ItemDivisionReadDto ItemDivision { get; set; }

    }
}
