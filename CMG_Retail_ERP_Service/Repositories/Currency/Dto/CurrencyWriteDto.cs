using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Currency.Dto
{
    public class CurrencyWriteDto
    {
        public string CurrencyCode { get; set; } = null!;
        public string CurrencyDescription { get; set; } = null!;
        public string CurrencySymbol { get; set; } = null!;
        public bool IsBaseCurrency { get; set; }
        public bool IsActive { get; set; }
    }
}
