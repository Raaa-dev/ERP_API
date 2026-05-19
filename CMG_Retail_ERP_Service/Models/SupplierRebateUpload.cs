using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SupplierRebateUpload
{
    public int Id { get; set; }

    public int ImportLogId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ImportLog ImportLog { get; set; } = null!;
}
