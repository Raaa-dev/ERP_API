using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InventoryBatch
{
    public long Id { get; set; }

    public int ItemId { get; set; }

    public int StoreId { get; set; }

    public string BatchNo { get; set; } = null!;

    public DateOnly? ExpiryDate { get; set; }

    public DateOnly ReceivedDate { get; set; }

    public int? ReferenceGrId { get; set; }

    public int? ReferenceGrLineId { get; set; }

    public virtual ICollection<DisposalDetail> DisposalDetails { get; set; } = new List<DisposalDetail>();

    public virtual ICollection<GoodsReturnCollectionDetail> GoodsReturnCollectionDetails { get; set; } = new List<GoodsReturnCollectionDetail>();

    public virtual ICollection<GoodsReturnDetail> GoodsReturnDetails { get; set; } = new List<GoodsReturnDetail>();

    public virtual ICollection<ImplodeExplodeDetail> ImplodeExplodeDetails { get; set; } = new List<ImplodeExplodeDetail>();

    public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual GoodReceivingHeader? ReferenceGr { get; set; }

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual ICollection<TransferDetail> TransferDetails { get; set; } = new List<TransferDetail>();
}
