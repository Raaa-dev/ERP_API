using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InvoiceMatchingProformaInvoice
{
    public int Id { get; set; }

    public int InvoiceMatchingId { get; set; }

    public int GrLineId { get; set; }

    public int ItemStoreId { get; set; }

    public decimal Qty { get; set; }

    /// <summary>
    /// Unit cost base on Good receiving detail (Auto populate from Inventory transaction unit cost with ref gr_line_id)
    /// </summary>
    public decimal UnitCostExclTax { get; set; }

    public decimal? FocQty { get; set; }

    /// <summary>
    /// FOLLOW_SUPPLIER_INVOICE, FOLLOW_PROFORMA_INVOICE
    /// 1.	Follow Supplier Invoice.
    /// 2.	Follow Proforma Invoice.
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// (Quantity * Unit Cost) Auto Populate
    /// </summary>
    public decimal AmountExclTax { get; set; }

    public int GrId { get; set; }

    public int ItemId { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal AmountInclTax { get; set; }

    public int? TaxId { get; set; }

    public decimal? TaxRatePercentage { get; set; }

    /// <summary>
    /// PFI, INV
    /// </summary>
    public string? Type { get; set; }

    public virtual GoodReceivingHeader Gr { get; set; } = null!;

    public virtual GoodReceivingDetail GrLine { get; set; } = null!;

    public virtual InvoiceMatchingHeader InvoiceMatching { get; set; } = null!;

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ItemStoreMap ItemStore { get; set; } = null!;

    public virtual TaxMaster? Tax { get; set; }
}
