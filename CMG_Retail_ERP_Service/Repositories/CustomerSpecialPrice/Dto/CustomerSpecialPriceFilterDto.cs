namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    public class CustomerSpecialPriceFilterDto
    {
        public int? CustomerId { get; set; }
        public string? RuleId { get; set; }
        public string? RuleDescription { get; set; }

        /// <summary>
        /// true = Active, false = Inactive, null = All
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
