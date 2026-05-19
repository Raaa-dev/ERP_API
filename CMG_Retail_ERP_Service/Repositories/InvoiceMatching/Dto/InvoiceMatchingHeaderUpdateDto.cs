using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.InvoiceMatching.Dto
{
    public class InvoiceMatchingHeaderUpdateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Store ID must be positive.")]
        [Required(ErrorMessage = "Store ID is required.")]
        public int StoreId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Supplier Contract ID must be positive.")]
        [Required(ErrorMessage = "Supplier Contract ID is required.")]
        public int SupplierContractId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Credit Term ID must be positive.")]
        public int? CreditTermId { get; set; }

        public string? Remark { get; set; }

        [Required(ErrorMessage = "Invoice Matching Invoices is required.")]
        public List<InvoiceMatchingInvoiceUpdateDto>? InvoiceMatchingInvoices { get; set; }

        [Required(ErrorMessage = "Invoice Matching Proforma Invoice is required.")]
        public List<InvoiceMatchingProformaInvoiceUpdateDto>? InvoiceMatchingProformaInvoices { get; set; }
    }
}
