using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.InvoiceMatching.Dto
{
    public class InvoiceMatchingProformaInvoiceUpdateDto
    {
        public int Id { get; set; } = 0;

        [Range(1, int.MaxValue, ErrorMessage = "Good Receiving Detail ID must be positive.")]
        [Required(ErrorMessage = "Good Receiving Detail ID is required.")]
        public int GrLineId { get; set; }


        [Range(1, 1000000, ErrorMessage = "Qty must be greater than zero and below 1000000.")]
        public decimal Qty { get; set; }

        [Range(0, 1000000, ErrorMessage = "FOC Qty must be between zero and 1000000.")]
        public decimal? FocQty { get; set; }
        
        [Range(1, 1000000, ErrorMessage = "Unit Cost Excl Tax must be greater than zero and below 1000000.")]
        public decimal UnitCostExclTax { get; set; }

        [RegularExpression(
        "^(FOLLOW_SUPPLIER_INVOICE|FOLLOW_PROFORMA_INVOICE)$",
            ErrorMessage = "Reason must be one of: FOLLOW_SUPPLIER_INVOICE or FOLLOW_PROFORMA_INVOICE."
        )]
        public string? Reason { get; set; }
    }
}
