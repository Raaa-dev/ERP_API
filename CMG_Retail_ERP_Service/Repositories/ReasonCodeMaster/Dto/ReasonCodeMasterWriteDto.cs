namespace CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto
{
    public class ReasonCodeMasterWriteDto
    {
        public string ReasonCode { get; set; } = null!;
        public string ReasonCodeDescription { get; set; } = null!;
        public string ReasonType { get; set; }
        public string ReasonGroup { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
