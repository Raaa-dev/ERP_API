namespace CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto
{
    public class ReasonCodeMasterUpdateDto
    {
        public string ReasonCodeDescription { get; set; } = null!;
        public string ReasonType { get; set; }
        public string ReasonGroup { get; set; }
        public bool IsActive { get; set; }
    }

}
