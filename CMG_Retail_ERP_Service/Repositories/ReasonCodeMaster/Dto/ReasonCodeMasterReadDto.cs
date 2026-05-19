namespace CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto
{
    public class ReasonCodeMasterReadDto
    {
        public int Id { get; set; }
        public string ReasonCode { get; set; } = null!;
        public string ReasonCodeDescription { get; set; } = null!;
        public string ReasonType { get; set; } = null!;
        public string ReasonGroup { get; set; } = null!;
        public bool IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
