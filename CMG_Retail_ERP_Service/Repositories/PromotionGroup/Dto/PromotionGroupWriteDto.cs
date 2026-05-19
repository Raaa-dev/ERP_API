using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.PromotionGroup.Dto
{
    public class PromotionGroupWriteDto
    {
        [Required(ErrorMessage = "Promotion Group Id is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Promotion Group Id cannot start or end with a space.")]
        public string PromotionGroupId { get; set; } = null!;

        [Required(ErrorMessage = "Promotion Group Description is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Promotion Group Description cannot start or end with a space.")]
        public string PromotionGroupDescription { get; set; } = null!;

        public bool? IsActive { get; set; } = true;
    }
}
