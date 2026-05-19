using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Currency.Dto
{
    public class CurrencyFilterDto
    {
        public string? CurrencyCode { get; set; }
        public string? CurrencyDescription { get; set; }
        public bool? IsActive { get; set; }
    }
}
