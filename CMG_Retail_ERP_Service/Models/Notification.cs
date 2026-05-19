using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class Notification
{
    public int Id { get; set; }

    public int? ReferenceId { get; set; }

    public string Title { get; set; } = null!;

    public string Body { get; set; } = null!;

    public bool IsRead { get; set; }

    /// <summary>
    /// PURCHASE_REQUEST, PURCHASE_ORDER, COST_CHANGE
    /// </summary>
    public string? NotificationType { get; set; }

    /// <summary>
    /// PORTAL
    /// </summary>
    public string? NotificationApp { get; set; }

    /// <summary>
    /// PR_SUBMITTED
    /// </summary>
    public string? NotificationSubType { get; set; }

    public int? UserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    public int? ActorUserId { get; set; }

    public bool IsCleared { get; set; }

    public DateTime? ReadOn { get; set; }

    public DateTime? ClearOn { get; set; }

    public string? DeepLink { get; set; }

    public virtual UserMaster? ActorUser { get; set; }

    public virtual UserMaster? User { get; set; }
}
