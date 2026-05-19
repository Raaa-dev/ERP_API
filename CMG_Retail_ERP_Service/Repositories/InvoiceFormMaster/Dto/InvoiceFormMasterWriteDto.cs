namespace CMG_Retail_ERP_Service.Repositories.InvoiceFormMaster.Dto
{
    public class InvoiceFormMasterWriteDto
    {
        public int StoreId { get; set; }
        public DateOnly EffectiveDate { get; set; }
        public string TaxableCustomerPrefix { get; set; } = null!;
        public string NonTaxableCustomerPrefix { get; set; } = null!;
        public string CreditNotePrefix { get; set; } = null!;
        public string DebitNotePrefix { get; set; } = null!;
        public int CompanyId { get; set; }
        //public string FormId { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
}
