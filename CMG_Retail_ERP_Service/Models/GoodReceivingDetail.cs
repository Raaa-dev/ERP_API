using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class GoodReceivingDetail
{
    public int Id { get; set; }

    public int GrId { get; set; }

    public int PoLineId { get; set; }

    public int ItemStoreId { get; set; }

    public decimal ReceivingQty { get; set; }

    public decimal? FocQty { get; set; }

    public string? BatchNo { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public decimal PoOrderQty { get; set; }

    public decimal PoLineRemainingQty { get; set; }

    public decimal PoFocQty { get; set; }

    public decimal PoFocRemainingQty { get; set; }

    public int ItemId { get; set; }

    public int? PurchaseTaxRateId { get; set; }

    public decimal? PurchaseTaxRatePercentage { get; set; }

    public decimal? TotalTaxAmount { get; set; }

    /// <summary>
    /// Net cost calculate without tax and discount
    /// </summary>
    public decimal? NetCostExclTax { get; set; }

    public decimal? TotalCostInclTax { get; set; }

    public decimal? UnitCost { get; set; }

    /// <summary>
    /// Allocation %
    ///  [Total Item Cost by Line] ÷ [Total Cost Per Receiving]
    /// </summary>
    public decimal? AllocationPercentage { get; set; }

    /// <summary>
    /// LCF Allocation Cost
    /// [Total LCF Cost] * [Allocation %]
    /// </summary>
    public decimal? LcfAllocationCost { get; set; }

    /// <summary>
    /// [LCF Allocation Cost] + [NET COST EXCLUDE TAX]
    /// </summary>
    public decimal? FinalItemCost { get; set; }

    public virtual GoodReceivingHeader Gr { get; set; } = null!;

    public virtual ICollection<InvoiceMatchingProformaInvoice> InvoiceMatchingProformaInvoices { get; set; } = new List<InvoiceMatchingProformaInvoice>();

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ItemStoreMap ItemStore { get; set; } = null!;

    public virtual PurchaseOrderDetail PoLine { get; set; } = null!;

    public virtual TaxMaster? PurchaseTaxRate { get; set; }
}
