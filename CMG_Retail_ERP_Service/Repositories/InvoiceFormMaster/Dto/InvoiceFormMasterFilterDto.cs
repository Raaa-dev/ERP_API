namespace CMG_Retail_ERP_Service.Repositories.InvoiceFormMaster.Dto
{
    public class InvoiceFormMasterFilterDto
    {
        public int? CompanyId { get; set; }
        public int? StoreId { get; set; }
        public DateOnly? EffectiveDate { get; set; }
        public bool? IsActive { get; set; }
    }
}
