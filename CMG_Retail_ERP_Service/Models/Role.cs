using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class Role
{
    public int Id { get; set; }

    public string NameEn { get; set; } = null!;

    public string? NameKh { get; set; }

    public bool? IsActive { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? UpdatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<WorkflowStepRole> WorkflowStepRoles { get; set; } = new List<WorkflowStepRole>();

    public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();

    public virtual ICollection<UserMaster> Users { get; set; } = new List<UserMaster>();
}
