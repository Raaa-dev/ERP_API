using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;

namespace CMG_Retail_ERP_Service.Repositories.InvoiceMatching.Dto
{
    public class InvoiceMatchingHeaderWriteDto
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
        public List<InvoiceMatchingInvoiceWriteDto>? InvoiceMatchingInvoices { get; set; }

        [Required(ErrorMessage = "Invoice Matching Proforma Invoice is required.")]
        public List<InvoiceMatchingProformaInvoiceWriteDto>? InvoiceMatchingProformaInvoices { get; set; }

    }
}
