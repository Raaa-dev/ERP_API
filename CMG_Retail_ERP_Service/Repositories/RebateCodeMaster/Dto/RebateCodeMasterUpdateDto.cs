namespace CMG_Retail_ERP_Service.Repositories.RebateCodeMaster.Dto
{
    public class RebateCodeMasterUpdateDto
    {
        public string RebateDescription { get; set; } = null!;
        public bool IsReallocateToStore { get; set; }
        public string GlCode { get; set; } = null!;
        public int TaxId { get; set; }
        public bool IsActive { get; set; }
    }
}
