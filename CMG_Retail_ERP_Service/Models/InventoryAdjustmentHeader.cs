using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InventoryAdjustmentHeader
{
    public int Id { get; set; }

    public string? AdjustmentNumber { get; set; }

    public int StoreId { get; set; }

    /// <summary>
    /// OUT, IN
    /// 
    /// •	Out: To decrease inventory/cost
    /// •	In: To increase inventory/cost
    /// </summary>
    public string AdjustmentType { get; set; } = null!;

    public int ReasonCodeId { get; set; }

    /// <summary>
    /// DRAFTED, SUBMITTED, REJECTED, APPROVED
    /// </summary>
    public string Status { get; set; } = null!;

    public DateTime? ApprovedDate { get; set; }

    public string? Remark { get; set; }

    public DateTime? SubmittedDate { get; set; }

    public DateTime? RejectedDate { get; set; }

    public int CompanyId { get; set; }

    public int DivisionId { get; set; }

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

    public int? ApprovedByUserId { get; set; }

    public int? SubmittedByUserId { get; set; }

    public int? RejectedByUserId { get; set; }

    public virtual UserMaster? ApprovedByUser { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ItemDivision Division { get; set; } = null!;

    public virtual ICollection<InventoryAdjustmentDetail> InventoryAdjustmentDetails { get; set; } = new List<InventoryAdjustmentDetail>();

    public virtual ReasonCodeMaster ReasonCode { get; set; } = null!;

    public virtual UserMaster? RejectedByUser { get; set; }

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? SubmittedByUser { get; set; }

    public virtual UserMaster? UpdatedByUser { get; set; }
}
