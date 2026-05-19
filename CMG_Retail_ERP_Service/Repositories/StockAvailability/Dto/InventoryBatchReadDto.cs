using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StockAvailability.Dto
{
    public class InventoryBatchReadDto
    {
        public long Id { get; set; }

        public int ItemId { get; set; }

        public int StoreId { get; set; }

        public string BatchNo { get; set; } = null!;

        public DateOnly? ExpiryDate { get; set; }

        public DateOnly ReceivedDate { get; set; }
    }
}
