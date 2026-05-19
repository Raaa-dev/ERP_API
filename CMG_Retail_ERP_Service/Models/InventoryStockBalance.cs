using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InventoryStockBalance
{
    public int StoreId { get; set; }

    public int ItemId { get; set; }

    public long? BatchId { get; set; }

    public decimal QtyOnHand { get; set; }

    public decimal QtyReserved { get; set; }

    public DateTime? LastUpdated { get; set; }

    public decimal QtyOnOrder { get; set; }

    public decimal QtyOnAllocated { get; set; }

    public decimal QtyOnLcf { get; set; }

    public decimal QtyAvailable { get; set; }

    public int CompanyId { get; set; }

    public virtual InventoryBatch? Batch { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;
}
