using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ImportLog
{
    public int Id { get; set; }

    public string FileName { get; set; } = null!;

    public string? FilePath { get; set; }

    public bool ImportStatus { get; set; }

    public string? ErrorLogs { get; set; }

    public string? ErrorFilePath { get; set; }

    public string? SuccessFilePath { get; set; }

    public int? TotalRows { get; set; }

    public string ImportType { get; set; } = null!;

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    public string? Message { get; set; }

    /// <summary>
    /// Pending, Approved, Rejected
    /// </summary>
    public string? Status { get; set; }

    public int? ApproverUserId { get; set; }

    public DateTime? ApprovalDate { get; set; }

    public int? RejectedByUserId { get; set; }

    public DateTime? RejectedDate { get; set; }

    public string? Remark { get; set; }

    public string? Reason { get; set; }

    public virtual UserMaster? ApproverUser { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<SupplierRebate> SupplierRebates { get; set; } = new List<SupplierRebate>();
}
