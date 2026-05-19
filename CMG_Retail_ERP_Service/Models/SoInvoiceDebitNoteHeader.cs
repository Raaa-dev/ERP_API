using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SoInvoiceDebitNoteHeader
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public DateOnly TransactionDate { get; set; }

    public int CustomerId { get; set; }

    public string BillingAddress { get; set; } = null!;

    public int SalePersonUserId { get; set; }

    public string? CreditNoteNumber { get; set; }

    public int SoInvoiceCreditNoteId { get; set; }

    public string? CustomerReference { get; set; }

    public string? Status { get; set; }

    public int? CreatedById { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? DebitNoteNumber { get; set; }

    public decimal? TotalAmountRiel { get; set; }

    public decimal? ExchangeRate { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedBy { get; set; }

    public virtual CustomerMaster Customer { get; set; } = null!;

    public virtual UserMaster SalePersonUser { get; set; } = null!;

    public virtual SoInvoiceCreditNoteHeader SoInvoiceCreditNote { get; set; } = null!;

    public virtual ICollection<SoInvoiceDebitNoteDetail> SoInvoiceDebitNoteDetails { get; set; } = new List<SoInvoiceDebitNoteDetail>();

    public virtual StoreMaster Store { get; set; } = null!;
}
