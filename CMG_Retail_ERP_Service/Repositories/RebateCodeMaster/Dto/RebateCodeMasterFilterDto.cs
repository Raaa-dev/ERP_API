namespace CMG_Retail_ERP_Service.Repositories.RebateCodeMaster.Dto
{
    public class RebateCodeMasterFilterDto
    {
        public string? RebateCode { get; set; }
        public string? RebateDescription { get; set; }
        public string? GlCode { get; set; }
        public bool? IsReallocateToStore { get; set; }
        public bool? IsActive { get; set; }
    }
}
