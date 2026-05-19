using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class GoodsReturnDetail
{
    public int Id { get; set; }

    public int GrnId { get; set; }

    public int ItemStoreId { get; set; }

    public decimal Qty { get; set; }

    /// <summary>
    /// Batch number of the item being returned.
    /// </summary>
    public string? BatchNo { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public int ItemId { get; set; }

    public decimal QtyReserved { get; set; }

    /// <summary>
    /// Auto generated qty_remaining = qty - qty_reserved
    /// </summary>
    public decimal? QtyRemaining { get; set; }

    public long? InventoryBatchId { get; set; }

    public virtual ICollection<GoodsReturnCollectionDetail> GoodsReturnCollectionDetails { get; set; } = new List<GoodsReturnCollectionDetail>();

    public virtual GoodsReturnHeader Grn { get; set; } = null!;

    public virtual InventoryBatch? InventoryBatch { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ItemStoreMap ItemStore { get; set; } = null!;
}
