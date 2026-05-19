using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Country.Dto
{
    public class CountryFilterDto
    {
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }
        public bool? IsActive { get; set; }
        public string? DialingCode { get; set; }
    }
}
