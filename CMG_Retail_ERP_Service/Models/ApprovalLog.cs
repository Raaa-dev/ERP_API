using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ApprovalLog
{
    public int Id { get; set; }

    /// <summary>
    /// pr_id, po_id, disposal_id, inventory_adjustment_id
    /// </summary>
    public int? DocumentId { get; set; }

    /// <summary>
    /// &apos;PR&apos;, &apos;PO&apos;, &apos;DISPOSAL&apos;, &apos;INV_ADJ&apos;, &apos;GRN&apos;, &apos;SO&apos;
    /// </summary>
    public string? DocumentType { get; set; }

    public int? PerformedByUserId { get; set; }

    public DateTime? PerformedAt { get; set; }

    public string? Comments { get; set; }

    /// <summary>
    /// The status of the document before the action (e.g., &apos;Drafted&apos; ).
    /// </summary>
    public string? OldStatus { get; set; }

    /// <summary>
    /// The resulting status of the document after the action (e.g., &apos;Submitted&apos; , &apos;Approved&apos; , &apos;Rejected&apos; , &apos;Released&apos; ).
    /// </summary>
    public string NewStatus { get; set; } = null!;
}
