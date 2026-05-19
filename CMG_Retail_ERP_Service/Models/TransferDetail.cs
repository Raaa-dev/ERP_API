using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class TransferDetail
{
    public int Id { get; set; }

    public int TransferId { get; set; }

    public int ItemStoreId { get; set; }

    public int ItemId { get; set; }

    public decimal Qty { get; set; }

    public string? BatchNo { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public long? InventoryBatchId { get; set; }

    public virtual InventoryBatch? InventoryBatch { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ItemStoreMap ItemStore { get; set; } = null!;

    public virtual TransferHeader Transfer { get; set; } = null!;

    public virtual ICollection<TransferVarianceDetail> TransferVarianceDetails { get; set; } = new List<TransferVarianceDetail>();

    public virtual ICollection<TransferVerifyInDetail> TransferVerifyInDetails { get; set; } = new List<TransferVerifyInDetail>();
}
