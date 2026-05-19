using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class TransferVarianceHeader
{
    public int Id { get; set; }

    public int TransferId { get; set; }

    public string Status { get; set; } = null!;

    public int? CreatedByUserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? UpdatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual TransferHeader Transfer { get; set; } = null!;

    public virtual ICollection<TransferVarianceDetail> TransferVarianceDetails { get; set; } = new List<TransferVarianceDetail>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
