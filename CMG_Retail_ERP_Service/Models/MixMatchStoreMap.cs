using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MixMatchStoreMap
{
    public int Id { get; set; }

    public int MixMatchId { get; set; }

    public int StoreId { get; set; }

    public bool IsSyncPos { get; set; }

    public virtual MixMatchHeader MixMatch { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;
}
