using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;

namespace CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto
{
    public class DeliveryOrderDetailReadDto
    {
        public int Id { get; set; }
        
        public int ItemId { get; set; }
        
        public string? ItemDescription { get; set; }
        
        public string? ItemCode { get; set; }
        
        public string? UomDescription { get; set; }
        
        public int DeliveryOrderId { get; set; }
        public int SoDetailId { get; set; }
        public decimal Qty { get; set; }
        
        public decimal OriginalQty { get; set; }
        public string? BatchNumber { get; set; }
        
        public string TaxCode { get; set; }
        public DateOnly? ExpiryDate { get; set; }

        // Linked SO detail info (optional, for display)
        public SaleOrderDetailReadDto? SoDetail { get; set; }
    }
}
