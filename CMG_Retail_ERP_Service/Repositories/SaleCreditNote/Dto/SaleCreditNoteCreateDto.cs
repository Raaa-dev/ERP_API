using System.ComponentModel.DataAnnotations;
using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;

namespace CMG_Retail_ERP_Service.Repositories.SaleCreditNote.Dto
{
    public class SaleCreditNoteCreateDto
    {
        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int StoreId { get; set; }
        
        [Required]
        public string? InvoiceNumber { get; set; }
        
        [Required]
        public int? OriginalInvoiceId { get; set; }

        [Required]
        public DateOnly CreatedDate { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int SalePersonUserId { get; set; }

        [Required]
        [StringLength(50)]
        public string Channel { get; set; } = null!;

        public string? CustomerReference { get; set; }

        [Required]
        public DateOnly DeliveryDate { get; set; }
        
        
        [Required]
        public DateOnly TransactionDate { get; set; }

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
        
        // public string? Status { get; set; }
        // public decimal TotalOrderedQty { get; set; }
        //
        // public decimal TotalDeliveredQty { get; set; }
        //
        // public decimal TotalCancelledQty { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one sales Credit Note detail is required")]
        public List<SaleCreditNoteDetailCreateDto> SoInvoiceCreditNoteDetails
        { get; set; } = new();
    }
}