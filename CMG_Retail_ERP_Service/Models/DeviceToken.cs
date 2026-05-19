using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class DeviceToken
{
    public int Id { get; set; }

    public string? FcmToken { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int UserId { get; set; }

    public string? DeviceId { get; set; }

    public virtual UserMaster User { get; set; } = null!;
}
