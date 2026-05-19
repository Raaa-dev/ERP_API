using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class LandingCostAllocationHeader
{
    public int Id { get; set; }

    public int StoreId { get; set; }

    public int GrId { get; set; }

    /// <summary>
    /// PENDING, PROCESSING, UPDATED, CANCELLED
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? UpdatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Auto generated
    /// </summary>
    public string DocumentNo { get; set; } = null!;

    /// <summary>
    /// Auto recal from detail
    /// </summary>
    public decimal TotalAmount { get; set; }

    public int CompanyId { get; set; }

    public int? ApprovedByUserId { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public virtual UserMaster? ApprovedByUser { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual GoodReceivingHeader Gr { get; set; } = null!;

    public virtual ICollection<LandingCostAllocationDetail> LandingCostAllocationDetails { get; set; } = new List<LandingCostAllocationDetail>();

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
