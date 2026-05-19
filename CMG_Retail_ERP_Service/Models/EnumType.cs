using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class EnumType
{
    public int Id { get; set; }

    public string? EnumName { get; set; }

    public string? EnumValue { get; set; }

    public virtual ICollection<ApprovalLog> ApprovalLogs { get; set; } = new List<ApprovalLog>();


}
