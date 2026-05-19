using System.ComponentModel.DataAnnotations;

namespace CMG_Retail_ERP_Service.Repositories.MembershipMaster.Dto
{
    public class MembershipMasterUpdateDto
    {
        [Required]
        [StringLength(20, ErrorMessage = "Membership Code cannot exceed 20 characters.")]
        public string MembershipCode { get; set; } = null!;

        [Required]
        [StringLength(100, ErrorMessage = "Membership Name cannot exceed 20 characters.")]
        public string MembershipName { get; set; } = null!;

        public bool IsActive { get; set; }
    }
}
