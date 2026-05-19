using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.UOM.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto
{
    public class PurchaseOrderDetailReadDto
    {
        public int Id { get; set; }

        public int PoId { get; set; }

        public int ItemStoreId { get; set; }

        /// <summary>
        /// System displaying order UOM of each item code from item master setup
        /// </summary>
        public int OrderUomId { get; set; }

        /// <summary>
        /// Displaying order quantity of the item code, approver can choose to change the item order quantity
        /// </summary>
        public decimal OrderQty { get; set; }

        /// <summary>
        /// Formulation: Order UOM * Order quantity
        /// </summary>
        public decimal TotalOrder { get; set; }

        /// <summary>
        /// Allow user to input FOC quantity per
        /// </summary>
        public decimal? FocQty { get; set; }

        /// <summary>
        /// Displaying unit cost of the item with incl tax or excl tax base on item master.
        /// </summary>
        public decimal UnitCost { get; set; }

        /// <summary>
        /// Displaying total unit cost of the item
        /// formulation: order_qty * unit_cost
        /// </summary>
        public decimal NetCost { get; set; }

        public decimal UomQtyPerCase { get; set; }

        public decimal PurchaseTaxRatePercentage { get; set; }

        public decimal UnitCostExclTax { get; set; }

        public decimal NetCostExclTax { get; set; }

        public decimal LineReceivedQty { get; set; }

        public decimal LineFocReceivedQty { get; set; }

        public decimal LineRemainingQty { get; set; }

        public decimal? LineFocRemainingQty { get; set; }

        public ItemMasterReadDto? Item { get; set; }

        public UOMReadDto? OrderUom { get; set; }

        public ItemStoreMapReadDto? ItemStore { get; set; }

    }
}
