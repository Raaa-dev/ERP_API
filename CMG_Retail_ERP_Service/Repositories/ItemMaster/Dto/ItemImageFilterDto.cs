using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemImageFilterDto
    {
        public int? ItemId { get; set; }

        public bool? IsIncludePrimary { get; set; } = false;

    }
}
