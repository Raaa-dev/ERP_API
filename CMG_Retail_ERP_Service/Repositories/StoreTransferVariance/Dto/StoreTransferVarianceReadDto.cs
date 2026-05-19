using CMG_Retail_ERP_Service.Repositories.StoreTransfer.Dto;
using CMG_Retail_ERP_Service.Repositories.StoreTransferVerifyIn.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransferVariance.Dto
{
    public class StoreTransferVarianceReadDto
    {
        public int Id { get; set; }
        public int TransferId { get; set; }
        
        /// <summary>
        /// DRAFTED, SUBMITTED, REJECTED, APPROVED
        /// </summary>
        public string Status { get; set; } = null!;
        
        public int? CreatedByUserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        public StoreTransferReadDto Transfer { get; set; } = null!;
        public List<StoreTransferVarianceDetailReadDto> TransferVarianceDetails { get; set; } = [];
        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }
    }
}