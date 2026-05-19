using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ConsignmentPurchaseLogDetail
{
    public long Id { get; set; }

    public long LogMasterId { get; set; }

    public string? ItemCode { get; set; }

    public int? ItemStoreId { get; set; }

    public string LogType { get; set; } = null!;

    public string Message { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ConsignmentPurchaseLogMaster LogMaster { get; set; } = null!;
}
