namespace CMG_Retail_ERP_Service.Repositories.ExchangeRateMaster.Dto
{
    public class ExchangeRateMasterUpdateDto
    {
        public int FromCurrencyId { get; set; }
        public int ToCurrencyId { get; set; }
        public decimal ExchangeRateValue { get; set; }
        public DateOnly EffectiveDate { get; set; }
    }
}
