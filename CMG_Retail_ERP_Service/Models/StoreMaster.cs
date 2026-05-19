using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class StoreMaster
{
    public int Id { get; set; }

    /// <summary>
    /// auto-generate by system based on store group code “Store Group Code + 3 digits Sequnce”
    /// </summary>
    public string StoreCode { get; set; } = null!;

    public string StoreNameEn { get; set; } = null!;

    public int StoreGroupId { get; set; }

    public int? StateProvinceId { get; set; }

    public int CountryId { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public bool IsActive { get; set; }

    public int CompanyId { get; set; }

    public string StoreShortName { get; set; } = null!;

    public string FinanceSystemCode { get; set; } = null!;

    public string StoreAddressEn { get; set; } = null!;

    public string StoreAddressKh { get; set; } = null!;

    public string StoreNameKh { get; set; } = null!;

    /// <summary>
    /// STORE, WAREHOUSE
    /// </summary>
    public string StoreType { get; set; } = null!;

    /// <summary>
    /// Auto get from company tax_registration_no and can edit.
    /// </summary>
    public string TaxRegistrationNo { get; set; } = null!;

    public DateOnly? DateOpened { get; set; }

    public string Postcode { get; set; } = null!;

    public int? StoreManagerUserId { get; set; }

    public bool IsScanningStore { get; set; }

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

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual ICollection<ConsignmentPurchaseHeader> ConsignmentPurchaseHeaders { get; set; } = new List<ConsignmentPurchaseHeader>();

    public virtual ICollection<CostChangeStoreMap> CostChangeStoreMaps { get; set; } = new List<CostChangeStoreMap>();

    public virtual CountryMaster Country { get; set; } = null!;

    public virtual ICollection<CouponStoreMap> CouponStoreMaps { get; set; } = new List<CouponStoreMap>();

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<CreditNoteMatchingHeader> CreditNoteMatchingHeaders { get; set; } = new List<CreditNoteMatchingHeader>();

    public virtual ICollection<DeliveryOrderHeader> DeliveryOrderHeaders { get; set; } = new List<DeliveryOrderHeader>();

    public virtual ICollection<DisposalHeader> DisposalHeaders { get; set; } = new List<DisposalHeader>();

    public virtual ICollection<GoodReceivingHeader> GoodReceivingHeaders { get; set; } = new List<GoodReceivingHeader>();

    public virtual ICollection<GoodsReturnCollectionHeader> GoodsReturnCollectionHeaders { get; set; } = new List<GoodsReturnCollectionHeader>();

    public virtual ICollection<GoodsReturnHeader> GoodsReturnHeaders { get; set; } = new List<GoodsReturnHeader>();

    public virtual ICollection<ImplodeExplodeHeader> ImplodeExplodeHeaders { get; set; } = new List<ImplodeExplodeHeader>();

    public virtual ICollection<InventoryAdjustmentHeader> InventoryAdjustmentHeaders { get; set; } = new List<InventoryAdjustmentHeader>();

    public virtual ICollection<InventoryAvgCost> InventoryAvgCosts { get; set; } = new List<InventoryAvgCost>();

    public virtual ICollection<InventoryBatch> InventoryBatches { get; set; } = new List<InventoryBatch>();

    public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();

    public virtual ICollection<InvoiceFormMaster> InvoiceFormMasters { get; set; } = new List<InvoiceFormMaster>();

    public virtual ICollection<InvoiceMatchingHeader> InvoiceMatchingHeaders { get; set; } = new List<InvoiceMatchingHeader>();

    public virtual ICollection<ItemSellingPriceMap> ItemSellingPriceMaps { get; set; } = new List<ItemSellingPriceMap>();

    public virtual ICollection<ItemStoreMap> ItemStoreMaps { get; set; } = new List<ItemStoreMap>();

    public virtual ICollection<ItemSupplierMap> ItemSupplierMaps { get; set; } = new List<ItemSupplierMap>();

    public virtual ICollection<LandingCostAllocationHeader> LandingCostAllocationHeaders { get; set; } = new List<LandingCostAllocationHeader>();

    public virtual ICollection<MembershipAccount> MembershipAccounts { get; set; } = new List<MembershipAccount>();

    public virtual ICollection<MixMatchBillStoreMap> MixMatchBillStoreMaps { get; set; } = new List<MixMatchBillStoreMap>();

    public virtual ICollection<MixMatchStoreMap> MixMatchStoreMaps { get; set; } = new List<MixMatchStoreMap>();

    public virtual ICollection<PriceChangeStoreMap> PriceChangeStoreMaps { get; set; } = new List<PriceChangeStoreMap>();

    public virtual ICollection<PurchaseOrderHeader> PurchaseOrderHeaders { get; set; } = new List<PurchaseOrderHeader>();

    public virtual ICollection<PurchaseRequestHeader> PurchaseRequestHeaders { get; set; } = new List<PurchaseRequestHeader>();

    public virtual ICollection<SalesOrderHeader> SalesOrderHeaders { get; set; } = new List<SalesOrderHeader>();

    public virtual ICollection<SalesReceiptHeader> SalesReceiptHeaders { get; set; } = new List<SalesReceiptHeader>();

    public virtual ICollection<SoInvoiceCreditNoteHeader> SoInvoiceCreditNoteHeaders { get; set; } = new List<SoInvoiceCreditNoteHeader>();

    public virtual ICollection<SoInvoiceDebitNoteHeader> SoInvoiceDebitNoteHeaders { get; set; } = new List<SoInvoiceDebitNoteHeader>();

    public virtual StateProvinceMaster? StateProvince { get; set; }

    public virtual ICollection<StockTakeAdjustmentAudit> StockTakeAdjustmentAudits { get; set; } = new List<StockTakeAdjustmentAudit>();

    public virtual ICollection<StockTakeAdjustmentHeader> StockTakeAdjustmentHeaders { get; set; } = new List<StockTakeAdjustmentHeader>();

    public virtual ICollection<StockTakePlanHeader> StockTakePlanHeaders { get; set; } = new List<StockTakePlanHeader>();

    public virtual ICollection<StockTakeSubmissionHeader> StockTakeSubmissionHeaders { get; set; } = new List<StockTakeSubmissionHeader>();

    public virtual StoreGroup StoreGroup { get; set; } = null!;

    public virtual UserMaster? StoreManagerUser { get; set; }

    public virtual ICollection<SupplierRebate> SupplierRebates { get; set; } = new List<SupplierRebate>();

    public virtual ICollection<TransferHeader> TransferHeaderFromStores { get; set; } = new List<TransferHeader>();

    public virtual ICollection<TransferHeader> TransferHeaderToStores { get; set; } = new List<TransferHeader>();

    public virtual UserMaster? UpdatedByUser { get; set; }

    public virtual ICollection<VoucherStoreMap> VoucherStoreMaps { get; set; } = new List<VoucherStoreMap>();
}
