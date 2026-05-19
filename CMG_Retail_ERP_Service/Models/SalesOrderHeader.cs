using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SalesOrderHeader
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    /// <summary>
    /// To select transaction date.
    /// Date selected must not be a future date.
    /// (Default today)
    /// </summary>
    public DateOnly TransactionDate { get; set; }

    public int CustomerId { get; set; }

    public int SalePersonUserId { get; set; }

    /// <summary>
    /// Wholesale
    /// </summary>
    public string Channel { get; set; } = null!;

    /// <summary>
    /// DRAFT, SUBMITTED, APPROVED, REJECTED, CANCELLED, COMPLETED, INCOMPLETE
    /// </summary>
    public string Status { get; set; } = null!;

    public string? CustomerReference { get; set; }

    public DateOnly DeliveryDate { get; set; }

    /// <summary>
    /// Format:
    /// 
    /// [Prefix “SO” + YYMM + Sequence 6 digits]
    /// 
    /// Example: SO-2511-000310
    /// </summary>
    public string SaleOrderNumber { get; set; } = null!;

    public string BillingAddress { get; set; } = null!;

    /// <summary>
    /// INTERNAL_TRANSPORTER, EXTERNAL_TRANSPORTER
    /// •	Internal Transporter
    /// •	External Transporter
    /// </summary>
    public string Transporter { get; set; } = null!;

    public string ShippingAddress { get; set; } = null!;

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

    public decimal? TotalAmount { get; set; }

    public decimal? TotalTaxAmount { get; set; }

    public decimal? TotalOrderedQty { get; set; }

    public decimal? TotalDeliveredQty { get; set; }

    public decimal? TotalCancelledQty { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual CustomerMaster Customer { get; set; } = null!;

    public virtual ICollection<DeliveryOrderHeader> DeliveryOrderHeaders { get; set; } = new List<DeliveryOrderHeader>();

    public virtual ICollection<SaleOrderDetail> SaleOrderDetails { get; set; } = new List<SaleOrderDetail>();

    public virtual UserMaster SalePersonUser { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
