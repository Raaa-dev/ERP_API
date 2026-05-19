using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.InvoiceFormMaster.Dto
{
    public class InvoiceFormMasterReadDto
    {
        public int Id { get; set; }
        public string FormId { get; set; } = null!;
        public int StoreId { get; set; }
        public int CompanyId { get; set; }
        public InvoiceFormStoreReadDto? Store { get; set; }

        public InvoiceFormCompanyReadDto? Company { get; set; }

        public DateOnly EffectiveDate { get; set; }
        public string TaxableCustomerPrefix { get; set; } = null!;
        public string NonTaxableCustomerPrefix { get; set; } = null!;
        public string CreditNotePrefix { get; set; } = null!;
        public string DebitNotePrefix { get; set; } = null!;
        public bool IsActive { get; set; }

        // Audit
        public int? CreatedByUserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public UserReadDto? CreatedByUser { get; set; }


        //public int? UpdatedByUserId { get; set; }
        //public DateTime? UpdatedAt { get; set; }
    }

    public class InvoiceFormStoreReadDto
    {
        public int Id { get; set; }

        public string StoreCode { get; set; } = null!;

        public string StoreNameEn { get; set; } = null!;
    }

    public class InvoiceFormCompanyReadDto
    {
        public int Id { get; set; }
        
        public string CompanyCode { get; set; } = null!;

        public string CompanyNameEn { get; set; } = null!;
    }

}
