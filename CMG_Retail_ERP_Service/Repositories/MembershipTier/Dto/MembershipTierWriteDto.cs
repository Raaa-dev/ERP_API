namespace CMG_Retail_ERP_Service.Repositories.MembershipTier.Dto
{
    public class MembershipTierWriteDto
    {
        public int MembershipId { get; set; }
        public string TierDescription { get; set; } = null!;
        public decimal ThresholdAmount { get; set; }
        public decimal TierDiscountPercentage { get; set; }
        public bool IsAllowAdditionalDiscount { get; set; }
        public bool IsUsed { get; set; }
        public List<MembershipTierItemMapWriteDto>? MembershipTierItemMap { get; set; }
    }

    public class MembershipTierItemMapWriteDto
    {
        public int MembershipTierId { get; set; }
        public int ItemId { get; set; }
    }
}
