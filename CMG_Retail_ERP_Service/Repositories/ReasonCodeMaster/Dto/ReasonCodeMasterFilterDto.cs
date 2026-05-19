using CMG_Retail_ERP_Service.Enums;

namespace CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto
{
    public class ReasonCodeMasterFilterDto
    {
        public string? ReasonCode { get; set; }
        public string? ReasonDescription { get; set; }
        public string? ReasonType { get; set; }
        public string? ReasonGroup { get; set; }
        public bool? IsActive { get; set; }
    }

}
