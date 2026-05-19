using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class WorkflowPending
{
    public int Id { get; set; }

    public int WorkflowInstanceId { get; set; }

    public int StepId { get; set; }

    public int RoleId { get; set; }

    public bool? IsCompleted { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    public int? CompletedByUserId { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? Remark { get; set; }

    public string? CompletedRemark { get; set; }

    public virtual UserMaster? CompletedByUser { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual WorkflowStep Step { get; set; } = null!;

    public virtual WorkflowInstance WorkflowInstance { get; set; } = null!;
}
