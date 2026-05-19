using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto
{
    public class StoreGroupUpdateDto
    {
        public string StoreGroupName { get; set; } = null!;

        public bool IsActive { get; set; }
    }
}
