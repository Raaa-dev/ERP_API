using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SaleOrderInvoiceHeader
{
    public int Id { get; set; }

    public int DeliveryOrderId { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public decimal? TotalAmount { get; set; }

    /// <summary>
    /// PENDING, COMPLETED
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// System-generated Invoice number.
    /// </summary>
    public string? InvoiceNumber { get; set; }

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

    public decimal? ExchangeRate { get; set; }

    public decimal? TotalAmountRiel { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual DeliveryOrderHeader DeliveryOrder { get; set; } = null!;

    public virtual ICollection<SaleOrderInvoiceDetail> SaleOrderInvoiceDetails { get; set; } = new List<SaleOrderInvoiceDetail>();

    public virtual ICollection<SoInvoiceCreditNoteHeader> SoInvoiceCreditNoteHeaders { get; set; } = new List<SoInvoiceCreditNoteHeader>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
