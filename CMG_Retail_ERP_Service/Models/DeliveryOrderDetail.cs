using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class DeliveryOrderDetail
{
    public int Id { get; set; }

    /// <summary>
    /// Links line item to DO header
    /// </summary>
    public int DeliveryOrderId { get; set; }

    /// <summary>
    /// Links back to the original SO line
    /// </summary>
    public int SoDetailId { get; set; }

    /// <summary>
    /// Actual delivery quantity (editable in &apos;Pending&apos; status)
    /// </summary>
    public decimal Qty { get; set; }

    public string? BatchNumber { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public virtual DeliveryOrderHeader DeliveryOrder { get; set; } = null!;

    public virtual ICollection<SaleOrderInvoiceDetail> SaleOrderInvoiceDetails { get; set; } = new List<SaleOrderInvoiceDetail>();

    public virtual SaleOrderDetail SoDetail { get; set; } = null!;
}
