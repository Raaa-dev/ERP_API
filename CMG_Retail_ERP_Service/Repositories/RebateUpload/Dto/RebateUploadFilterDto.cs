namespace CMG_Retail_ERP_Service.Repositories.RebateUpload.Dto
{
    public class RebateUploadFilterDto
    {
        public bool? Status { get; set; } 
        public DateOnly? CreatedDateStart { get; set; }
        public DateOnly? CreatedDateEnd { get; set; }
    }
}