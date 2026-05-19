using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SaleOrderDetail
{
    public int Id { get; set; }

    public int SaleOrderId { get; set; }

    public int ItemStoreId { get; set; }

    public decimal Qty { get; set; }

    public string? BatchNumber { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public decimal UnitCost { get; set; }

    public decimal UnitPriceIncTax { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal Margin { get; set; }

    public decimal TotalAmount { get; set; }

    public int RetailTaxId { get; set; }

    public decimal RetailTaxRatePercentage { get; set; }

    public decimal? DeliveredQty { get; set; }

    public decimal? CancelledQty { get; set; }

    public decimal? UnitPriceExclTax { get; set; }

    public virtual ICollection<DeliveryOrderDetail> DeliveryOrderDetails { get; set; } = new List<DeliveryOrderDetail>();

    public virtual ItemStoreMap ItemStore { get; set; } = null!;

    public virtual TaxMaster RetailTax { get; set; } = null!;

    public virtual SalesOrderHeader SaleOrder { get; set; } = null!;
}
