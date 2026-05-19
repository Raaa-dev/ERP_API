using System.ComponentModel.DataAnnotations;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransfer.Dto
{
    public class StoreTransferWriteDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Company ID must be positive.")]
        [Required(ErrorMessage = "Company ID is required.")]
        public int CompanyId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "From Store ID must be positive.")]
        [Required(ErrorMessage = "From Store ID is required.")]
        public int FromStoreId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "To Store ID must be positive.")]
        [Required(ErrorMessage = "To Store ID is required.")]
        public int ToStoreId { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Division ID must be positive.")]
        [Required(ErrorMessage = "Division ID is required.")]
        public int DivisionId { get; set; }
        public int? ReasonCodeId { get; set; }

        public string? Remark { get; set; }

        [Required(ErrorMessage = "Transfer Details are required.")]
        [MinLength(1, ErrorMessage = "At least one transfer detail is required.")]
        public List<StoreTransferWriteDetailDto> TransferDetails { get; set; } = new List<StoreTransferWriteDetailDto>();
    }

    public class StoreTransferWriteDetailDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Item Store ID must be positive.")]
        [Required(ErrorMessage = "Item Store ID is required.")]
        public int ItemStoreId { get; set; }

        [Range(1, 1000000, ErrorMessage = "Qty must be greater than zero and below 1000000.")]
        public decimal Qty { get; set; }

        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        public long? InventoryBatchId { get; set; }
    }
}