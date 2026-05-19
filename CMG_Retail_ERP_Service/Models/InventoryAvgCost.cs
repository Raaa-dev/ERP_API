using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InventoryAvgCost
{
    public int StoreId { get; set; }

    public int ItemId { get; set; }

    public decimal AvgCost { get; set; }

    public decimal TotalQty { get; set; }

    public decimal TotalValue { get; set; }

    public decimal AvgCost2dp { get; set; }

    public decimal TotalValue2dp { get; set; }

    public DateTime? LastCalculatedAt { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;
}
