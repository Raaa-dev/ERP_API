using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InventoryAdjustmentDetail
{
    public int Id { get; set; }

    public int InventoryAdjustmentId { get; set; }

    public int ItemStoreId { get; set; }

    /// <summary>
    /// To input qty for adjust. Total Qty –/+ Qty to adjust.
    /// </summary>
    public decimal QtyToAdjust { get; set; }

    /// <summary>
    /// To input cost for adjust. Total cost –/+ cost to adjust.
    /// </summary>
    public decimal CostToAdjust { get; set; }

    public string? BatchNumber { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public int ItemId { get; set; }

    public decimal RemainingQty { get; set; }

    public decimal CurrentItemCost { get; set; }

    public virtual InventoryAdjustmentHeader InventoryAdjustment { get; set; } = null!;

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ItemStoreMap ItemStore { get; set; } = null!;
}
