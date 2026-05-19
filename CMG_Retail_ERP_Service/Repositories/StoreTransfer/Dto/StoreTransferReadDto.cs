using CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StoreTransfer.Dto
{
    public class StoreTransferReadDto
    {
        public int Id { get; set; }
        public string TransferNumber { get; set; } = null!;
        public int CompanyId { get; set; }
        public int FromStoreId { get; set; }
        public int ToStoreId { get; set; }
        public int DivisionId { get; set; }
        public int? ReasonCodeId { get; set; }
        public string? Remark { get; set; }

        /// <summary>
        /// DRAFTED, SUBMITTED, REJECTED, APPROVED, VERIFIED, COMPLETED
        /// </summary>
        public string Status { get; set; } = null!;

        public string? ApprovalStatus { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? VerifiedByUserId { get; set; }
        public DateTime? VerifiedAt { get; set; }

        // ==========================
        // NESTED READ DTOs (Breaks Circular Refs)
        // ==========================


        public TransferCompanyReadDto Company { get; set; } = null!;
        public TransferStoreReadDto FromStore { get; set; } = null!;
        public TransferStoreReadDto ToStore { get; set; } = null!;
        public ReasonCodeMasterReadDto? ReasonCode { get; set; } // Reusing existing DTO

        public List<StoreTransferDetailReadDto>? TransferDetails { get; set; }
        public List<WorkflowStatusHistoryReadDto>? WorkflowStatusHistories { get; set; }
    }

    public class TransferCompanyReadDto
    {
        public int Id { get; set; }
        public string CompanyCode { get; set; } = null!;
        public string CompanyNameEn { get; set; } = null!;
        public string TaxRegistrationNo { get; set; } = null!;
    }

    public class TransferStoreReadDto
    {
        public int Id { get; set; }
        public string StoreCode { get; set; } = null!;
        public string StoreNameEn { get; set; } = null!;
        public string StoreShortName { get; set; } = null!;
    }
}