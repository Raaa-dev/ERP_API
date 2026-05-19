namespace CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto
{
    public class DeliveryOrderDetailUpdateDto
    {
        public int Id { get; set; }
        public decimal Qty { get; set; }

        public int SoDetailId { get; set; }
        public string? BatchNumber { get; set; }
        public DateOnly? ExpiryDate { get; set; }
    }
}
