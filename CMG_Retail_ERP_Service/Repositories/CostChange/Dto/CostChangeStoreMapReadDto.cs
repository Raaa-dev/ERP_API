using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;

namespace CMG_Retail_ERP_Service.Repositories.CostChange.Dto
{
    public class CostChangeStoreMapReadDto
    {
        public int Id { get; set; }

        public int CostChangeId { get; set; }

        public int StoreId { get; set; }

        public StoreReadDto? Store { get; set; }

    }
}
