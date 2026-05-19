using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InvoiceMatchingHeader
{
    public int Id { get; set; }

    public string MatchNumber { get; set; } = null!;

    public int SupplierId { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    /// <summary>
    /// Auto populate from Supplier Master
    /// </summary>
    public int CurrencyId { get; set; }

    public int SupplierContractId { get; set; }

    /// <summary>
    /// DRAFTED, PENDING, SUBMITTED, COMPLETED_MATCHING, REJECTED
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// LOCAL, INDENT
    /// </summary>
    public string SupplierType { get; set; } = null!;

    public int? CreditTermId { get; set; }

    /// <summary>
    /// AUTO, MANUAL
    /// </summary>
    public string? CreateMethod { get; set; }

    public decimal? TaxRatePercentage { get; set; }

    public decimal? InvoiceTotalAmtExclTax { get; set; }

    public decimal? InvoiceTotalTaxAmount { get; set; }

    public decimal? InvoiceTotalAmountInclTax { get; set; }

    public decimal? PfiTotalAmountExclTax { get; set; }

    public decimal? PfiTotalTaxAmount { get; set; }

    public decimal? PfiTotalAmountInclTax { get; set; }

    public string? Remark { get; set; }

    public int? TaxRateId { get; set; }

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

    public decimal? PfiInvAmountExclTax { get; set; }

    public decimal? PfiInvTaxAmount { get; set; }

    public decimal? PfiInvAmountInclTax { get; set; }

    /// <summary>
    /// GENERATED ALWAYS AS ((pfi_inv_amount_excl_tax - pfi_total_amount_excl_tax))
    /// </summary>
    public decimal? AdjustedAmount { get; set; }

    /// <summary>
    /// GENERATED ALWAYS AS ((pfi_inv_amount_excl_tax - invoice_total_amt_excl_tax))
    /// </summary>
    public decimal? TotalVarianceAmount { get; set; }

    public DateTime? MatchedDate { get; set; }

    public decimal? TotalToleranceAmount { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual CreditTermMaster? CreditTerm { get; set; }

    public virtual CurrencyMaster Currency { get; set; } = null!;

    public virtual ICollection<InvoiceMatchingInvoice> InvoiceMatchingInvoices { get; set; } = new List<InvoiceMatchingInvoice>();

    public virtual ICollection<InvoiceMatchingProformaInvoice> InvoiceMatchingProformaInvoices { get; set; } = new List<InvoiceMatchingProformaInvoice>();

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;

    public virtual TaxMaster? TaxRate { get; set; }

    public virtual UserMaster? UpdatedByUser { get; set; }
}
