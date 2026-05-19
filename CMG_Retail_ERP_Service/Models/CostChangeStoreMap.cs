using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CostChangeStoreMap
{
    public int Id { get; set; }

    public int CostChangeId { get; set; }

    public int StoreId { get; set; }

    public virtual CostChangeHeader CostChange { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;
}
