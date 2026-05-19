namespace CMG_Retail_ERP_Service.Repositories.MembershipTier.Dto
{
    public class MembershipTierUpdateDto
    {
        public int MembershipId { get; set; }
        public string TierDescription { get; set; } = null!;
        public decimal ThresholdAmount { get; set; }
        public decimal TierDiscountPercentage { get; set; }
        public bool IsAllowAdditionalDiscount { get; set; }
        public bool IsUsed { get; set; }
        public List<MembershipTierItemMapUpdateDto>? MembershipTierItemMap { get; set; }
    }

    public class MembershipTierItemMapUpdateDto
    {
        public int MembershipTierId { get; set; }
        public int ItemId { get; set; }
    }
}
