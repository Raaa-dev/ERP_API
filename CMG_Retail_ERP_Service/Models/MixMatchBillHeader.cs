using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MixMatchBillHeader
{
    public int Id { get; set; }

    public string TotalBillName { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    /// <summary>
    /// DRAFTED,EFFECTED
    /// </summary>
    public string Status { get; set; } = null!;

    public bool? Mon { get; set; }

    public bool? Tue { get; set; }

    public bool? Wed { get; set; }

    public bool? Thu { get; set; }

    public bool? Fri { get; set; }

    public bool? Sat { get; set; }

    public bool? Sun { get; set; }

    public int CompanyId { get; set; }

    public string TotalBillOfferId { get; set; } = null!;

    public short Priority { get; set; }

    public decimal Threshold { get; set; }

    public int? CreatedByUserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? UpdatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<MixMatchBillDetail> MixMatchBillDetails { get; set; } = new List<MixMatchBillDetail>();

    public virtual ICollection<MixMatchBillStoreMap> MixMatchBillStoreMaps { get; set; } = new List<MixMatchBillStoreMap>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
