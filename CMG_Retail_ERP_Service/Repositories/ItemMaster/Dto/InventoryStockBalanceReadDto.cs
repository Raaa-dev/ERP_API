using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class InventoryStockBalanceReadDto
    {
        public int ItemId { get; set; }
        public int StoreId { get; set; }
        public int BatchId { get; set; } 

        public string? BatchNumber { get; set; }
        public decimal QtyOnHand { get; set; }
        public decimal QtyAvailable { get; set; }

    }
}
