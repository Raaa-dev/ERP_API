using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class WorkflowInstance
{
    public int Id { get; set; }

    public string ModuleCode { get; set; } = null!;

    public int ReferenceId { get; set; }

    public string Status { get; set; } = null!;

    public int? CurrentStep { get; set; }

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
}
