using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StateProvince.Dto
{
    public class StateProvinceFilterDto
    {
        public string? StateCode { get; set; }
        public string? StateName { get; set; }
        public bool? IsActive { get; set; }
        public int? CountryId { get; set; }
    }
}
