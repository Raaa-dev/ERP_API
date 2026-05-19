using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class DeliveryOrderMaster
{
    public int Id { get; set; }

    public int SoId { get; set; }

    /// <summary>
    /// &apos;Pending&apos;, &apos;Delivered&apos;
    /// </summary>
    public string? Status { get; set; }

    public DateOnly? DeliveryDateActual { get; set; }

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

    public virtual ICollection<DeliveryOrderDetail> DeliveryOrderDetails { get; set; } = new List<DeliveryOrderDetail>();

    public virtual ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
}
