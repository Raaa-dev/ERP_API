using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class AuditLog
{
    public long Id { get; set; }

    public int? UserId { get; set; }

    public DateTime Timestamp { get; set; }

    public string Action { get; set; } = null!;

    public string TableName { get; set; } = null!;

    public string? RecordId { get; set; }

    public string? NewValues { get; set; }

    public Guid? GroupId { get; set; }

    public string? OldValues { get; set; }

    public virtual UserMaster? User { get; set; }
}
