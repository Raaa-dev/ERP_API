using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto
{
    public class ItemGroupDetailReadDto
    {
        public int Id { get; set; }

        public int ItemGroupId { get; set; }

        public int ItemId { get; set; }

        public ItemMasterReadDto Item { get; set; } = null!;

    }
}
