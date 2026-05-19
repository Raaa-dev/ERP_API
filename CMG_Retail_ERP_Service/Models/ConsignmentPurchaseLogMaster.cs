using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ConsignmentPurchaseLogMaster
{
    public long Id { get; set; }

    public Guid? ProcessId { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public int? SupplierId { get; set; }

    public DateOnly SaleDateFrom { get; set; }

    public DateOnly SaleDateTo { get; set; }

    public string? EomPeriod { get; set; }

    public string Status { get; set; } = null!;

    public int? TotalErrors { get; set; }

    public int? TotalWarnings { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<ConsignmentPurchaseLogDetail> ConsignmentPurchaseLogDetails { get; set; } = new List<ConsignmentPurchaseLogDetail>();
}
