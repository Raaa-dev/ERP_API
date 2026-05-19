using CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto;

namespace CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto
{
    public class SaleOrderInvoiceReadDto
    {
        public int Id { get; set; }

        public int DeliveryOrderId { get; set; }
        public DateOnly? CreateAt { get; set; }
        
        public string? StoreName { get; set; }
        
        public string? DeliveryOrderNumber { get; set; }

        public string? InvoiceNumber { get; set; }

        public decimal? TotalAmount { get; set; }

        public string? Status { get; set; }
        
        public string? CreditTerm { get; set; }
        public int? CompanyId { get; set; }
        
        public string? CompanyName { get; set; }
    
        public int? CreatedByUserId { get; set; }
        
        public string? CreatedBy { get; set; }
        
        public DateTime? CreatedDate { get; set; }
        
        public string? UpdateBy { get; set; }
        
        public DateTime? UpdateDate { get; set; }
        
        public string? SalePerson { get; set; }
        
        public string CustomerName { get; set; }


     
        public DateTime? CreatedAt { get; set; }

        public List<SaleOrderInvoiceDetailReadDto>? SaleOrderInvoiceDetails { get; set; } = new();
        
        public DeliveryOrderReadDto DeliveryOrder { get; set; } = new();
        

     
        public int? UpdatedByUserId { get; set; }
        public string? UpdatedByUser { get; set; }

        
        public DateTime? UpdatedAt { get; set; }
    }
}