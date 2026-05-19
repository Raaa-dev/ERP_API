using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SoInvoiceDebitNoteDetail
{
    public int Id { get; set; }

    public int SoInvoiceDebitNoteId { get; set; }

    public int ItemStoreId { get; set; }

    public decimal Qty { get; set; }

    public string? BatchNumber { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public bool IsDeleted { get; set; }

    public int? SoInvoiceCreditNoteDetailId { get; set; }

    public virtual ItemStoreMap ItemStore { get; set; } = null!;

    public virtual SoInvoiceCreditNoteDetail? SoInvoiceCreditNoteDetail { get; set; }

    public virtual SoInvoiceDebitNoteHeader SoInvoiceDebitNote { get; set; } = null!;
}
