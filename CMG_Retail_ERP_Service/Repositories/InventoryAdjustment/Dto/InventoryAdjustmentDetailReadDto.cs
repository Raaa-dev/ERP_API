using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.InventoryAdjustment.Dto
{
    public class InventoryAdjustmentDetailReadDto
    {
        public int Id { get; set; }

        public int InventoryAdjustmentId { get; set; }

        public int ItemStoreId { get; set; }

        /// <summary>
        /// To input qty for adjust. Total Qty –/+ Qty to adjust.
        /// </summary>
        public decimal QtyToAdjust { get; set; }

        /// <summary>
        /// To input cost for adjust. Total cost –/+ cost to adjust.
        /// </summary>
        public decimal CostToAdjust { get; set; }

        public string? BatchNumber { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        public int ItemId { get; set; }

        public decimal RemainingQty { get; set; }

        public decimal CurrentItemCost { get; set; }

        public ItemMasterReadDto? Item { get; set; }

        public ItemStoreMapReadDto? ItemStore { get; set; }



    }
}
