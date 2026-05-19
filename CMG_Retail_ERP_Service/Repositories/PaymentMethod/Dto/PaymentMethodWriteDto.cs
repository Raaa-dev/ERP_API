using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.PaymentMethod.Dto
{
    public class PaymentMethodWriteDto
    {
        [StringLength(3, MinimumLength = 1, ErrorMessage = "Payment Method Code must be 1 or 3 characters.")]
        [Required(ErrorMessage = "Payment Method Code is required.")]
        public string PaymentMethodCode { get; set; } = null!;

        [Required(ErrorMessage = "Payment Method Description is required.")]

        public string PaymentMethodDescription { get; set; } = null!;

        [RegularExpression(
        "^(CASH|BANK_TRANSFER|VOUCHER|CREDIT_CARD|SALES_ON_CREDIT|CHEQUE|OTHER)$",
            ErrorMessage = "Payment Method must be one of: CASH, BANK_TRANSFER, VOUCHER, CREDIT_CARD, SALES_ON_CREDIT, CHEQUE, or OTHER."
        )]
        public string PaymentMethodType { get; set; } = null!;

        [Required(ErrorMessage = "Sales Channel is required.")]
        public string? SalesChannel { get; set; }

        public int? CurrencyId { get; set; }


        public bool? IsActive { get; set; } = true;
    }
}
