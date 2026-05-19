using CMG_Retail_ERP_Service.Repositories.Tax.Dto;

namespace CMG_Retail_ERP_Service.Repositories.RebateCodeMaster.Dto
{
    public class RebateCodeMasterReadDto
    {
        public int Id { get; set; }
        public string RebateCode { get; set; } = null!;
        public string RebateDescription { get; set; } = null!;
        public bool IsReallocateToStore { get; set; }
        public string GlCode { get; set; } = null!;
        public int TaxId { get; set; }
        public bool IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public TaxReadDto Tax { get; set; } = null!;
    }
}
