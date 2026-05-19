using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto
{
    public class StockTakeAuditReportDto
    {
        public class StockTakeAuditFilterModel
        {
            [Required(ErrorMessage = "Company is required.")]
            public int CompanyId { get; set; }

            [Required(ErrorMessage = "Store is required.")]
            public int? StoreId { get; set; }

            [Required(ErrorMessage = "Plan ID is required.")]
            public string? PlanId { get; set; }

            public string? StockTakePlan { get; set; }
        }

        public class StockTakeAuditExcelModel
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

            [DisplayName("Action")]
            public string? Action { get; set; }

            [DisplayName("Counted Qty")]
            public string? CountedQty { get; set; }


        }



    }
}
