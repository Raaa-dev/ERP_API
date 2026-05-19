using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SystemSetting
{
    public string Id { get; set; } = null!;

    public string Key { get; set; } = null!;

    public string Value { get; set; } = null!;

    public string Description { get; set; } = null!;

    /// <summary>
    /// EMAIL, TELEGRAM, NOTIFICATION
    /// </summary>
    public string Category { get; set; } = null!;

    public bool IsActive { get; set; }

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

    public int? TemplateId { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual Template? Template { get; set; }

    public virtual UserMaster? UpdatedByUser { get; set; }
}
