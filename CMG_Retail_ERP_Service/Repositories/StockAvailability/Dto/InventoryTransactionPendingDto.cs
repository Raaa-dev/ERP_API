using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Disposal.Dto;

namespace CMG_Retail_ERP_Service.Repositories.StockAvailability.Dto
{
    public class InventoryTransactionPendingDto
    {
        public string? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        public int? LineReferenceId { get; set; }

        public int ItemId { get; set; }
        public int StoreId { get; set; }
        public long? BatchId { get; set; }

        public string? DocumentNumber { get; set; }

        public DateOnly? TransactionDate { get; set; }
        public DisposalStoreReadDto Store {get; set;}

        public decimal Qty { get; set; }


    }



}
