using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;

namespace CMG_Retail_ERP_Service.Repositories.PriceChange.Dto
{
    public class PriceChangeStoreMapReadDto
    {
        public int Id { get; set; }

        public int PriceChangeId { get; set; }

        public int StoreId { get; set; }

        public StoreReadDto Store { get; set; } = null!;
    }
}
