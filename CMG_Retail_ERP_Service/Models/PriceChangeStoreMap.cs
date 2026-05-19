using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PriceChangeStoreMap
{
    public int Id { get; set; }

    public int PriceChangeId { get; set; }

    public int StoreId { get; set; }

    public bool IsSyncPos { get; set; }

    public virtual PriceChangeHeader PriceChange { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;
}
