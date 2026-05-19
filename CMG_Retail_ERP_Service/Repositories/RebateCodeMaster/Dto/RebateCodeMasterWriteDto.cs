namespace CMG_Retail_ERP_Service.Repositories.RebateCodeMaster.Dto
{
    public class RebateCodeMasterWriteDto
    {
        public string RebateCode { get; set; } = null!;
        public string RebateDescription { get; set; } = null!;
        public bool IsReallocateToStore { get; set; } = false;
        public string GlCode { get; set; } = null!;
        public int TaxId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
