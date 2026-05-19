using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Company.Dto
{
    public class CompanyFilterDto
    {
        public bool? IsActive { get; set; }
        public string? CompanyCode { get; set; }

        public string? CompanyNameEn { get; set; }
    }
}
