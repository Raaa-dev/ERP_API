using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CloseShiftDetail
{
    public int Id { get; set; }

    public string? ShiftId { get; set; }

    /// <summary>
    /// KHR, USD, CQR
    /// </summary>
    public string? Tender { get; set; }

    /// <summary>
    /// Cash (KHR), Cash (USD), Credit Card
    /// </summary>
    public string? Description { get; set; }

    public decimal? SaleAmount { get; set; }

    public decimal? ActualAmount { get; set; }

    public decimal? ShortageAmount { get; set; }
}
