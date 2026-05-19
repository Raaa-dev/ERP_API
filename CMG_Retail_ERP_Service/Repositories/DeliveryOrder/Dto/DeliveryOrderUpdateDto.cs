namespace CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto
{
    public class DeliveryOrderUpdateDto
    {
        public DateOnly DeliveryDate { get; set; }
        public DateOnly TransactionDate { get; set; }
        public int SalePersonUserId { get; set; }
        public int CustomerId { get; set; }
        public string BillingAddress { get; set; } = null!;
        public string ShippingAddress { get; set; } = null!;
        public string Transporter { get; set; } = null!;
        public string? CustomerReference { get; set; }
        public decimal? TotalQty { get; set; }
        
        public List<DeliveryOrderDetailUpdateDto> DeliveryOrderDetails { get; set; } = new();
    }
}
