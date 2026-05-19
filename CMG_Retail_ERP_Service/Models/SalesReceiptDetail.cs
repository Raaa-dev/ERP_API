using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SalesReceiptDetail
{
    public int Id { get; set; }

    /// <summary>
    /// Links line item to receipt
    /// </summary>
    public int SaleReceiptId { get; set; }

    /// <summary>
    /// Quantity sold for the item (POS Quantity)
    /// </summary>
    public decimal SalesQty { get; set; }

    /// <summary>
    /// Item price (system price or POS price)
    /// </summary>
    public decimal PricePerUnit { get; set; }

    /// <summary>
    /// Discount given for this item
    /// </summary>
    public decimal? DiscountAmount { get; set; }

    /// <summary>
    /// Item tax amount
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// Item net price after discount.
    /// </summary>
    public decimal? TotalNetSales { get; set; }

    /// <summary>
    /// Batch Number/Expired Date
    /// </summary>
    public string? BatchNumber { get; set; }

    /// <summary>
    /// Expiry Date of the item sold
    /// </summary>
    public DateOnly? ExpiryDate { get; set; }

    /// <summary>
    /// SLS- Sales inventory will bededucted, RTN- Return inventory will be added.
    /// </summary>
    public string? TransactionType { get; set; }

    public decimal? SystemPrice { get; set; }

    public decimal? RetailTaxRate { get; set; }

    /// <summary>
    /// Item net price before discount.
    /// </summary>
    public decimal? TotalSales { get; set; }

    /// <summary>
    /// Sales Amount Exc. Tax
    /// </summary>
    public decimal? SaleAmountExcTax { get; set; }

    public string? RetailTaxCode { get; set; }

    public string? ItemCode { get; set; }

    public string? ItemBarcode { get; set; }

    public int? ItemId { get; set; }

    public DateTime? TransactionDate { get; set; }

    /// <summary>
    /// Net Sales Inc. Tax = [Gross Sales – Discount]
    /// </summary>
    public decimal? NetSalesIncTax { get; set; }

    /// <summary>
    /// Net Sales = [Net Sales Inc. Tax – Tax Amount]
    /// </summary>
    public decimal? NetSalesExcTax { get; set; }

    /// <summary>
    /// Margin = [Net Sales Exc. Tax – Sales Cost]
    /// </summary>
    public decimal? Margin { get; set; }

    /// <summary>
    /// Margin % = [Margin Amount / Net Sales Exc. Tax] * 100
    /// </summary>
    public decimal? MarginPercentage { get; set; }

    public bool IsVoid { get; set; }

    public virtual ItemMaster? Item { get; set; }

    public virtual SalesReceiptHeader SaleReceipt { get; set; } = null!;
}
