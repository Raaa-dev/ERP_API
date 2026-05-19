using System.ComponentModel.DataAnnotations;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransferVariance.Dto
{
    public class StoreTransferVarianceUpdateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Transfer ID must be positive.")]
        [Required(ErrorMessage = "Transfer ID is required.")]
        public int TransferId { get; set; }
        
        [Required(ErrorMessage = "Transfer Details are required.")]
        [MinLength(1, ErrorMessage = "At least one transfer detail is required.")]
        public List<StoreTransferVarianceUpdateDetailDto> TransferVarianceDetails { get; set; } = new();
    }
    
    public class StoreTransferVarianceUpdateDetailDto
    {
        [Required(ErrorMessage = "Transfer Detail ID is required.")]
        public int TransferDetailId { get; set; }

        [Range(0, 1000000, ErrorMessage = "To transfer store quantity must be equal or greater than zero and below 1000000.")]
        [Required(ErrorMessage = "To transfer store quantity is required.")]
        public decimal ToTransferStoreQty { get; set; }
        
        [Range(0, 1000000, ErrorMessage = "To receiver store quantity must be equal or greater than zero and below 1000000.")]
        [Required(ErrorMessage = "To receiver store quantity is required.")]
        public decimal ToReceiverStoreQty { get; set; }
    }
}
