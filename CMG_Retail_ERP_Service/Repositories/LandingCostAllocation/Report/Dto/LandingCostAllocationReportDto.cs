using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace CMG_Retail_ERP_Service.Repositories.LandingCostAllocation.Report.Dto
{
    public class LandingCostAllocationReportDto
    {
        public class LandingCostAllocationReportFilterModel
        {
            [Required(ErrorMessage = "Company is required.")]
            public int? CompanyId { get; set; }

            [Required(ErrorMessage = "Store is required.")]

            public int? StoreId { get; set; }

            public int? SupplierId { get; set; }

            public int? ContractId { get; set; }

            public string? DocumentNo { get; set; }

            public string? ReceivingNo { get; set; }

            public string? SkuCode { get; set; }

            public DateOnly? CreatedDateStart { get; set; }

            public DateOnly? CreatedDateEnd { get; set; }

            public DateOnly? UpdatedDateStart { get; set; }

            public DateOnly? UpdatedDateEnd { get; set; }
        }

        public class LandingCostAllocationReportExcelModel
        {
          

            [DisplayName("Store")]
            public string? Store { get; set; }

            [DisplayName("Created Date")]
            public string? CreatedDate { get; set; }

            [DisplayName("UpdatedDate")]
            public string? UpdatedDate { get; set; }

            [DisplayName("Created By")]
            public string? CreatedBy { get; set; }

            [DisplayName("Updated By")]
            public string? UpdatedBy { get; set; }

            [DisplayName("Document Number")]
            public string? DocumentNumber { get; set; }

            [DisplayName("Receiving Number")]
            public string? ReceivingNumber { get; set; }

            [DisplayName("Item Code")]
            public string? ItemCode { get; set; }

            [DisplayName("Item Name")]
            public string? ItemName { get; set; }

            [DisplayName("Barcode")]
            public string? Barcode { get; set; }

            [DisplayName("UOM")]
            public string? UOM { get; set; }

            [DisplayName("Quantity")]
            public string? Quantity { get; set; }

            [DisplayName("Unit Cost")]
            public string? UnitCost { get; set; }

            [DisplayName("Total Received Cost")]
            public string? TotalReceivedCost { get; set; }

            [DisplayName("LCF Cost Allocation")]
            public string? LCFCostAllocation { get; set; }

            [DisplayName("Final Item Cost")]
            public string? FinalItemCost { get; set; }


        }



    }
}
