using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.Customer.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto
{
    public class DeliveryOrderReadDto
    {
        public int Id { get; set; }
        public string DeliveryOrderNumber { get; set; } = null!;
        public string SaleOrderNumber { get; set; } = null!;
        public int SaleOrderId { get; set; }
        public string? Status { get; set; }
        public DateOnly DeliveryDate { get; set; }
        public DateOnly TransactionDate { get; set; }
        public int CompanyId { get; set; }
        public int StoreId { get; set; }
        public int SalePersonUserId { get; set; }
        public int CustomerId { get; set; }
        
        public string BillingAddress { get; set; } = null!;
        public string ShippingAddress { get; set; } = null!;
        public string Transporter { get; set; } = null!;
        public string? CustomerReference { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedByUserId { get; set; }
        
        public decimal? TotalQty { get; set; }

        // Navigation
        public CompanyReadDto? Company { get; set; }
        public StoreReadDto? Store { get; set; }
        public CustomerReadDto? Customer { get; set; }
        public UserReadDto? SalePersonUser { get; set; }
        public UserReadDto? CreatedByUser { get; set; }
        public UserReadDto? UpdatedByUser { get; set; }
        public SalesOrderReadDto  SaleOrder { get; set; } = new();
        public List<DeliveryOrderDetailReadDto> DeliveryOrderDetails { get; set; } = new();
    }
}
