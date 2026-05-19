using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto
{
    public class ItemGroupFilterDto
    {
        public string? ItemGroupId { get; set; }

        public string? ItemGroupName { get; set; }

        public bool? IsActive { get; set; }

        public int? CreatedByUserId { get; set; }


    }
}
