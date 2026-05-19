using System.ComponentModel.DataAnnotations;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransferVerifyIn.Dto
{
    public class StoreTransferVerifyInUpdateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Transfer ID must be positive.")]
        [Required(ErrorMessage = "Transfer ID is required.")]
        public int TransferId { get; set; }

        [Required(ErrorMessage = "Transfer Details are required.")]
        [MinLength(1, ErrorMessage = "At least one transfer detail is required.")]
        public List<StoreTransferVerifyInUpdateDetailDto> TransferVerifyInDetails { get; set; } = new List<StoreTransferVerifyInUpdateDetailDto>();
    }
    
    public class StoreTransferVerifyInUpdateDetailDto
    {
        [Required(ErrorMessage = "Transfer Detail ID is required.")]
        public int TransferDetailId { get; set; }

        [Range(1, 1000000, ErrorMessage = "Received quantity must be greater than zero and below 1000000.")]
        [Required(ErrorMessage = "Received quantity is required.")]
        public decimal ReceivedQty { get; set; }
    }
}