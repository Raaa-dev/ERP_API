namespace CMG_Retail_ERP_Service.Repositories.ExchangeRateMaster.Dto
{
    public class ExchangeRateMasterFilterDto
    {
        public string? CurrencyCode { get; set; } // search both from/to currency code
        public string? CurrencyDescription { get; set; } // search both from/to desc
        public DateOnly? EffectiveDate { get; set; }
        public bool? IsActive { get; set; }
    }

}
