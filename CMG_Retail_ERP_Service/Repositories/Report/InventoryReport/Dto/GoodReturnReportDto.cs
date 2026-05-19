using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Vml;
using Microsoft.Extensions.Hosting;

namespace CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto
{
    public class GoodReturnReportDto
    {
        public class GoodReturnFilterModel
        {
            [Required(ErrorMessage = "Company is required.")]
            public int CompanyId { get; set; }

            public int? StoreId { get; set; }

            public int? SupplierId { get; set; }

            public DateOnly? CreatedDate { get; set; }

            public DateOnly? CompletedDate { get; set; }

            public string? ItemCode { get; set; }

            public string? ReturnStatus { get; set; }
        }

        public class GoodReturnExcelModel
        {
            [DisplayName("Company Name")]
            public string? CompanyNameEn { get; set; }

            [DisplayName("Store Name")]
            public string? StoreNameEn { get; set; }

            [DisplayName("Return No")]
            public string? ReturnNumber { get; set; }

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

            [DisplayName("Item Code")]
            public string? ItemCode { get; set; }

            [DisplayName("Item Description")]
            public string? ItemDescription { get; set; }

            //To display item barCode
            [DisplayName("Bar Code")]
            public string? BarCode { get; set; }

            [DisplayName("UOM")]
            public string? Uom { get; set; }

            [DisplayName("Batch No")]
            public string? BatchNo { get; set; }

            [DisplayName("Expiry Date")]
            public string? ExpiryDate { get; set; }

            //display return qty
            [DisplayName("Return Quantity")]
            public string? PoQuantity { get; set; }

            //display Collect qty
            [DisplayName("Actual Collect Quantity")]
            public string? ActualCollectQuantity { get; set; }

            //To display variance quantity from Return Quantity vs Actual Collect Quantity.
            [DisplayName("Variance Quantity")]
            public string? VarianceQuantity { get; set; }

            //To display unit cost of individual item. *Cost capture from Last Received Cost.
            [DisplayName("Unit Cost")]
            public string? UnitCost { get; set; }

            //To display item cost tax code, V0 or V1
            [DisplayName("Cost Tax Code")]
            public string? CostTaxCode{ get; set; }

            //To display item cost tax rate, 0% or 10%
            [DisplayName("Cost Tax Rate")]
            public string? CostTaxRate { get; set; }

            //To display corresponding cost tax amount of item. = Unit Cost x Actual Collect Qty % of Cost Tax Rate
            [DisplayName("Cost Tax Amount")]
            public string? CostTaxAmount { get; set; }

            //To display total cost of item include tax value. = Cost Tax Amount x Actual Collect Quantity.
            [DisplayName("Total Cost Incl Tax")]
            public string? TotalCostInclTax { get; set; }


            //To display total cost of item excluding tax.
            [DisplayName("Total Cost Excl Tax")]
            public string? TotalCostExclTax { get; set; }

     
        }
    }
}
