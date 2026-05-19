using System.ComponentModel.DataAnnotations;

namespace CMG_Retail_ERP_Service.Repositories.SaleDebitNote.Dto
{
    public class SaleDebitNoteUpdateDto
    {
        public int Id { get; set; }

        public int CreditNoteId { get; set; }

        public string? CreditNoteNumber { get; set; }                                                       

        public DateOnly CreatedDate { get;set; }

        public decimal TotalAmount { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one detail is required")]
        public List<SaleDebitNoteDetailUpdateDto> SoInvoiceDebitNoteDetails { get; set; } = new();
    }
}