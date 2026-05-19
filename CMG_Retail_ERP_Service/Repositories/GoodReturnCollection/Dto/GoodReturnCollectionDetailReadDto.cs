using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto
{
    public class GoodReturnCollectionDetailReadDto
    {
        public int Id { get; set; }

        public int GrnCollectionId { get; set; }

        public int GrnDetailId { get; set; }

        public int ItemStoreId { get; set; }

        /// <summary>
        /// Only field for collect goods
        /// </summary>
        public decimal CollectQty { get; set; }

        /// <summary>
        /// True if a CN Matching transaction was auto-created (for &apos;Collect Goods&apos; only).
        /// </summary>
        public bool? IsCnCreated { get; set; }

        public string? BatchNo { get; set; }

        public DateOnly? ExpiryDate { get; set; }

        /// <summary>
        /// COLLECT, EXCHANGE
        /// 
        ///         1.	Collect: Supplier agree to collect.
        /// 2.	Exchange: Supplier agree to exchange.
        /// </summary>
        public string CollectMethod { get; set; } = null!;

        public int ItemId { get; set; }

        public decimal? QtyOnHand { get; set; }

        public decimal? UnitCost { get; set; }

        public decimal? Amount { get; set; }

        public decimal? TaxAmount { get; set; }

        public decimal? AmountInclTax { get; set; }

        public InventoryBatchReadDto? InventoryBatch { get; set; }

        public GoodReturnDetailReadDto GrnDetail { get; set; } = null!;

        public ItemMasterReadDto Item { get; set; } = null!;

        public ItemStoreMapReadDto ItemStore { get; set; } = null!;
    }
}
