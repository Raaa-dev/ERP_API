using System.ComponentModel.DataAnnotations;

namespace CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto
{
    public class SalesOrderCreateDto
    {
        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int StoreId { get; set; }

        [Required]
        public DateOnly TransactionDate { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int SalePersonUserId { get; set; }


        [StringLength(50)]
        public string? Channel { get; set; }

        public string? CustomerReference { get; set; }

        [Required]
        public DateOnly DeliveryDate { get; set; }

        [Required]
        [StringLength(500)]
        public string BillingAddress { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string Transporter { get; set; } = null!;
        [Required]
        public decimal TotalAmount { get; set; } 

        [Required]
        public decimal TotalTaxAmount { get; set; }

        [Required]
        [StringLength(500)]
        public string ShippingAddress { get; set; } = null!;
        
        
        public decimal TotalOrderedQty { get; set; }

        public decimal TotalDeliveredQty { get; set; }

        public decimal TotalCancelledQty { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one sales order detail is required")]
        public List<SaleOrderDetailCreateDto> SaleOrderDetails { get; set; } = new();
    }
}
