using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class StockTakePlanHeader
{
    public int Id { get; set; }

    public int StoreId { get; set; }

    public string PlanName { get; set; } = null!;

    public DateOnly FreezingDate { get; set; }

    public DateTime? ExecutionDate { get; set; }

    public int? ExecutedByUserId { get; set; }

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

    public int CompanyId { get; set; }

    /// <summary>
    /// DRAFTED, EXECUTED, CLOSED
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// MONTHLY, BI_ANNUAL, ANNUAL
    /// 
    /// •	Monthly: To count by month.
    /// •	Bi-Annual: To count by half a year.
    /// •	Annual: To count one time per year.
    /// </summary>
    public string StockTakeType { get; set; } = null!;

    public string PlanId { get; set; } = null!;

    public DateTime? ConfirmDate { get; set; }

    public int? ConfirmByUserId { get; set; }

    public decimal TotalVarianceCost { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? ConfirmByUser { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual UserMaster? ExecutedByUser { get; set; }

    public virtual ICollection<StockTakeAdjustmentAudit> StockTakeAdjustmentAudits { get; set; } = new List<StockTakeAdjustmentAudit>();

    public virtual ICollection<StockTakeAdjustmentDetail> StockTakeAdjustmentDetails { get; set; } = new List<StockTakeAdjustmentDetail>();

    public virtual ICollection<StockTakeAdjustmentHeader> StockTakeAdjustmentHeaders { get; set; } = new List<StockTakeAdjustmentHeader>();

    public virtual ICollection<StockTakePlanDetail> StockTakePlanDetails { get; set; } = new List<StockTakePlanDetail>();

    public virtual ICollection<StockTakePlanDivisionMap> StockTakePlanDivisionMaps { get; set; } = new List<StockTakePlanDivisionMap>();

    public virtual ICollection<StockTakeSubmissionDetail> StockTakeSubmissionDetails { get; set; } = new List<StockTakeSubmissionDetail>();

    public virtual ICollection<StockTakeSubmissionHeader> StockTakeSubmissionHeaders { get; set; } = new List<StockTakeSubmissionHeader>();

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
