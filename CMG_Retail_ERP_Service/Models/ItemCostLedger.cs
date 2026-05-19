using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemCostLedger
{
    public int Id { get; set; }

    public int ItemStoreId { get; set; }

    /// <summary>
    /// The event type that impacted the cost (e.g., &apos;GR&apos; for Goods Receiving, &apos;IM&apos; for Invoice Matching, &apos;CC&apos; for Cost Change).
    /// </summary>
    public string MovementType { get; set; } = null!;

    public int? SourceDocumentId { get; set; }

    /// <summary>
    /// Identifies the table/module for the source_document_id (e.g., &apos;GR_HEADER&apos;, &apos;INV_MATCH_HEADER&apos;, &apos;COST_CHG_HEADER&apos;).
    /// </summary>
    public string SourceDocumentType { get; set; } = null!;

    /// <summary>
    /// The Moving Average Cost before this transaction.
    /// </summary>
    public decimal OldMvc { get; set; }

    /// <summary>
    /// The calculated Moving Average Cost after this transaction.
    /// </summary>
    public decimal NewMvc { get; set; }

    /// <summary>
    /// The total variance amount that resulted from the transaction (e.g., the difference between GR cost and Invoice Matching final cost).
    /// </summary>
    public decimal? CostVarianceAmount { get; set; }

    public DateTime EffectiveDateTime { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual ItemStoreMap ItemStore { get; set; } = null!;
}
