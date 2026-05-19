using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto
{
    public class GoodReturnDetailReadDto
    {
        public int Id { get; set; }

        public int GrnId { get; set; }

        public int ItemStoreId { get; set; }

        public decimal Qty { get; set; }

        /// <summary>
        /// Batch number of the item being returned.
        /// </summary>
        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        public int ItemId { get; set; }

        public decimal QtyReserved { get; set; }


        public decimal? QtyRemaining { get; set; }

        public long? InventoryBatchId { get; set; }


        public InventoryBatchReadDto? InventoryBatch { get; set; }

        public ItemMasterReadDto Item { get; set; } = null!;

        public ItemStoreMapReadDto ItemStore { get; set; } = null!;

        public decimal? QtyOnHand { get; set; }
    }
}
