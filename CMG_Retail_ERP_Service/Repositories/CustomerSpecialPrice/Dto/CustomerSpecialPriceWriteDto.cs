using Microsoft.AspNetCore.Http;

namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    public class CustomerSpecialPriceWriteDto
    {
        public string RuleDescription { get; set; } = null!;
        public string PriceType { get; set; } = null!;

        public DateTime EffectiveStartDate { get; set; }
        public DateTime? EffectiveEndDate { get; set; }

        public int CustomerId { get; set; }
        public short PriorityRule { get; set; }
        
        public bool IsActive { get; set; }

        public List<CustomerSpecialPriceDetailWriteDto> Items { get; set; }
            = new();
       public List<IFormFile>? Files { get; set; }
    }
}
