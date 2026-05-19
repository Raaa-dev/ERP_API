using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Helpers.ExcelHelper.cs;

namespace CMG_Retail_ERP_Service.Repositories.Report.InventoryReport.Dto
{
    public class ImplodeExplodeReportDto
    {
        public class ImplodeExplodeFilterModel
        {
            [Required(ErrorMessage = "Company is required.")]
            public int CompanyId { get; set; }

            public int? StoreId { get; set; }

            public string? DocumentNumber { get; set; }

            public string? PrepackItem { get; set; }

            public int? ReasonCodeId { get; set; }

        }
        
        public class ImplodeExplodeExcelModel
        {
            [DisplayName("Company Name")]
            public string? CompanyNameEn { get; set; }

            [DisplayName("Store Name")]
            public string? StoreNameEn { get; set; }

            [DisplayName("Document Number")]
            public string? DocumentNumber { get; set; }

            [DisplayName("PrePack Item")]
            public string? PrePackItem { get; set; }

            //prePack SKU
            [DisplayName("UOM Code PrePack SKU")]
            public string? UomPrePackSKU { get; set; }

            //prePack SKU
            [DisplayName("Batch No PrePack SKU")]
            public string? BatchNoPrePackSKU { get; set; }

            //prePack SKU
            [DisplayName("Expiry Date PrePack SKU")]
            public string? ExpiryDatePrePackSKU { get; set; }

            //prePack item imploded
            [DisplayName("Prepack QTY")]
            public string? PrepackQty { get; set; }

            //inner item of prePack SKU
            [DisplayName("Inner Item")]
            public string? InnerItem { get; set; }

            //inner SKU
            [DisplayName("UOM Code Inner SKU")]
            public string? UomInnerSKU { get; set; }

            ////inner SKU
            //[DisplayName("Batch No Inner SKU")]
            //public string? BatchNoInnerSKU { get; set; }

            ////inner SKU
            //[DisplayName("Expiry Date Inner SKU")]
            //public string? ExpiryDateInnerSKU { get; set; }

            //prePack SKU
            [DisplayName("Inner QTY")]
            public string? InnerQty { get; set; }

            [DisplayName("Reason Code")]
            public string? ReasonCode { get; set; }

            [DisplayName("Status")]
            public string? Status { get; set; }
        }
    }
}
