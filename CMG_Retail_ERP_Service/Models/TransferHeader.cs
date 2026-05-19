using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class TransferHeader
{
    public int Id { get; set; }

    public string TransferNumber { get; set; } = null!;

    public int CompanyId { get; set; }

    public int FromStoreId { get; set; }

    public int ToStoreId { get; set; }

    public int DivisionId { get; set; }

    public int? ReasonCodeId { get; set; }

    public string? Remark { get; set; }

    public string Status { get; set; } = null!;

    public int? CreatedByUserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? UpdatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? VerifiedAt { get; set; }

    public int? VerifiedByUserId { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ItemDivision Division { get; set; } = null!;

    public virtual StoreMaster FromStore { get; set; } = null!;

    public virtual ReasonCodeMaster? ReasonCode { get; set; }

    public virtual StoreMaster ToStore { get; set; } = null!;

    public virtual ICollection<TransferDetail> TransferDetails { get; set; } = new List<TransferDetail>();

    public virtual ICollection<TransferVarianceHeader> TransferVarianceHeaders { get; set; } = new List<TransferVarianceHeader>();

    public virtual ICollection<TransferVerifyInHeader> TransferVerifyInHeaders { get; set; } = new List<TransferVerifyInHeader>();

    public virtual UserMaster? UpdatedByUser { get; set; }

    public virtual UserMaster? VerifiedByUser { get; set; }
}
