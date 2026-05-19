using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.StoreTransfer.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransferVerifyIn.Dto
{
    public class StoreTransferVerifyInDetailReadDto
    {
        public int Id { get; set; }
        public int TransferVerifyInHeaderId { get; set; }
        public int TransferDetailId { get; set; }
        public int ItemStoreId { get; set; }

        public decimal ReceivedQty { get; set; }

        public int ItemId { get; set; }
        
        public ItemMasterReadDto Item { get; set; } = null!;

        public ItemStoreMapReadDto ItemStore { get; set; } = null!;
        public StoreTransferDetailReadDto TransferDetail { get; set; } = null!;
    }
}