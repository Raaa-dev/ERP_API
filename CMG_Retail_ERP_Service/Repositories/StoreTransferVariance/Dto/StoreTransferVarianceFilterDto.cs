namespace CMG_Retail_ERP_Service.Repositories.StoreTransferVariance.Dto
{
    public class StoreTransferVarianceFilterDto
    {
        public string? TransferNumber { get; set; }

        public int? FromStoreId { get; set; }
        public int? ToStoreId { get; set; }


        /// <summary>
        /// DRAFTED, SUBMITTED, REJECTED, COLLECTED
        /// 
        /// •	Drafted: User created return.
        /// •	Submitted: User submitted return for approve.
        /// •	Rejected: User rejected submit transaction.
        /// </summary>
        public string? Status { get; set; } = null!;

        public int? DivisionId { get; set; }

        public int? CompanyId { get; set; }

        public int? ReasonCodeId { get; set; }

        public int? CreatedById { get; set; }

        public DateOnly? CreatedDateStart { get; set; }
        public DateOnly? CreatedDateEnd { get; set; }
        
    }
}