using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MixMatchBillStoreMap
{
    public int Id { get; set; }

    public int MixMatchBillId { get; set; }

    public int StoreId { get; set; }

    public bool IsSyncPos { get; set; }

    public virtual MixMatchBillHeader MixMatchBill { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;
}
