

namespace CMG_Retail_ERP_Service.Repositories.MembershipAccount.Dto
{
    public class MembershipAccountWriteDto
    {
        public string MembershipAccountId { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int CurrentTierId { get; set; }
        public DateOnly? Birthday { get; set; }
        public string? Email { get; set; }
        public string? Size { get; set; }
        public int CreatedStoreId { get; set; }
        public string? Comments { get; set; }
        public int MembershipId { get; set; }
        public bool IsActive { get; set; }
    }
}
