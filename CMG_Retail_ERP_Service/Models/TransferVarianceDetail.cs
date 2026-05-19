using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class TransferVarianceDetail
{
    public int Id { get; set; }

    public int TransferVarianceId { get; set; }

    public int TransferDetailId { get; set; }

    public int ItemStoreId { get; set; }

    public int ItemId { get; set; }

    public decimal VarianceQty { get; set; }

    public decimal? ToTransferStoreQty { get; set; }

    public decimal? ToReceiverStoreQty { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ItemStoreMap ItemStore { get; set; } = null!;

    public virtual TransferDetail TransferDetail { get; set; } = null!;

    public virtual TransferVarianceHeader TransferVariance { get; set; } = null!;
}
