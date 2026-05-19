using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Country.Dto
{
    public class CountryUpdateDto
    {
        //public string CountryCode { get; set; } = null!;
        public string CountryName { get; set; } = null!;
        public bool IsActive { get; set; }
        public string DialingCode { get; set; } = null!;
    }
}
