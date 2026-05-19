namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    public class CustomerSpecialPriceReadDto
    {
        public int Id { get; set; }

        public string RuleId { get; set; } = null!;
        public string RuleDescription { get; set; } = null!;

        public string PriceType { get; set; } = null!;

        public DateTime EffectiveStartDate { get; set; }
        public DateTime? EffectiveEndDate { get; set; }

        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = null!;

        public short PriorityRule { get; set; }
        public bool IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }
        public string CreateByUserName { get; set; } = null!;

        public List<CustomerSpecialPriceDetailReadDto> Items { get; set; }
            = new();
    }
}
