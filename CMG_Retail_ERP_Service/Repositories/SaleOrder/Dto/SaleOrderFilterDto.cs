namespace CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto
{
    public class SalesOrderFilterDto
    {
        public int? StoreId { get; set; }
        public int? CompanyId { get; set; }
        public int? CustomerId { get; set; }
        public int? SalePersonUserId { get; set; }
        public string? Channel { get; set; }
        public string? Status { get; set; }
        public string? Transporter { get; set; }
        public DateOnly? TransactionDateFrom { get; set; }
        public DateOnly? TransactionDateTo { get; set; }
        public DateOnly? DeliveryDateFrom { get; set; }
        public DateOnly? DeliveryDateTo { get; set; }
        public int? CreatedById { get; set; }
        
        public int? ApprovedById { get; set; }
        public bool? IsAwaitingApproval { get; set; }
    }
}
