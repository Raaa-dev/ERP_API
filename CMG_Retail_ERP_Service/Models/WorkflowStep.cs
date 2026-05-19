using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class WorkflowStep
{
    public int Id { get; set; }

    /// <summary>
    /// PURCHASE_REQUEST, PURCHASE_ORDER, SALE_ORDER, GOODS_RETURN
    /// </summary>
    public string ModuleCode { get; set; } = null!;

    public int StepOrder { get; set; }

    public bool? IsFinal { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<WorkflowPending> WorkflowPendings { get; set; } = new List<WorkflowPending>();

    public virtual ICollection<WorkflowStepRole> WorkflowStepRoles { get; set; } = new List<WorkflowStepRole>();
}
