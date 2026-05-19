namespace CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto
{
    public class DeliveryOrderDetailCreateDto
    {
        public int SoDetailId { get; set; }
        public decimal Qty { get; set; }
        public string? BatchNumber { get; set; }
        public DateOnly? ExpiryDate { get; set; }
    }
}
