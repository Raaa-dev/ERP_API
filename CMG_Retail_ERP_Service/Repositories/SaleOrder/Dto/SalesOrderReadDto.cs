
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.Customer.Dto;
using CMG_Retail_ERP_Service.Repositories.DeliveryLocationMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto
{
    public class SalesOrderReadDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        

        public int StoreId { get; set; }
        public string? StoreName { get; set; }
        public DateOnly TransactionDate { get; set; }
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerCode { get; set; }
        public int SalePersonUserId { get; set; }
        public string? SalePersonName { get; set; }
        public string Channel { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string? CustomerReference { get; set; }
        public DateOnly DeliveryDate { get; set; }
        public string SaleOrderNumber { get; set; } = null!;
        public string BillingAddress { get; set; } = null!;
        public string Transporter { get; set; } = null!;
        public string ShippingAddress { get; set; } = null!;

        // Calculated totals from details
        public decimal TotalAmount { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public decimal GrandTotal { get; set; }

        // Details
        public List<SaleOrderDetailReadDto> SaleOrderDetails { get; set; } = new();
        
         public CompanyReadDto? Company { get; set; }
         
         public CustomerReadDto? Customer { get; set; }
         public CurrencyReadDto? Currency { get; set; }
         
         
         public DeliveryLocationReadDto? DeliveryLocation { get; set; }
        // Workflow history
        public List<WorkflowStatusHistoryReadDto> WorkflowStatusHistories { get; set; } = new();

        // Audit fields
        public int? CreatedByUserId { get; set; }
        public string? CreatedByUserName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }
        public string? UpdatedByUserName { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
    
     
}
