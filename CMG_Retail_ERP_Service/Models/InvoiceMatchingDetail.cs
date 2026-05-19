using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InvoiceMatchingDetail
{
    public int Id { get; set; }

    public int InvoiceMatchingId { get; set; }

    public int GrDetailId { get; set; }

    public int ItemStoreId { get; set; }

    public decimal Quantity { get; set; }

    /// <summary>
    /// Final Item Unit Cost without tax after all adjustments (e.g., $0.99, $1.05).
    /// </summary>
    public decimal? FinalUnitCostWoTax { get; set; }

    public decimal? TotalAmountWoTax { get; set; }

    /// <summary>
    /// e.g., &apos;Qty Mismatch&apos;, &apos;Cost Mismatch&apos;, &apos;LC Distribution&apos;.
    /// </summary>
    public string CostAdjustmentReason { get; set; } = null!;

    public virtual GoodReceivingDetail GrDetail { get; set; } = null!;

    public virtual InvoiceMatchingHeader InvoiceMatching { get; set; } = null!;

    public virtual ItemStoreMap ItemStore { get; set; } = null!;
}
