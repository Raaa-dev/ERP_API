namespace CMG_Retail_ERP_Service.Repositories.SaleDebitNote.Dto
{
    public class SaleDebitNoteDetailUpdateDto
    {
        public int Id { get; set; }

        public string? ItemCode { get; set; }

        public int SoInvoiceCreditNoteDetailId { get; set; }

        public int SoInvoiceDebitNoteId { get; set; }
        public decimal Qty { get; set; }
    }
}