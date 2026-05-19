using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class WorkflowStepRole
{
    public int Id { get; set; }

    public int WorkflowStepId { get; set; }

    public int RoleId { get; set; }

    public bool IsActive { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual WorkflowStep WorkflowStep { get; set; } = null!;
}
