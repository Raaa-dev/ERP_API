using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Store.Dto
{
    public class StoreFilterDto
    {
        public int? CountryId { get; set; }
        public string? StoreCode { get; set; }
        public string? StoreName { get; set; }
        public bool? IsActive { get; set; }
    }
}
