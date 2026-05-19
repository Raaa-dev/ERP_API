using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SalesReceiptHeader
{
    public int Id { get; set; }

    public string ReceiptNumber { get; set; } = null!;

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public string? PosNumber { get; set; }

    /// <summary>
    /// &apos;Sales&apos;, &apos;Refund&apos;
    /// </summary>
    public string TransactionType { get; set; } = null!;

    public DateTime TransactionDateTime { get; set; }

    public string CashierUserId { get; set; } = null!;

    public string? SalesPersonUserId { get; set; }

    public int? CustomerMemAccountId { get; set; }

    public decimal TotalGrossSales { get; set; }

    public int? MembershipId { get; set; }

    public decimal? TotalDiscount { get; set; }

    public decimal? TotalNetSales { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? SaleAmountExcTax { get; set; }

    public decimal? TenderAmount { get; set; }

    public decimal? RoundingAmount { get; set; }

    public DateTime? PostingDate { get; set; }

    public string? OriginalReceiptNumber { get; set; }

    public string? ShiftId { get; set; }

    public decimal? ExchangeRate { get; set; }

    public int? PosExchangeRateId { get; set; }

    public bool? IsDeliveryMartSale { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual ICollection<SalesReceiptDetail> SalesReceiptDetails { get; set; } = new List<SalesReceiptDetail>();

    public virtual ICollection<SalesReceiptPayment> SalesReceiptPayments { get; set; } = new List<SalesReceiptPayment>();

    public virtual StoreMaster Store { get; set; } = null!;
}
