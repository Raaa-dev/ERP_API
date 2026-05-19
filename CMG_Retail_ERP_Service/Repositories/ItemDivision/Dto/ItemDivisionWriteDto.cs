using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto
{
    public class ItemDivisionWriteDto
    {

        [Required(ErrorMessage = "Company ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Company ID must be positive.")]
        public int? CompanyId { get; set; }

        [Required(ErrorMessage = "Division Code is required.")]
        [RegularExpression(@"^\S$", ErrorMessage = "Division Code must be exactly 1 non-space character.")]

        public string DivisionCode { get; set; } = null!;

        [Required(ErrorMessage = "Division Description is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Description cannot start or end with a space.")]

        public string DivisionDescription { get; set; } = null!;

        public bool? IsActive { get; set; } = true;

    }
}
