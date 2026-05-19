using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemCategory.Dto
{
    public class ItemCategoryWriteDto
    {
        [Required(ErrorMessage = "Department ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Department ID must be positive.")]

        public int ItemDepartmentId { get; set; }

        [Required(ErrorMessage = "Category Code is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Category Code cannot start or end with a space.")]
        [MaxLength(4, ErrorMessage = "Category Code cannot exceed 4 characters.")]

        public string CategoryCode { get; set; } = null!;

        [Required(ErrorMessage = "Category Description is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Description cannot start or end with a space.")]
        public string CategoryDescription { get; set; } = null!;

        public bool? IsActive { get; set; } = true;
    }
}
