using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TL;

namespace CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto
{
    public class InvoiceMatchingReportDto
    {
        public class InvoiceMatchingFilterModel
        {
            [Required(ErrorMessage = "Company is required.")]
            public int CompanyId { get; set; }

            public string? MatchNumber { get; set; }
            public int? StoreId { get; set; }

            public int? SupplierId { get; set; }

            public int? SupplierContractId { get; set; }

            public DateOnly? InvoiceDate { get; set; }

            public string? InvoiceNumber { get; set; }

            public string? InvoiceType { get; set; }

            public DateOnly? CreateDate { get; set; }

            public DateOnly? CompletedDate { get; set; }

            public string? PoNumber { get; set; }

            public string? ReceivingNumber { get; set; }

            public string? ItemCode { get; set; }

        }
        
        public class InvoiceMatchingExcelModel
        {
            [DisplayName("Company Name")]
            public string? CompanyNameEn { get; set; }

            [DisplayName("Store Name")]
            public string? StoreNameEn { get; set; }

            [DisplayName("Match No")]
            public string? MatchNumber { get; set; }

            [DisplayName("Supplier")]
            public string? Supplier { get; set; }

            [DisplayName("SupplierContract")]
            public string? SupplierContract { get; set; }

            [DisplayName("Credit Term")]
            public string? CreditTerm { get; set; }

            [DisplayName("Status")]
            public string? Status { get; set; }

            [DisplayName("Invoice Type")]
            public string? InvoiceType { get; set; }

            [DisplayName("LCF Code")]
            public string? LCFCode { get; set; }

            [DisplayName("Created By")]
            public string? CreatedBy { get; set; }

            [DisplayName("Created Date")]
            public string? CreatedDate { get; set; }

            [DisplayName("Completed By")]
            public string? CompletedBy { get; set; }

            [DisplayName("Completed Date")]
            public string? CompletedDate { get; set; }

            [DisplayName("Invoice Number")]
            public string? InvoiceNumber { get; set; }

            [DisplayName("Invoice Received Date")]
            public string? InvoiceReceivedDate{ get; set; }

            [DisplayName("Invoice Date")]
            public string? InvoiceDate { get; set; }

            [DisplayName("PO Number")]
            public string? PoNumber { get; set; }

            [DisplayName("Receiving Number")]
            public string? ReceivingNumber { get; set; }

            [DisplayName("Currency Code")]
            public string? CurrencyCode { get; set; }

            [DisplayName("Total Purchase Excl Tax")]
            public string? TotalPurchaseExclTax { get; set; }

            [DisplayName("Total Invoice Excl Tax")]
            public string? TotalInvoiceExclTax { get; set; }

            [DisplayName("Total Invoice Tax Amount")]
            public string? TotalInvoiceTaxAmount { get; set; }

            [DisplayName("Tax Rate")]
            public string? TaxRate { get; set; }

            [DisplayName("Total Invoice Incl Tax")]
            public string? TotalInvoiceInclTax { get; set; }

            [DisplayName("Tolerance Amount")]
            public string? ToleranceAmount { get; set; }

            [DisplayName("Variance Amount")]
            public string? VarianceAmount { get; set; }
        }

    }
}
