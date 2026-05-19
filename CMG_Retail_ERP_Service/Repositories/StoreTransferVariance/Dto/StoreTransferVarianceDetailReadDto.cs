using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.StoreTransfer.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransferVariance.Dto
{
    public class StoreTransferVarianceDetailReadDto
    {
        public int Id { get; set; }
        public int TransferVarianceId { get; set; }
        public int TransferDetailId { get; set; }
        public int ItemId { get; set; }
        
        public int ItemStoreId { get; set; }

        public decimal VarianceQty { get; set; }

        public decimal? ToTransferStoreQty { get; set; }

        public decimal? ToReceiverStoreQty { get; set; }

        
        public ItemMasterReadDto Item { get; set; } = null!;

        public ItemStoreMapReadDto ItemStore { get; set; } = null!;
        public StoreTransferDetailReadDto TransferDetail { get; set; } = null!;
    }
}