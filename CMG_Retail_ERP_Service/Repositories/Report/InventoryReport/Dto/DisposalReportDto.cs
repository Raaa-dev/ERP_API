using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto
{
    public class DisposalReportDto
    {
        public class DisposalFilterModel
        {
            [Required(ErrorMessage = "Company is required.")]
            public int CompanyId { get; set; }

            public int? StoreId { get; set; }

            public int? DivisionId { get; set; }

            public int? DisosalNo { get; set; }

            public int? Reason { get; set; }

            public DateOnly? CreatedDate { get; set; }

            public string? CreatedBy { get; set; }

            public DateOnly? ApprovedDate { get; set; }

            public string? ApprovedBy { get; set; }

            public string? ItemCode { get; set; }

            public string? Status { get; set; }

        }

        public class DisposalExcelModel
        {
            [DisplayName("Company Name")]
            public string? CompanyNameEn { get; set; }

            [DisplayName("Store Name")]
            public string? StoreNameEn { get; set; }

            [DisplayName("Disposal Number")]
            public string? DisposalNo { get; set; }

            [DisplayName("Created Date")]
            public string? CreatedDate { get; set; }

            [DisplayName("Created By")]
            public string? CreatedBy { get; set; }

            [DisplayName("Approved Date")]
            public string? ApprovedDate { get; set; }

            [DisplayName("Approved By")]
            public string? ApprovedBy { get; set; }

            [DisplayName("Rejected Date")]
            public string? RejectedDate { get; set; }

            [DisplayName("Rejected By")]
            public string? RejectedBy { get; set; }

            [DisplayName("Reason")]
            public string? Reason { get; set; }

            [DisplayName("Status")]
            public string? Status { get; set; }

            [DisplayName("Item Code")]
            public string? ItemCode { get; set; }

            [DisplayName("Item Description")]
            public string? ItemDescription { get; set; }

            [DisplayName("Bar Code")]
            public string? BarCode { get; set; }

            [DisplayName("UOM")]
            public string? UOM { get; set; }

            [DisplayName("Batch No")]
            public string? BatchNo { get; set; }

            [DisplayName("Expiry Date")]
            public string? ExpiryDate { get; set; }

            [DisplayName("Division")]
            public string? Division { get; set; }

            [DisplayName("Department")]
            public string? Department { get; set; }

            [DisplayName("Category")]
            public string? Category { get; set; }

            [DisplayName("Sub Category")]
            public string? SubCategory { get; set; }

            [DisplayName("Segment")]
            public string? Segment { get; set; }

            [DisplayName("Quantity")]
            public string? Quantity { get; set; }

            [DisplayName("Unit Cost")]
            public string? UnitCost { get; set; }

            [DisplayName("Cost Tax")]
            public string? CostTax { get; set; }

            [DisplayName("Total Cost Tax Amount")]
            public string? TotalCostTaxAmount { get; set; }

            [DisplayName("Total Cost Without tax")]
            public string? TotalCostWOtax { get; set; }

            [DisplayName("Total Cost With tax")]
            public string? TotalCostWtax { get; set; }
        }
    }
}
