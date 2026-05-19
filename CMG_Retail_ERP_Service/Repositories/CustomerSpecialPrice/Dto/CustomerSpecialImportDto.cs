using Microsoft.AspNetCore.Http;

namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    public class CustomerSpecialImportDto
    {
       
            public int RuleId { get; set; }
            public string RuleDescription { get; set; }
            public string PriceType { get; set; }
            public string PriorityRule { get; set; }
            public DateTime EffectiveDate { get; set; }
            public DateTime ToDate { get; set; }
            public string SelectedCustomer { get; set; }
    
            // This captures the actual .xlsx file
            public IFormFile Files { get; set; }
    }
    
}