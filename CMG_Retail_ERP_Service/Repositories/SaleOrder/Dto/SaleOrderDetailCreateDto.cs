using System.ComponentModel.DataAnnotations;

namespace CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto
{
    public class SaleOrderDetailCreateDto
    {
        [Required]
        public int ItemStoreId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public decimal Qty { get; set; }
        public string? BatchNumber { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Unit cost must be greater than or equal to 0")]
        public decimal UnitCost { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Unit price including tax must be greater than or equal to 0")]
        public decimal UnitPriceIncTax { get; set; }
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Unit price excluding tax must be greater than or equal to 0")]
        public decimal UnitPriceExclTax { get; set; }


        [Required]
        public int RetailTaxId { get; set; }
        
        public decimal Margin { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Tax rate percentage must be between 0 and 100")]
        public decimal RetailTaxRatePercentage { get; set; }
        
        public decimal TaxAmount { get; set; }
        

        public decimal DeliveredQty { get; set; }

        public decimal CancelledQty { get; set; }
        
        
        public decimal TotalAmount { get; set; }
    }

}
