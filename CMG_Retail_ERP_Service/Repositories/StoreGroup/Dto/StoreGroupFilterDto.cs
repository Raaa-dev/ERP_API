using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto
{
    public class StoreGroupFilterDto
    {
        public string? StoreGroupCode { get; set; }

        public string? StoreGroupName { get; set; }

        public bool? IsActive { get; set; }
    }
}
