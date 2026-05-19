using CMG_Retail_ERP_Service.Repositories.Currency.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ExchangeRateMaster.Dto
{
    public class ExchangeRateMasterReadDto
    {
        public int Id { get; set; }

        public int FromCurrencyId { get; set; }
        public int ToCurrencyId { get; set; }

        public CurrencyReadDto FromCurrency { get; set; }
        public CurrencyReadDto ToCurrency { get; set; }

        public decimal ExchangeRateValue { get; set; }

        public DateOnly EffectiveDate { get; set; }

        public bool IsActive { get; set; }

        // Audit fields
        public int? CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }

        public int? UpdatedByUserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}