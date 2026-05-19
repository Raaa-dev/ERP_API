using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class InventoryBatchReadDto
    {
        public long Id { get; set; }

        public int ItemId { get; set; }

        public int StoreId { get; set; }

        public string BatchNo { get; set; } = null!;

        public DateOnly? ExpiryDate { get; set; }

        public DateOnly ReceivedDate { get; set; }

        public int? ReferenceGrId { get; set; }

        public int? ReferenceGrLineId { get; set; }

        //public List<InventoryTransactionReadDto> InventoryTransactions { get; set; } = new List<InventoryTransaction>();

        //public virtual GoodReceivingHeader? ReferenceGr { get; set; }

        public List<StoreReadDto> Store { get; set; } = null!;
    }
}
