namespace CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto
{
    public class DeliveryOrderFilterDto
    {
        public int? StoreId { get; set; }
        public int? CompanyId { get; set; }
        public int? CustomerId { get; set; }
        public int? SalePersonUserId { get; set; }
        public int? SaleOrderId { get; set; }
        
        public string? SaleOrderNumber { get; set; }
        public string? Status { get; set; }
        public string? Transporter { get; set; }
        public DateOnly? DeliveryDateFrom { get; set; }
        public DateOnly? DeliveryDateTo { get; set; }
        public DateOnly? TransactionDateFrom { get; set; }
        public DateOnly? TransactionDateTo { get; set; }
    }
}
