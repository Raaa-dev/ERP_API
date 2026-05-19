namespace CMG_Retail_ERP_Service.Repositories.MembershipMaster.Dto
{
    public class MembershipMasterReadDto
    {
        public int Id { get; set; }
        public string MembershipCode { get; set; } = null!;
        public string MembershipName { get; set; } = null!;
        public bool IsActive { get; set; }
        public bool IsUsed { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
