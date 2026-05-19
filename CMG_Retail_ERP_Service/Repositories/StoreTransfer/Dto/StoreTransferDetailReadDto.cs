using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransfer.Dto
{
    public class StoreTransferDetailReadDto
    {
        
        public int Id { get; set; }
        public int TransferHeaderId { get; set; }
        public int ItemStoreId { get; set; }

        public decimal Qty { get; set; }

        /// <summary>
        /// Batch number of the item being returned.
        /// </summary>
        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        public int ItemId { get; set; }

        public InventoryBatchReadDto? InventoryBatch { get; set; }

        public ItemMasterReadDto Item { get; set; } = null!;

        public ItemStoreMapReadDto ItemStore { get; set; } = null!;
    }
}