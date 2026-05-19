namespace CMG_Retail_ERP_Service.Repositories.SaleCreditNote.Dto
{
    public class SaleCreditNoteDetailUpdateDto
    {
        public int Id { get; set; }
        public decimal Qty { get; set; }

        public decimal? TotalAmount { get; set; }
        public decimal? TaxAmount { get; set; }
    }
}