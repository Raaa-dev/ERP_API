using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CloseShiftSummary
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    /// <summary>
    /// The Shift ID or other unique identifier from the POS system (e.g., from POS dbo.Shift).
    /// </summary>
    public string ShiftId { get; set; } = null!;

    public string? PosNumber { get; set; }

    public DateTime? TransactionDateTime { get; set; }

    /// <summary>
    /// Open, Pending, Closed
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Transaction amount based on item sales.
    /// </summary>
    public decimal? TotalSaleAmount { get; set; }

    /// <summary>
    /// To be input the actual tender amount received by the cashier from the customer. (Show by tender list record from POS)
    /// </summary>
    public decimal? TotalActualAmount { get; set; }

    /// <summary>
    /// Displays the shortage or excess amount if the actual amount is higher or lower than the sales amount by tender.
    /// </summary>
    public decimal? TotalShortageAmount { get; set; }

    /// <summary>
    /// Cashier/User ID from the POS who closed the shift.
    /// </summary>
    public string? ClosedByCashier { get; set; }

    public DateTime? ClosedDatePos { get; set; }

    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// morning, afternoon and evening
    /// </summary>
    public string? Shift { get; set; }

    public DateTime? StartDateTime { get; set; }

    public DateTime? EndDateTime { get; set; }
}
