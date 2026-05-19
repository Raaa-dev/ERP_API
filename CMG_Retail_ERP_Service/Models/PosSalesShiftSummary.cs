using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PosSalesShiftSummary
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int StoreGroupId { get; set; }

    public int StoreId { get; set; }

    /// <summary>
    /// The Shift ID or other unique identifier from the POS system (e.g., from POS dbo.Shift).
    /// </summary>
    public string PosShiftId { get; set; } = null!;

    public string? PosNumber { get; set; }

    public DateTime? TransactionDate { get; set; }

    /// <summary>
    /// ERP status for reconciliation: &apos;Pending&apos; (for processing), &apos;Reconciled&apos;, &apos;Rejected&apos;.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Total gross sales amount from the shift (for comparison/audit).
    /// </summary>
    public decimal? TotalGrossSales { get; set; }

    /// <summary>
    /// Total net sales amount (excl. tax) from the shift.
    /// </summary>
    public decimal? TotalNetSales { get; set; }

    /// <summary>
    /// The total actual collected amount from the POS closure.
    /// </summary>
    public decimal? TotalTenderAmount { get; set; }

    /// <summary>
    /// Cashier/User ID from the POS who closed the shift.
    /// </summary>
    public string? ClosedByCashier { get; set; }

    public DateTime? ClosedAtPos { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<PosShiftPaymentDetail> PosShiftPaymentDetails { get; set; } = new List<PosShiftPaymentDetail>();
}
