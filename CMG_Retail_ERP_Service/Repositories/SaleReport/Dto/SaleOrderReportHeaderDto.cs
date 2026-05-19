namespace CMG_Retail_ERP_Service.Repositories.SaleReport.Dto
{
    public class SaleOrderReportHeaderDto
    {
        public string? Title { get; set; }
        public string? Store{ get; set; }
        public string? Company { get; set; }
        public string? DocumentType { get; set; }
        public DateOnly? FromTransactionDate { get; set; }
        public DateOnly? ToTransactionDate { get; set; }
        public string? PrintBy { get; set; }
        public DateOnly? PrintedDate { get; set; }
        
    }
}
