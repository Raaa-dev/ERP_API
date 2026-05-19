using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InvoiceMatchingInvoice
{
    public int Id { get; set; }

    public int InvoiceMatchingId { get; set; }

    public DateOnly? InvoiceReceivedDate { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public decimal AmountExclTax { get; set; }

    /// <summary>
    /// To display tax amount based on supplier contract (Tax/Non-Tax)
    /// Auto populate from tax percentage
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// (Amount without tax + Tax Amount)  Auto populate
    /// </summary>
    public decimal AmountInclTax { get; set; }

    /// <summary>
    /// Auto populate from Supplier Contract
    /// </summary>
    public int? TaxId { get; set; }

    /// <summary>
    /// Auto populate from Supplier Contract
    /// </summary>
    public decimal TaxRatePercentage { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public virtual InvoiceMatchingHeader InvoiceMatching { get; set; } = null!;

    public virtual TaxMaster? Tax { get; set; }
}
