using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.InvoiceMatching.Dto
{
    public class InvoiceMatchingInvoiceUpdateDto
    {
        public int Id { get; set; } = 0;

        [Required(ErrorMessage = "Invoice Number is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Invoice Number cannot start or end with a space.")]
        [MaxLength(200, ErrorMessage = "Invoice Number cannot exceed 100 characters.")]
        public string InvoiceNumber { get; set; } = null!;

        public DateOnly? InvoiceReceivedDate { get; set; }

        public DateOnly? InvoiceDate { get; set; }

        [Range(1, 1000000, ErrorMessage = "Amount Excl Tax must be greater than zero and below 1000000.")]
        public decimal AmountExclTax { get; set; }
    }
}
