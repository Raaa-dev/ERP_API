using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CompanyMaster
{
    public int Id { get; set; }

    /// <summary>
    /// Allow only 4 digits
    /// </summary>
    public string CompanyCode { get; set; } = null!;

    public string CompanyNameEn { get; set; } = null!;

    public string CompanyAddressEn { get; set; } = null!;

    public string CompanyAddressKh { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool IsActive { get; set; }

    public string TaxRegistrationNo { get; set; } = null!;

    public string FinanceSystemCode { get; set; } = null!;

    public int CurrencyId { get; set; }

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
    /// Tax Master.
    /// </summary>
    public int TaxRetailId { get; set; }

    /// <summary>
    /// Tax Master.
    /// </summary>
    public int TaxCostId { get; set; }

    public string CompanyNameKh { get; set; } = null!;

    public int CountryId { get; set; }

    public int StateProvinceId { get; set; }

    public bool? IsDefault { get; set; }

    public virtual ICollection<ConsignmentPurchaseHeader> ConsignmentPurchaseHeaders { get; set; } = new List<ConsignmentPurchaseHeader>();

    public virtual ICollection<CostChangeHeader> CostChangeHeaders { get; set; } = new List<CostChangeHeader>();

    public virtual CountryMaster Country { get; set; } = null!;

    public virtual ICollection<CouponHeader> CouponHeaders { get; set; } = new List<CouponHeader>();

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<CreditNoteMatchingHeader> CreditNoteMatchingHeaders { get; set; } = new List<CreditNoteMatchingHeader>();

    public virtual CurrencyMaster Currency { get; set; } = null!;

    public virtual ICollection<DeliveryOrderHeader> DeliveryOrderHeaders { get; set; } = new List<DeliveryOrderHeader>();

    public virtual ICollection<DisposalHeader> DisposalHeaders { get; set; } = new List<DisposalHeader>();

    public virtual ICollection<GoodReceivingHeader> GoodReceivingHeaders { get; set; } = new List<GoodReceivingHeader>();

    public virtual ICollection<GoodsReturnCollectionHeader> GoodsReturnCollectionHeaders { get; set; } = new List<GoodsReturnCollectionHeader>();

    public virtual ICollection<GoodsReturnHeader> GoodsReturnHeaders { get; set; } = new List<GoodsReturnHeader>();

    public virtual ICollection<ImplodeExplodeHeader> ImplodeExplodeHeaders { get; set; } = new List<ImplodeExplodeHeader>();

    public virtual ICollection<InventoryAdjustmentHeader> InventoryAdjustmentHeaders { get; set; } = new List<InventoryAdjustmentHeader>();

    public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();

    public virtual ICollection<InvoiceFormMaster> InvoiceFormMasters { get; set; } = new List<InvoiceFormMaster>();

    public virtual ICollection<InvoiceMatchingHeader> InvoiceMatchingHeaders { get; set; } = new List<InvoiceMatchingHeader>();

    public virtual ICollection<ItemDivision> ItemDivisions { get; set; } = new List<ItemDivision>();

    public virtual ICollection<LandingCostAllocationHeader> LandingCostAllocationHeaders { get; set; } = new List<LandingCostAllocationHeader>();

    public virtual ICollection<MixMatchBillHeader> MixMatchBillHeaders { get; set; } = new List<MixMatchBillHeader>();

    public virtual ICollection<MixMatchHeader> MixMatchHeaders { get; set; } = new List<MixMatchHeader>();

    public virtual ICollection<PriceChangeHeader> PriceChangeHeaders { get; set; } = new List<PriceChangeHeader>();

    public virtual ICollection<PurchaseOrderHeader> PurchaseOrderHeaders { get; set; } = new List<PurchaseOrderHeader>();

    public virtual ICollection<PurchaseRequestHeader> PurchaseRequestHeaders { get; set; } = new List<PurchaseRequestHeader>();

    public virtual ICollection<SalesOrderHeader> SalesOrderHeaders { get; set; } = new List<SalesOrderHeader>();

    public virtual ICollection<SalesReceiptHeader> SalesReceiptHeaders { get; set; } = new List<SalesReceiptHeader>();

    public virtual ICollection<SoInvoiceCreditNoteHeader> SoInvoiceCreditNoteHeaders { get; set; } = new List<SoInvoiceCreditNoteHeader>();

    public virtual ICollection<SoInvoiceDebitNoteHeader> SoInvoiceDebitNoteHeaders { get; set; } = new List<SoInvoiceDebitNoteHeader>();

    public virtual StateProvinceMaster StateProvince { get; set; } = null!;

    public virtual ICollection<StockTakeAdjustmentAudit> StockTakeAdjustmentAudits { get; set; } = new List<StockTakeAdjustmentAudit>();

    public virtual ICollection<StockTakeAdjustmentHeader> StockTakeAdjustmentHeaders { get; set; } = new List<StockTakeAdjustmentHeader>();

    public virtual ICollection<StockTakePlanHeader> StockTakePlanHeaders { get; set; } = new List<StockTakePlanHeader>();

    public virtual ICollection<StockTakeSubmissionHeader> StockTakeSubmissionHeaders { get; set; } = new List<StockTakeSubmissionHeader>();

    public virtual ICollection<StoreMaster> StoreMasters { get; set; } = new List<StoreMaster>();

    public virtual ICollection<SupplierRebate> SupplierRebates { get; set; } = new List<SupplierRebate>();

    public virtual TaxMaster TaxCost { get; set; } = null!;

    public virtual TaxMaster TaxRetail { get; set; } = null!;

    public virtual ICollection<TransferHeader> TransferHeaders { get; set; } = new List<TransferHeader>();

    public virtual UserMaster? UpdatedByUser { get; set; }

    public virtual ICollection<VoucherHeader> VoucherHeaders { get; set; } = new List<VoucherHeader>();
}
