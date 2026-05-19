using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CustomerSpecialPriceImportLog
{
    public int Id { get; set; }

    public string FileName { get; set; } = null!;

    public DateTime ImportedAt { get; set; }

    public int ImportedByUserId { get; set; }

    public int TotalRows { get; set; }

    public int SuccessCount { get; set; }

    public int FailedCount { get; set; }

    public string? PriceType { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<CustomerSpecialPriceImportLogDetail> CustomerSpecialPriceImportLogDetails { get; set; } = new List<CustomerSpecialPriceImportLogDetail>();

    public virtual UserMaster ImportedByUser { get; set; } = null!;
}
