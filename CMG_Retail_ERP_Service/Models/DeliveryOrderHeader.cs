using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class DeliveryOrderHeader
{
    public int Id { get; set; }

    public int SaleOrderId { get; set; }

    /// <summary>
    /// &apos;Pending&apos;, &apos;Delivered&apos;
    /// </summary>
    public string? Status { get; set; }

    public DateOnly DeliveryDate { get; set; }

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

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public string SaleOrderNumber { get; set; } = null!;

    /// <summary>
    /// Format:
    /// 
    /// [Prefix “DO” + YYMM + Sequence 6 digits]
    /// 
    /// Example: DO-2511-000310
    /// </summary>
    public string DeliveryOrderNumber { get; set; } = null!;

    public DateOnly TransactionDate { get; set; }

    public int SalePersonUserId { get; set; }

    public int CustomerId { get; set; }

    public string BillingAddress { get; set; } = null!;

    /// <summary>
    /// INTERNAL_TRANSPORTER, EXTERNAL_TRANSPORTER
    /// </summary>
    public string Transporter { get; set; } = null!;

    public string ShippingAddress { get; set; } = null!;

    public string? CustomerReference { get; set; }

    public decimal? TotalQty { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual CustomerMaster Customer { get; set; } = null!;

    public virtual ICollection<DeliveryOrderDetail> DeliveryOrderDetails { get; set; } = new List<DeliveryOrderDetail>();

    public virtual SalesOrderHeader SaleOrder { get; set; } = null!;

    public virtual ICollection<SaleOrderInvoiceHeader> SaleOrderInvoiceHeaders { get; set; } = new List<SaleOrderInvoiceHeader>();

    public virtual UserMaster SalePersonUser { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
