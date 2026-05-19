using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class TransferVerifyInHeader
{
    public int Id { get; set; }

    public int TransferId { get; set; }

    public string Status { get; set; } = null!;

    public int? CreatedByUserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? UpdatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? VerifiedAt { get; set; }

    public int? VerifiedByUserId { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual TransferHeader Transfer { get; set; } = null!;

    public virtual ICollection<TransferVerifyInDetail> TransferVerifyInDetails { get; set; } = new List<TransferVerifyInDetail>();

    public virtual UserMaster? UpdatedByUser { get; set; }

    public virtual UserMaster? VerifiedByUser { get; set; }
}
