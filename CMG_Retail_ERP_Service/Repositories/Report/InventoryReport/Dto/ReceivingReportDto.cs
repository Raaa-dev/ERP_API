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
    public class ReceivingReportDto
    {
        public class ReceivingFilterModel
        {
            [Required(ErrorMessage = "Company is required.")]
            public int CompanyId { get; set; }

            public int? StoreId { get; set; }

            public string? GrNumber { get; set; }

            public int? PoId { get; set; }

            public int? SupplierId { get; set; }

            public int? SupplierContractId { get; set; }

            public DateOnly? GrDate { get; set; }

            public DateOnly? CompletedGrDate { get; set; }

        }

        public class ReceivingExcelModel
        {
            [DisplayName("Company Name")]
            public string? CompanyNameEn { get; set; }

            [DisplayName("Store Name")]
            public string? StoreNameEn { get; set; }

            [DisplayName("PO Number")]

            public string? PoNumber { get; set; }

            [DisplayName("PO Date")]
            public string? PoDate { get; set; }

            [DisplayName("Receiving Number")]
            public string? ReceivingNumber { get; set; }

            [DisplayName("Receiving Date")]
            public DateOnly? ReceivingDate{ get; set; }

            [DisplayName("Receiving By")]
            public string? ReceivingBy { get; set; }

            [DisplayName("Completed Received Date")]
            public DateOnly? CompletedReceivedDate { get; set; }

            [DisplayName("Completed By")]
            public string? CompletedBy { get; set; }

            [DisplayName("Supplier PO")]
            public string? Supplier { get; set; }

            [DisplayName("SupplierContract")]
            public string? SupplierContract { get; set; }

            [DisplayName("Currency PO")]
            public string? Currency { get; set; }

            [DisplayName("Division of Item")]
            public string? DivisionItem { get; set; }

            [DisplayName("Division Description")]
            public string? DivisionDescription { get; set; }

            [DisplayName("Category Item")]
            public string? CategoryItem { get; set; }

            [DisplayName("Category Name")]
            public string? CategoryName { get; set; }

            [DisplayName("SubCategory Item")]
            public string? SubCategoryItem { get; set; }

            [DisplayName("SubCategory Description")]
            public string? SubCategoryDescription { get; set; }

            [DisplayName("Segment Item")]
            public string? SegmentItem { get; set; }

            [DisplayName("Segment Description")]
            public string? SegmentDescription { get; set; }

            [DisplayName("Status")]
            public string? Status { get; set; }

            [DisplayName("Item Code PO")]
            public string? ItemCode { get; set; }

            [DisplayName("Item Description")]
            public string? ItemDescription { get; set; }

            [DisplayName("Item BarCode")]
            public string? ItemBarCode { get; set; }

            [DisplayName("UOM")]
            public string? Uom{ get; set; }

            [DisplayName("Batch No")]
            public string? BatchNo { get; set; }

            [DisplayName("Expiry Date")]
            public string? ExpiryDate { get; set; }

            [DisplayName("PO Quantity")]
            public string? PoQuantity { get; set; }

            [DisplayName("PO FOC Quantity")]
            public string? PoFocQuantity { get; set; }

            [DisplayName("Received Quantity")]
            public string? ReceivedQuantity { get; set; }

            //To display item unit cost without tax amuont.
            [DisplayName("Unit Without Cost")]
            public string? UnitCost { get; set; }

            //To display cost tax code. - V0 = 0% - V1 = 10%
            [DisplayName("Cost Tax Code")]
            public string? CostTaxCode { get; set; }

            //To display cost tax amount of item.
            [DisplayName("Cost Tax Amount")]
            public string? CostTaxAmount { get; set; }

            //To display total item cost without tax.
            [DisplayName("Total Cost Without Tax")]
            public string? TotalCostWithOutTax { get; set; }

            //To display total item cost with tax.
            [DisplayName("Total Cost With Tax")]
            public string? TotalCostWithTax { get; set; }
        }
    }
}
