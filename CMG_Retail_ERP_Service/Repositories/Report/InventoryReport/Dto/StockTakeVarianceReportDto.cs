using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.VariantTypes;

namespace CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto
{
  
    public class StockTakeVarianceReportDto
    {
        public class StockTakeVarianceFilterModel
        {
            [Required(ErrorMessage = "Company is required.")]
            public int CompanyId { get; set; }

            [Required(ErrorMessage = "Store is required.")]
            public int? StoreId { get; set; }

            [Required(ErrorMessage = "Plan ID is required.")]
            public string? PlanId { get; set; }

            public string? StockTakePlan { get; set; }

      
        }

        public class StockTakeVarianceExcelModel
        {
            [DisplayName("Company")]
            public string? Company { get; set; }

            [DisplayName("Store")]
            public string? Store { get; set; }

            [DisplayName("Plan ID")]
            public string? PlanId { get; set; }

            [DisplayName("Stock Take Plan")]
            public string? StockTakePlan { get; set; }

            [DisplayName("Item Code")]
            public string? ItemCode { get; set; }

            [DisplayName("Item Description")]
            public string? ItemDescription { get; set; }

            [DisplayName("Barcode")]
            public string? Barcode { get; set; }

            [DisplayName("UOM")]
            public string? UOM { get; set; }

            [DisplayName("Batch NO")]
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

            [DisplayName("Booked Value Qty")]
            public string? BookedValueQty { get; set; }

            [DisplayName("Actual Count Qty")]
            public string? ActualCountQty { get; set; }

            [DisplayName("Adjustment Qty")]
            public string? AdjustmentQty { get; set; }

            [DisplayName("Total Variance Qty")]
            public string? TotalVarianceQty { get; set; }


        }
    }
}
