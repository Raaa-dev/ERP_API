namespace CMG_Retail_ERP_Service.Repositories.MembershipAccount.Dto
{
    public class MembershipAccountFilterDto
    {
        public string? MembershipAccountId { get; set; }
        public string? Email { get; set; }
        public int? MembershipId { get; set; }
        public int? CurrentTierId { get; set; }
        public int? CreatedStoreId { get; set; }
        public bool? IsActive { get; set; }
    }
}
