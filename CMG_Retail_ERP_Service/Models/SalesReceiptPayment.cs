using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SalesReceiptPayment
{
    public int Id { get; set; }

    public int SaleReceiptId { get; set; }

    public int PaymentMethodId { get; set; }

    public string? VoucherNumber { get; set; }

    public string? CreditCardNumber { get; set; }

    /// <summary>
    /// Rounding Amount = (Tender Amount - Total Net Sales)
    /// </summary>
    public decimal? RoundingAmount { get; set; }

    public string? PaymentType { get; set; }

    public string? MerchantCode { get; set; }

    /// <summary>
    /// POS terminal ID used to scan the credit card.
    /// </summary>
    public string? TerminalId { get; set; }

    public string? ApprovalCode { get; set; }

    public string? BankTransferNo { get; set; }

    public decimal? PaidAmount { get; set; }

    /// <summary>
    /// Amount of change returned to the customer when the cash payment exceeds the sales amount.
    /// </summary>
    public decimal? ChangeAmount { get; set; }

    public string? CouponNumber { get; set; }

    public virtual PaymentMethodMaster PaymentMethod { get; set; } = null!;

    public virtual SalesReceiptHeader SaleReceipt { get; set; } = null!;
}
