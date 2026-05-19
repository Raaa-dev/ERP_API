using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ImplodeExplodeDetail
{
    public int Id { get; set; }

    public int ImplodeExplodeId { get; set; }

    public int GeneralItemStoreId { get; set; }

    /// <summary>
    /// Master qty = Required Qty in item component map
    /// </summary>
    public decimal MasterQty { get; set; }

    /// <summary>
    /// Inner qty = Master item qty * BOM Qty
    /// </summary>
    public decimal InnerQty { get; set; }

    public decimal UnitCost { get; set; }

    public decimal TotalCost { get; set; }

    public decimal TotalCost2dp { get; set; }

    public int InnerItemId { get; set; }

    public string? BatchNo { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public long? InventoryBatchId { get; set; }

    public virtual ItemStoreMap GeneralItemStore { get; set; } = null!;

    public virtual ImplodeExplodeHeader ImplodeExplode { get; set; } = null!;

    public virtual ItemMaster InnerItem { get; set; } = null!;

    public virtual InventoryBatch? InventoryBatch { get; set; }
}
