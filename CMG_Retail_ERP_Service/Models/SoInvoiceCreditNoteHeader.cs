using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SoInvoiceCreditNoteHeader
{
    public int Id { get; set; }

    public int OriginalInvoiceId { get; set; }

    public DateOnly? TransactionDate { get; set; }

    /// <summary>
    /// &apos;Draft&apos;, &apos;Submitted&apos;, &apos;Approved&apos;.
    /// </summary>
    public string? Status { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public int CustomerId { get; set; }

    public string BillingAddress { get; set; } = null!;

    public int SalePersonUserId { get; set; }

    public string? InvoiceNumber { get; set; }

    public string? CustomerReference { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? UpdatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    public string? CreditNoteNumber { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? TotalTaxAmount { get; set; }

    public decimal? TotalAmountRiel { get; set; }

    public decimal? ExchangeRate { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual CustomerMaster Customer { get; set; } = null!;

    public virtual SaleOrderInvoiceHeader OriginalInvoice { get; set; } = null!;

    public virtual UserMaster SalePersonUser { get; set; } = null!;

    public virtual ICollection<SoInvoiceCreditNoteDetail> SoInvoiceCreditNoteDetails { get; set; } = new List<SoInvoiceCreditNoteDetail>();

    public virtual ICollection<SoInvoiceDebitNoteHeader> SoInvoiceDebitNoteHeaders { get; set; } = new List<SoInvoiceDebitNoteHeader>();

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
