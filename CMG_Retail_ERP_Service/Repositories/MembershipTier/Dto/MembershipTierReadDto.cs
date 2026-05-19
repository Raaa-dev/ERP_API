using CMG_Retail_ERP_Service.Repositories.MembershipMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.MembershipTier.Dto
{
    public class MembershipTierReadDto
    {
        public int Id { get; set; }
        public MembershipMasterReadDto? Membership { get; set; }
        public string TierDescription { get; set; } = null!;
        public decimal ThresholdAmount { get; set; }
        public decimal TierDiscountPercentage { get; set; }
        public bool IsAllowAdditionalDiscount { get; set; }
        public bool IsUsed { get; set; }
        public List<MembershipTierItemMapReadDto> MembershipTierItemMaps { get; set; } = new();
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class MembershipTierItemMapReadDto
    {
        public int Id { get; set; }
        public string ItemCode { get; set; } = null!;
        public string ItemDescriptionEn { get; set; } = null!;
        public string ItemDescriptionKh { get; set; } = null!;
        public string? Status { get; set; }
    }
}
