using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PaymentMethodMaster
{
    public int Id { get; set; }

    /// <summary>
    /// This is the short code (e.g., &apos;KHR&apos;, &apos;USD&apos;, &apos;COR&apos;, &apos;CRC&apos;, &apos;CSC&apos;, &apos;CSG&apos;)
    /// </summary>
    public string PaymentMethodCode { get; set; } = null!;

    /// <summary>
    /// Full description (e.g., &apos;Cash (KHR)&apos;, &apos;Credit Card&apos;, &apos;CBCB (KHQR)&apos;).
    /// </summary>
    public string PaymentMethodDescription { get; set; } = null!;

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

    /// <summary>
    /// CASH, BANK_TRANSFER, VOUCHER, CREDIT_CARD, SALE_ON_CREDIT, CHEQUE, OTHER,CMCB_QR
    /// </summary>
    public string PaymentMethodType { get; set; } = null!;

    public bool IsActive { get; set; }

    public string? SalesChannel { get; set; }

    public int? CurrencyId { get; set; }

    public virtual CurrencyMaster? Currency { get; set; }

    public virtual ICollection<SalesReceiptPayment> SalesReceiptPayments { get; set; } = new List<SalesReceiptPayment>();
}
