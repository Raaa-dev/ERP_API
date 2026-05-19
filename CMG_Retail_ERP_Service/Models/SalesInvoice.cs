using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SalesInvoice
{
    public int Id { get; set; }

    public int DoId { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public decimal? TotalAmount { get; set; }

    /// <summary>
    /// &apos;Completed&apos; (ready for finance)
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>
    /// System-generated Invoice number.
    /// </summary>
    public string InvoiceNumber { get; set; } = null!;

    public virtual DeliveryOrderMaster Do { get; set; } = null!;

    public virtual ICollection<SoInvoiceCreditNoteHeader> SalesCreditNoteHeaders { get; set; } = new List<SoInvoiceCreditNoteHeader>();
}
