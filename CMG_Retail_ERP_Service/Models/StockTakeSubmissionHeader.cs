using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class StockTakeSubmissionHeader
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public int StockTakePlanId { get; set; }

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

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual StockTakePlanHeader StockTakePlan { get; set; } = null!;

    public virtual ICollection<StockTakeSubmissionDetail> StockTakeSubmissionDetails { get; set; } = new List<StockTakeSubmissionDetail>();

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
