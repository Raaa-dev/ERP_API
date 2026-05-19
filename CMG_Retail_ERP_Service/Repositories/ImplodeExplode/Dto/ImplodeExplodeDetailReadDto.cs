using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ImplodeExplode.Dto
{
    public class ImplodeExplodeDetailReadDto
    {
        public int Id { get; set; }

        public int ImplodeExplodeId { get; set; }

        public int GeneralItemStoreId { get; set; }

        public decimal MasterQty { get; set; }

        public int InnerItemId { get; set; }

        public ItemMasterReadDto InnerItem { get; set; } = null!;

        public decimal? QtyOnHand { get; set; }
        /// <summary>
        /// Inner qty = Master item qty * BOM Qty
        /// </summary>
        public decimal InnerQty { get; set; }

        public decimal UnitCost { get; set; }

        public decimal TotalCost { get; set; }

        public decimal TotalCost2dp { get; set; }

        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        public long? InventoryBatchId { get; set; }

        public InventoryBatchReadDto? InventoryBatch { get; set; }


        public ItemStoreMapReadDto GeneralItemStore { get; set; } = null!;

    }
}
