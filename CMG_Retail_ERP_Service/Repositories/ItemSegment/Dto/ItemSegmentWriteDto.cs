using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemSegment.Dto
{
    public class ItemSegmentWriteDto
    {
        [Required(ErrorMessage = "Sub Category ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Sub Category ID must be positive.")]

        public int ItemSubCategoryId { get; set; }

        [Required(ErrorMessage = "Segment Code is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Segment Code cannot start or end with a space.")]
        [MaxLength(8, ErrorMessage = "Segment Code cannot exceed 8 characters.")]
        public string SegmentCode { get; set; } = null!;

        [Required(ErrorMessage = "Segment Description is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Description cannot start or end with a space.")]
        public string SegmentDescription { get; set; } = null!;

        public bool? IsActive { get; set; } = true;
    }
}
