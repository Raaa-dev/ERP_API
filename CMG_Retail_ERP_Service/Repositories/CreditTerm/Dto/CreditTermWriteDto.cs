using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto
{
    public class CreditTermWriteDto
    {

        [StringLength(4, MinimumLength = 1, ErrorMessage = "Credit Term Code must be 1 or 2 characters.")]
        [Required(ErrorMessage = "Credit Term Code is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Credit Term Code cannot start or end with a space.")]
        public string CreditTermCode { get; set; } = null!;

        [Required(ErrorMessage = "Credit Term is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Credit Term Description cannot start or end with a space.")]
        public string CreditTermDescription { get; set; } = null!;

        [Range(1, double.MaxValue, ErrorMessage = "Credit Days must be greater than zero.")]
        [Required(ErrorMessage = "Credit Days is required.")]
        public short CreditDays { get; set; }

        public bool? IsActive { get; set; } = true;


        [RegularExpression(
            "^(INVOICE|IMMEDIATELY|WEEKLY|MONTHLY|CONSIGNMENT)$",
            ErrorMessage = "Tax Type must be one of: INVOICE, IMMEDIATELY, WEEKLY, MONTHLY, CONSIGNMENT."
        )]
        [Required(ErrorMessage = "Tax Type is required.")]
        public string BillCycle { get; set; } = null!;
    }
}
