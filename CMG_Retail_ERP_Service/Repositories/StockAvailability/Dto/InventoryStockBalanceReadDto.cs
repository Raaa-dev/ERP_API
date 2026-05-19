using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StockAvailability.Dto
{
    public class InventoryStockBalanceReadDto
    {
        public int StoreId { get; set; }

        public int ItemId { get; set; }

        public long? BatchId { get; set; }

        public decimal QtyOnHand { get; set; }

        public decimal QtyReserved { get; set; }

        /// <summary>
        /// Auto generated qty_available = qty_on_hand - qty_reserved
        /// </summary>
        public decimal? QtyAvailable { get; set; }

        public DateTime? LastUpdated { get; set; }

        public decimal QtyOnOrder { get; set; }

        public decimal QtyOnAllocated { get; set; }

        public decimal QtyOnLcf { get; set; }

        public List<InventoryTransactionPendingDto> PendingAllocatedTransactions { get; set; } = new();
        public ItemMasterReadDto Item { get; set; } = null!;

        public PurchaseRequestCompanyReadDto? Company { get; set; }

        public PurchaseRequestStoreReadDto? Store { get; set; }

        public InventoryBatchReadDto? Batch { get; set; }

    }


}
