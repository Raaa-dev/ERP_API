using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class WorkflowStatusHistory
{
    public long Id { get; set; }

    /// <summary>
    /// &apos;PURCHASE_REQUEST&apos;, &apos;PURCHASE_ORDER&apos;, &apos;COST_CHANGE&apos;, &apos;GOOD_RECEIVED&apos;, &apos;INVOICE_MATCHING&apos;, &apos;GOOD_RETURNS&apos;, &apos;PRICE_CHANGE&apos;, &apos;IMPLODE_EXPLODE&apos;, &apos;LANDING_COST_ALLOCATION&apos;
    /// </summary>
    public string EntityType { get; set; } = null!;

    public int EntityId { get; set; }

    public string Status { get; set; } = null!;

    /// <summary>
    /// &apos;SUBMIT&apos;, &apos;APPROVE&apos;, &apos;REJECT&apos;
    /// </summary>
    public string Action { get; set; } = null!;

    public string? Remark { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }
}
