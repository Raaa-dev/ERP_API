using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ApproverUser
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public int? ApprovalLogId { get; set; }

    public virtual ApprovalLog? ApprovalLog { get; set; }


}
