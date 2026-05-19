using System.ComponentModel.DataAnnotations;

namespace CMG_Retail_ERP_Service.Repositories.ExchangeRateMaster.Dto
{
    public class ExchangeRateMasterWriteDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int FromCurrencyId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int ToCurrencyId { get; set; }

        [Required]
        [Range(0.000001, double.MaxValue, ErrorMessage = "ExchangeRateValue must be greater than 0.")]
        public decimal ExchangeRateValue { get; set; }

        [Required]
        public DateOnly EffectiveDate { get; set; }

        public bool IsActive { get; set; } = true;
    }


}
