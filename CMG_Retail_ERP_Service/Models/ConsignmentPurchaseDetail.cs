using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ConsignmentPurchaseDetail
{
    public int Id { get; set; }

    public int ItemStoreId { get; set; }

    public decimal SalesQty { get; set; }

    public decimal MarginPercentage { get; set; }

    public int ConsignmentId { get; set; }

    public decimal? PricePerUnit { get; set; }

    public decimal? TotalNetSales { get; set; }

    public decimal? TotalCommission { get; set; }

    public decimal? TotalAmountToBePay { get; set; }

    public DateTime? SaleDateFrom { get; set; }

    public DateTime? SaleDateTo { get; set; }

    public int? SaleReceiptDetailId { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? TaxPercentage { get; set; }

    public string? TaxCode { get; set; }

    public decimal? SaleAmountExcTax { get; set; }

    public decimal? SaleAmountIncTax { get; set; }

    public virtual ConsignmentPurchaseHeader Consignment { get; set; } = null!;

    public virtual ItemStoreMap ItemStore { get; set; } = null!;
}
