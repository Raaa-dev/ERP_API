namespace CMG_Retail_ERP_Service.Repositories.SaleReport.Dto
{
    public class SaleOrderReportFilterDto
    {
        public int? StoreId { get; set; }

        public List<int?> StoreIds { get; set; }
        public int? CompanyId { get; set; }
        public int? CustomerId { get; set; }
        public string? DocumentType { get; set; }
        public string? ReportType { get; set; }
        public string? Status { get; set; }
        public string? CreateDate { get; set; }
        public string? UpdatedDate { get; set; }
        public int? SalePersonUserId { get; set; }
        public string? ItemCode { get; set; }
    }
}
