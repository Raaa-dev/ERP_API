using CMG_Retail_ERP_Service.Repositories.MembershipMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.MembershipAccount.Dto
{
    public class MembershipAccountReadDto
    {
        public int Id { get; set; }
        public string MembershipAccountId { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int CurrentTierId { get; set; }
        public DateOnly? Birthday { get; set; }
        public string? Email { get; set; }
        public string? Size { get; set; }
        public int CreatedStoreId { get; set; }
        public string? Comments { get; set; }
        public MembershipMasterReadDto? Membership { get; set; }
        public bool IsActive { get; set; }

        public string CurrentTierName { get; set; } = "";
        public string MembershipName { get; set; } = "";
        public string CreatedStoreName { get; set; } = "";

        public int? CreatedByUserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
