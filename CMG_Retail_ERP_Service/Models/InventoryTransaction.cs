using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InventoryTransaction
{
    public long Id { get; set; }

    public DateTime TransactionDate { get; set; }

    public int StoreId { get; set; }

    public int ItemId { get; set; }

    public long? BatchId { get; set; }

    /// <summary>
    /// PURCHASE_ORDER, GOOD_RECEIVED, GOODS_RETURN, SALE, TRANSFER_IN, TRANSFER_OUT, ADJUSTMENT,
    /// </summary>
    public string TransactionType { get; set; } = null!;

    public string ReferenceType { get; set; } = null!;

    public int ReferenceId { get; set; }

    public decimal? QtyIn { get; set; }

    public decimal? QtyOut { get; set; }

    public decimal? UnitCost { get; set; }

    public decimal? TotalCost { get; set; }

    public decimal? UnitCost2dp { get; set; }

    public decimal? TotalCost2dp { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? ReferenceLineId { get; set; }

    /// <summary>
    /// QTY_ON_HAND, QTY_ON_ORDER, QTY_ON_ALLOCATED, QTY_ON_LCF, QTY_AVAILABLE
    /// </summary>
    public string StockType { get; set; } = null!;

    public string? DocumentNumber { get; set; }

    public int CompanyId { get; set; }

    public virtual InventoryBatch? Batch { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;
}
