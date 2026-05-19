using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class TransferVerifyInDetail
{
    public int Id { get; set; }

    public int TransferVerifyInId { get; set; }

    public int TransferDetailId { get; set; }

    public int ItemStoreId { get; set; }

    public int ItemId { get; set; }

    public decimal ReceivedQty { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ItemStoreMap ItemStore { get; set; } = null!;

    public virtual TransferDetail TransferDetail { get; set; } = null!;

    public virtual TransferVerifyInHeader TransferVerifyIn { get; set; } = null!;
}
