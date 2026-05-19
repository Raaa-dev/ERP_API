using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CMG_Retail_ERP_Service.Repositories.Tax.Dto
{
    public class TaxUpdateDto
    {
        [StringLength(2, MinimumLength = 1, ErrorMessage = "Tax Code must be 1 or 2 characters.")]
        [Required(ErrorMessage = "Tax Code is required.")]
        public string TaxCode { get; set; } = null!;

        [Required(ErrorMessage = "Tax Description is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Description cannot start or end with a space.")]
        public string TaxDescription { get; set; } = null!;

        [RegularExpression(
        "^(INPUT_TAX|OUTPUT_TAX)$",
        ErrorMessage = "Tax Type must be either 'INPUT_TAX' or 'OUTPUT_TAX'."
        )]
        [Required(ErrorMessage = "Tax Type is required.")]
        public string TaxType { get; set; } = null!;

        [Range(0, 100, ErrorMessage = "Tax Rate Percentage must be between 0 and 100.")]
        [Required(ErrorMessage = "Tax Rate Percentage is required.")]
        public decimal TaxRatePercentage { get; set; }

        public bool? IsActive { get; set; }
    }
}
