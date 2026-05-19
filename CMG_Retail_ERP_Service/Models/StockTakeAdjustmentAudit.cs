using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class StockTakeAdjustmentAudit
{
    public int Id { get; set; }

    public int StockTakePlanId { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public string? BatchNo { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    /// <summary>
    /// NEW, ADJUSTED
    /// 
    /// -	New: Every item always display new as it capture from stock take submission.
    /// -	Adjusted: to display adjusted qty from user input during stock take adjustment.
    /// </summary>
    public string? Action { get; set; }

    public int ItemId { get; set; }

    /// <summary>
    /// To display item qty of last action from adjustment. = last adjusted qty – booked value qty.
    /// </summary>
    public decimal? CountedQty { get; set; }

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

    public int ItemDivisionId { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ItemDivision ItemDivision { get; set; } = null!;

    public virtual StockTakePlanHeader StockTakePlan { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;
}
