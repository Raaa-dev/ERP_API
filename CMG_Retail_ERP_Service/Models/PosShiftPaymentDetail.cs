using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PosShiftPaymentDetail
{
    public int Id { get; set; }

    public int ShiftSummaryId { get; set; }

    public int PaymentMethodId { get; set; }

    /// <summary>
    /// The system-calculated sales amount for this tender type from the POS.
    /// </summary>
    public decimal? PosReportedSalesAmount { get; set; }

    /// <summary>
    /// The physical/counted actual amount recorded by the cashier (if applicable, e.g., for cash).
    /// </summary>
    public decimal? PosReportedActualAmount { get; set; }

    /// <summary>
    /// The final amount reconciled and accepted by the ERP Finance team.
    /// </summary>
    public decimal? ErpReconciledAmount { get; set; }

    /// <summary>
    /// The variance recorded by the ERP for this specific payment method (for audit).
    /// </summary>
    public decimal? ErpVarianceAmount { get; set; }

    public virtual PosSalesShiftSummary ShiftSummary { get; set; } = null!;
}
