using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemStoreMapReadDto
    {
        public int Id { get; set; }

        public int ItemId { get; set; }

        public int StoreId { get; set; }

        public bool IsActive { get; set; }

        public int StoreGroupId { get; set; }

        public StoreReadDto Store { get; set; }

        public StoreGroupReadDto StoreGroup { get; set; }

        public ItemMasterReadDto Item { get; set; }
    }
}
