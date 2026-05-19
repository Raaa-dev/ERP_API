using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SoInvoiceCreditNoteDetail
{
    public int Id { get; set; }

    public int SoInvoiceCnId { get; set; }

    public int ItemStoreId { get; set; }

    /// <summary>
    /// Quantity being returned/credited.
    /// </summary>
    public decimal Qty { get; set; }

    public string? BatchNumber { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? TotalAmount { get; set; }

    public virtual ItemStoreMap ItemStore { get; set; } = null!;

    public virtual SoInvoiceCreditNoteHeader SoInvoiceCn { get; set; } = null!;

    public virtual ICollection<SoInvoiceDebitNoteDetail> SoInvoiceDebitNoteDetails { get; set; } = new List<SoInvoiceDebitNoteDetail>();
}
