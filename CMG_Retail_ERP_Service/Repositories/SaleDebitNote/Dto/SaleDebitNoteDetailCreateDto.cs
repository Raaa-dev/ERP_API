using System.ComponentModel.DataAnnotations;

namespace CMG_Retail_ERP_Service.Repositories.SaleDebitNote.Dto
{
    public class SaleDebitNoteDetailCreateDto
    {
        [Required]
        public int SoInvoiceDebitNoteId {get; set;}
        [Required]
        public int ItemStoreId {get; set;}
        [Required]
        public decimal Qty {get; set;}
        
        public string? BatchNumber {get; set;}
        
        public  DateOnly? ExpiryDate {get; set;}

        public int SoInvoiceCreditNoteDetailId {get; set;}
        
    }
}