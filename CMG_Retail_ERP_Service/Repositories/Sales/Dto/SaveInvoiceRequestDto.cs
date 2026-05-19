namespace CMG_Retail_ERP_Service.Repositories.Sales.Dto;

public class SaveInvoiceRequestDto
{
    public int Id { get; set; }

    public string CashierId { get; set; } = null!;

    public string StoreId { get; set; } = null!;

    public int ShiftId { get; set; }
    public required string PosId { get; set; }

    public int InvoiceStatusId { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public DateTime InvoiceDate { get; set; }

    public string? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public int TotalItem { get; set; }

    public double TotalQty { get; set; }

    public decimal TotalAmount { get; set; }

    public int? DiscountTypeId { get; set; }

    public decimal? DiscountPercentage { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? VatPercentage { get; set; }

    public decimal? VatAmount { get; set; }

    public decimal NetAmount { get; set; }

    public string? CashierName { get; set; }

    public string TenantId { get; set; } = null!;

    public int ExchangeRateId { get; set; }

    public bool? IsSynced { get; set; }

    public DateTime? SyncedDate { get; set; }

    public decimal? ChangedUsd { get; set; }

    public decimal? ChangedKhr { get; set; }

    public int InvoiceTypeId { get; set; }

    public int? OfflineInvoiceId { get; set; }

    public string? ReferenceNumber { get; set; }

    public bool? IsRewardProgram { get; set; }

    public bool IsCompletedSyncToErp { get; set; }
    public bool IsDeliveryMartSale { get; set; }

    public string? SyncToErpError { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public Guid? DeletedBy { get; set; }

    public DateTime? DeletedOn { get; set; }
    public decimal ExchangeRate { get; set; }
    public required string InvoiceType { get; set; }
    public required InvoiceItemDto[] InvoiceItems { get; set; }

    public required InvoicePaymentDto[] InvoicePayments { get; set; }
}
public class InvoiceItemDto
{
    public int Id { get; set; }

    public int InvoiceId { get; set; }
    public required string TaxCode { get; set; }

    public string Barcode { get; set; } = null!;

    public string DescriptionEn { get; set; } = null!;

    public string? DescriptionKh { get; set; }
    public string? BatchNumber { get; set; }

    public decimal UnitPrice { get; set; }

    public double Qty { get; set; }

    public decimal? DiscountPercentage { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? BillDiscountPercentage { get; set; }

    public decimal? BillDiscountAmount { get; set; }

    public decimal? VatPercentage { get; set; }

    public decimal? VatAmount { get; set; }

    public decimal TotalPrice { get; set; }

    public decimal TotalNetPriceBeforeBillDiscount { get; set; }

    public decimal TotalNetPrice { get; set; }

    public bool IsVoided { get; set; }

    public string TenantId { get; set; } = null!;

    public int? PromotionId { get; set; }

    public int? PromotionDetailId { get; set; }
}
public class InvoicePaymentDto
{
    public int InvoiceId { get; set; }

    public int PaymentClassId { get; set; }

    public decimal AmountUsd { get; set; }

    public decimal AmountKhr { get; set; }

    public decimal ChangedUsd { get; set; }

    public decimal ChangedKhr { get; set; }

    public string TenantId { get; set; } = null!;

    public string? CardId { get; set; }

    public string? CardOwner { get; set; }

    public required string PaymentMethodCode { get; set; }
    public string? VoucherNumber { get; set; }
    public string? CouponNumber { get; set; }
}
