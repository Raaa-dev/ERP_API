using System.ComponentModel.DataAnnotations;

namespace CMG_Retail_ERP_Service.Repositories.SaleCreditNote.Dto
{
    public class SaleCreditNoteDetailCreateDto
    {
        [Required]
        public int SaleOrderInvoiceId {get; set;}
        [Required]
        public int ItemStoreId {get; set;}
        [Required]
        public decimal Qty {get; set;}
        
        public string? BatchNumber {get; set;}

        public decimal TotalAmount { get; set; }

        public decimal? TaxAmount { get; set; }

        public  DateOnly? ExpiryDate {get; set;}
        
    }
}