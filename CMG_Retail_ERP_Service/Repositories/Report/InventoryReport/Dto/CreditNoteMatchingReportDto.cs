using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.VariantTypes;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;

namespace CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto
{
    public class CreditNoteMatchingReportDto
    {
        public class CreditNoteMatchingFilterModel
        {
            [Required(ErrorMessage = "Company is required.")]
            public int CompanyId { get; set; }

            public int? StoreId { get; set; }

            public int? GoodReturnId { get; set; }

            public int? SupplierId { get; set; }

            public DateOnly? CreatedDate { get; set; }

            public DateOnly? CompletedDate { get; set; }

            public string? ReturnStatus { get; set; }
        }

        public class CreditNoteMatchingExcelModel
        {
            [DisplayName("Company Name")]
            public string? CompanyNameEn { get; set; }

            [DisplayName("Store Name")]
            public string? StoreNameEn { get; set; }

            [DisplayName("Return No")]
            public string? ReturnNumber { get; set; }

            [DisplayName("Supplier Confirm Note")]
            public string? SupplierConfirmNote { get; set; }

            [DisplayName("Created Date")]
            public string? CreatedDate { get; set; }

            [DisplayName("Created By")]
            public string? CreatedBy { get; set; }

            [DisplayName("Approved Date")]
            public string? ApprovedDate { get; set; }

            [DisplayName("Approved By")]
            public string? ApprovedBy { get; set; }

            [DisplayName("Collected Date")]
            public string? CollectedDate { get; set; }

            [DisplayName("Collected By")]
            public string? CollectedBy { get; set; }

            [DisplayName("Collected Method")]
            public string? CollectedMethod { get; set; }

            [DisplayName("Supplier")]
            public string? Supplier { get; set; }

            [DisplayName("Supplier Contract")]
            public string? SupplierContract { get; set; }

            [DisplayName("Return Status")]
            public string? Status { get; set; }

            [DisplayName("Total Return Quantity")]
            public string? TotalReturnQuantity { get; set; }

            [DisplayName("Total Actual Collect Quantity")]
            public string? TotalActualCollectQuantity { get; set; }

            [DisplayName("Total Variance Quantity")]
            public string? TotalVarianceQuantity { get; set; }

            [DisplayName("Cost Tax Rate")]
            public string? CostTaxRate { get; set; }

            [DisplayName("Total Cost")]
            public string? TotalCost { get; set; }

            [DisplayName("Total Cost Excl Tax")]
            public string? TotalCostExclTax { get; set; }

            [DisplayName("Reason")]
            public string? Reason { get; set; }

            [DisplayName("Credit Note Date")]
            public string? CreditNoteDate { get; set; }

            [DisplayName("Credit Note Received Date")]
            public string? CreditNoteReceivedDate { get; set; }

            [DisplayName("Supplier Credit Note")]
            public string? SupplierCreditNote { get; set; }

            [DisplayName("Credit Note Amount Excl Tax")]
            public string? CreditNoteAmountExclTax { get; set; }

            [DisplayName("Credit Note Tax Amount")]
            public string? CreditNoteTaxAmount { get; set; }
        }
    }
}
