using System.ComponentModel.DataAnnotations;

namespace CMG_Retail_ERP_Service.Repositories.SaleCreditNote.Dto
{
    public class SaleCreditNoteUpdateDto
    {

        public decimal? TotalAmount { get; set; }
        public decimal? TotalTaxAmount { get; set; }
        [Required]
        [MinLength(1, ErrorMessage = "At least one detail is required")]
        public List<SaleCreditNoteDetailUpdateDto> soInvoiceCreditNoteDetails { get; set; } = new();

    }
}