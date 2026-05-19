
using System.ComponentModel.DataAnnotations;


namespace CMG_Retail_ERP_Service.Repositories.ItemSubCategory.Dto
{
    public class ItemSubCategoryWriteDto
    {
        [Required(ErrorMessage = "Category ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Category ID must be positive.")]

        public int ItemCategoryId { get; set; }

        [Required(ErrorMessage = "Sub Category Code is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Sub Category Code cannot start or end with a space.")]
        [MaxLength(6, ErrorMessage = "Sub Category Code cannot exceed 6 characters.")]
        public string SubCategoryCode { get; set; } = null!;

        [Required(ErrorMessage = "Sub Category Description is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Description cannot start or end with a space.")]
        public string SubCategoryDescription { get; set; } = null!;

        public bool? IsActive { get; set; } = true;
    }
}
