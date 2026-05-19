namespace CMG_Retail_ERP_Service.Repositories.MembershipTier.Dto
{
    public class MembershipTierFilterDto
    {
        public int? MembershipId { get; set; }
        public string? TierDescription { get; set; }
        public bool? IsUsed { get; set; }
    }
}
