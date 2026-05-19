using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class UserMaster
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string? Password { get; set; }

    public bool IsActive { get; set; }

    public string EmployeeId { get; set; } = null!;

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Position { get; set; }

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
    /// System,Identity
    /// </summary>
    public string UserType { get; set; } = null!;

    public bool? IsAllowNotification { get; set; }

    public bool? IsAllowTelegram { get; set; }

    public bool? IsAllowEmail { get; set; }

    public int? SignatureId { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual ICollection<BrandMaster> BrandMasterCreatedByUsers { get; set; } = new List<BrandMaster>();

    public virtual ICollection<BrandMaster> BrandMasterUpdatedByUsers { get; set; } = new List<BrandMaster>();

    public virtual ICollection<CompanyMaster> CompanyMasterCreatedByUsers { get; set; } = new List<CompanyMaster>();

    public virtual ICollection<CompanyMaster> CompanyMasterUpdatedByUsers { get; set; } = new List<CompanyMaster>();

    public virtual ICollection<ConsignmentPurchaseHeader> ConsignmentPurchaseHeaderCreatedByNavigations { get; set; } = new List<ConsignmentPurchaseHeader>();

    public virtual ICollection<ConsignmentPurchaseHeader> ConsignmentPurchaseHeaderUpdatedByNavigations { get; set; } = new List<ConsignmentPurchaseHeader>();

    public virtual ICollection<CostChangeHeader> CostChangeHeaderCreatedByUsers { get; set; } = new List<CostChangeHeader>();

    public virtual ICollection<CostChangeHeader> CostChangeHeaderUpdatedByUsers { get; set; } = new List<CostChangeHeader>();

    public virtual ICollection<CountryMaster> CountryMasterCreatedByUsers { get; set; } = new List<CountryMaster>();

    public virtual ICollection<CountryMaster> CountryMasterUpdatedByUsers { get; set; } = new List<CountryMaster>();

    public virtual ICollection<CouponHeader> CouponHeaderCreatedByUsers { get; set; } = new List<CouponHeader>();

    public virtual ICollection<CouponHeader> CouponHeaderUpdatedByUsers { get; set; } = new List<CouponHeader>();

    public virtual ICollection<CreditNoteMatchingHeader> CreditNoteMatchingHeaderApprovedByUsers { get; set; } = new List<CreditNoteMatchingHeader>();

    public virtual ICollection<CreditNoteMatchingHeader> CreditNoteMatchingHeaderCreatedByUsers { get; set; } = new List<CreditNoteMatchingHeader>();

    public virtual ICollection<CreditNoteMatchingHeader> CreditNoteMatchingHeaderUpdatedByUsers { get; set; } = new List<CreditNoteMatchingHeader>();

    public virtual ICollection<CurrencyMaster> CurrencyMasterCreatedByUsers { get; set; } = new List<CurrencyMaster>();

    public virtual ICollection<CurrencyMaster> CurrencyMasterUpdatedByUsers { get; set; } = new List<CurrencyMaster>();

    public virtual ICollection<CustomerMaster> CustomerMasterCreatedByUsers { get; set; } = new List<CustomerMaster>();

    public virtual ICollection<CustomerMaster> CustomerMasterUpdatedByUsers { get; set; } = new List<CustomerMaster>();

    public virtual ICollection<CustomerSpecialPriceHeader> CustomerSpecialPriceHeaderCreatedByUsers { get; set; } = new List<CustomerSpecialPriceHeader>();

    public virtual ICollection<CustomerSpecialPriceHeader> CustomerSpecialPriceHeaderUpdatedByUsers { get; set; } = new List<CustomerSpecialPriceHeader>();

    public virtual ICollection<CustomerSpecialPriceImportLog> CustomerSpecialPriceImportLogs { get; set; } = new List<CustomerSpecialPriceImportLog>();

    public virtual ICollection<DeliveryOrderHeader> DeliveryOrderHeaderCreatedByUsers { get; set; } = new List<DeliveryOrderHeader>();

    public virtual ICollection<DeliveryOrderHeader> DeliveryOrderHeaderSalePersonUsers { get; set; } = new List<DeliveryOrderHeader>();

    public virtual ICollection<DeliveryOrderHeader> DeliveryOrderHeaderUpdatedByUsers { get; set; } = new List<DeliveryOrderHeader>();

    public virtual ICollection<DeviceToken> DeviceTokens { get; set; } = new List<DeviceToken>();

    public virtual ICollection<DisposalHeader> DisposalHeaderCreatedByUsers { get; set; } = new List<DisposalHeader>();

    public virtual ICollection<DisposalHeader> DisposalHeaderUpdatedByUsers { get; set; } = new List<DisposalHeader>();

    public virtual ICollection<ExchangeRateMaster> ExchangeRateMasterCreatedByUsers { get; set; } = new List<ExchangeRateMaster>();

    public virtual ICollection<ExchangeRateMaster> ExchangeRateMasterUpdatedByUsers { get; set; } = new List<ExchangeRateMaster>();

    public virtual ICollection<FileLocation> FileLocations { get; set; } = new List<FileLocation>();

    public virtual ICollection<GoodReceivingHeader> GoodReceivingHeaderCompletedMatchingByUsers { get; set; } = new List<GoodReceivingHeader>();

    public virtual ICollection<GoodReceivingHeader> GoodReceivingHeaderCreatedByUsers { get; set; } = new List<GoodReceivingHeader>();

    public virtual ICollection<GoodReceivingHeader> GoodReceivingHeaderReceivedByUsers { get; set; } = new List<GoodReceivingHeader>();

    public virtual ICollection<GoodReceivingHeader> GoodReceivingHeaderUpdatedByUsers { get; set; } = new List<GoodReceivingHeader>();

    public virtual ICollection<GoodsReturnCollectionHeader> GoodsReturnCollectionHeaderCollectedByUsers { get; set; } = new List<GoodsReturnCollectionHeader>();

    public virtual ICollection<GoodsReturnCollectionHeader> GoodsReturnCollectionHeaderCreatedByUsers { get; set; } = new List<GoodsReturnCollectionHeader>();

    public virtual ICollection<GoodsReturnCollectionHeader> GoodsReturnCollectionHeaderUpdatedByUsers { get; set; } = new List<GoodsReturnCollectionHeader>();

    public virtual ICollection<GoodsReturnHeader> GoodsReturnHeaderCollectedByUsers { get; set; } = new List<GoodsReturnHeader>();

    public virtual ICollection<GoodsReturnHeader> GoodsReturnHeaderCreatedByUsers { get; set; } = new List<GoodsReturnHeader>();

    public virtual ICollection<GoodsReturnHeader> GoodsReturnHeaderUpdatedByUsers { get; set; } = new List<GoodsReturnHeader>();

    public virtual ICollection<ImplodeExplodeHeader> ImplodeExplodeHeaderCreatedByUsers { get; set; } = new List<ImplodeExplodeHeader>();

    public virtual ICollection<ImplodeExplodeHeader> ImplodeExplodeHeaderUpdatedByUsers { get; set; } = new List<ImplodeExplodeHeader>();

    public virtual ICollection<ImportLog> ImportLogApproverUsers { get; set; } = new List<ImportLog>();

    public virtual ICollection<ImportLog> ImportLogCreatedByUsers { get; set; } = new List<ImportLog>();

    public virtual ICollection<InventoryAdjustmentHeader> InventoryAdjustmentHeaderApprovedByUsers { get; set; } = new List<InventoryAdjustmentHeader>();

    public virtual ICollection<InventoryAdjustmentHeader> InventoryAdjustmentHeaderCreatedByUsers { get; set; } = new List<InventoryAdjustmentHeader>();

    public virtual ICollection<InventoryAdjustmentHeader> InventoryAdjustmentHeaderRejectedByUsers { get; set; } = new List<InventoryAdjustmentHeader>();

    public virtual ICollection<InventoryAdjustmentHeader> InventoryAdjustmentHeaderSubmittedByUsers { get; set; } = new List<InventoryAdjustmentHeader>();

    public virtual ICollection<InventoryAdjustmentHeader> InventoryAdjustmentHeaderUpdatedByUsers { get; set; } = new List<InventoryAdjustmentHeader>();

    public virtual ICollection<InvoiceFormMaster> InvoiceFormMasterCreatedByUsers { get; set; } = new List<InvoiceFormMaster>();

    public virtual ICollection<InvoiceFormMaster> InvoiceFormMasterUpdatedByUsers { get; set; } = new List<InvoiceFormMaster>();

    public virtual ICollection<InvoiceMatchingHeader> InvoiceMatchingHeaderCreatedByUsers { get; set; } = new List<InvoiceMatchingHeader>();

    public virtual ICollection<InvoiceMatchingHeader> InvoiceMatchingHeaderUpdatedByUsers { get; set; } = new List<InvoiceMatchingHeader>();

    public virtual ICollection<ItemBarcodeMap> ItemBarcodeMapCreatedByUsers { get; set; } = new List<ItemBarcodeMap>();

    public virtual ICollection<ItemBarcodeMap> ItemBarcodeMapUpdatedByUsers { get; set; } = new List<ItemBarcodeMap>();

    public virtual ICollection<ItemDivision> ItemDivisionCreatedByUsers { get; set; } = new List<ItemDivision>();

    public virtual ICollection<ItemDivision> ItemDivisionUpdatedByUsers { get; set; } = new List<ItemDivision>();

    public virtual ICollection<ItemGroupHeader> ItemGroupHeaderCreatedByUsers { get; set; } = new List<ItemGroupHeader>();

    public virtual ICollection<ItemGroupHeader> ItemGroupHeaderUpdatedByUsers { get; set; } = new List<ItemGroupHeader>();

    public virtual ICollection<LandingCostAllocationHeader> LandingCostAllocationHeaderApprovedByUsers { get; set; } = new List<LandingCostAllocationHeader>();

    public virtual ICollection<LandingCostAllocationHeader> LandingCostAllocationHeaderCreatedByUsers { get; set; } = new List<LandingCostAllocationHeader>();

    public virtual ICollection<LandingCostAllocationHeader> LandingCostAllocationHeaderUpdatedByUsers { get; set; } = new List<LandingCostAllocationHeader>();

    public virtual ICollection<MembershipMaster> MembershipMasterCreatedByUsers { get; set; } = new List<MembershipMaster>();

    public virtual ICollection<MembershipMaster> MembershipMasterUpdatedByUsers { get; set; } = new List<MembershipMaster>();

    public virtual ICollection<MembershipTier> MembershipTierCreatedByUsers { get; set; } = new List<MembershipTier>();

    public virtual ICollection<MembershipTierItemMap> MembershipTierItemMapCreatedByUsers { get; set; } = new List<MembershipTierItemMap>();

    public virtual ICollection<MembershipTierItemMap> MembershipTierItemMapUpdatedByUsers { get; set; } = new List<MembershipTierItemMap>();

    public virtual ICollection<MembershipTier> MembershipTierUpdatedByUsers { get; set; } = new List<MembershipTier>();

    public virtual ICollection<MixMatchBillHeader> MixMatchBillHeaderCreatedByUsers { get; set; } = new List<MixMatchBillHeader>();

    public virtual ICollection<MixMatchBillHeader> MixMatchBillHeaderUpdatedByUsers { get; set; } = new List<MixMatchBillHeader>();

    public virtual ICollection<MixMatchHeader> MixMatchHeaderCreatedByUsers { get; set; } = new List<MixMatchHeader>();

    public virtual ICollection<MixMatchHeader> MixMatchHeaderUpdatedByUsers { get; set; } = new List<MixMatchHeader>();

    public virtual ICollection<Notification> NotificationActorUsers { get; set; } = new List<Notification>();

    public virtual ICollection<Notification> NotificationUsers { get; set; } = new List<Notification>();

    public virtual ICollection<PriceChangeHeader> PriceChangeHeaderCreatedByUsers { get; set; } = new List<PriceChangeHeader>();

    public virtual ICollection<PriceChangeHeader> PriceChangeHeaderUpdatedByUsers { get; set; } = new List<PriceChangeHeader>();

    public virtual ICollection<PromotionGroup> PromotionGroupCreatedByUsers { get; set; } = new List<PromotionGroup>();

    public virtual ICollection<PromotionGroup> PromotionGroupUpdatedByUsers { get; set; } = new List<PromotionGroup>();

    public virtual ICollection<PurchaseOrderHeader> PurchaseOrderHeaderApprovedByUsers { get; set; } = new List<PurchaseOrderHeader>();

    public virtual ICollection<PurchaseOrderHeader> PurchaseOrderHeaderCreatedByUsers { get; set; } = new List<PurchaseOrderHeader>();

    public virtual ICollection<PurchaseOrderHeader> PurchaseOrderHeaderSubmittedByUsers { get; set; } = new List<PurchaseOrderHeader>();

    public virtual ICollection<PurchaseOrderHeader> PurchaseOrderHeaderUpdatedByUsers { get; set; } = new List<PurchaseOrderHeader>();

    public virtual ICollection<PurchaseRequestHeader> PurchaseRequestHeaderCreatedByUsers { get; set; } = new List<PurchaseRequestHeader>();

    public virtual ICollection<PurchaseRequestHeader> PurchaseRequestHeaderUpdatedByUsers { get; set; } = new List<PurchaseRequestHeader>();

    public virtual ICollection<ReasonCodeMaster> ReasonCodeMasterCreatedByUsers { get; set; } = new List<ReasonCodeMaster>();

    public virtual ICollection<ReasonCodeMaster> ReasonCodeMasterUpdatedByUsers { get; set; } = new List<ReasonCodeMaster>();

    public virtual ICollection<RebateCodeMaster> RebateCodeMasterCreatedByUsers { get; set; } = new List<RebateCodeMaster>();

    public virtual ICollection<RebateCodeMaster> RebateCodeMasterUpdatedByUsers { get; set; } = new List<RebateCodeMaster>();

    public virtual ICollection<SaleOrderInvoiceHeader> SaleOrderInvoiceHeaderCreatedByUsers { get; set; } = new List<SaleOrderInvoiceHeader>();

    public virtual ICollection<SaleOrderInvoiceHeader> SaleOrderInvoiceHeaderUpdatedByUsers { get; set; } = new List<SaleOrderInvoiceHeader>();

    public virtual ICollection<SalesOrderHeader> SalesOrderHeaderCreatedByUsers { get; set; } = new List<SalesOrderHeader>();

    public virtual ICollection<SalesOrderHeader> SalesOrderHeaderSalePersonUsers { get; set; } = new List<SalesOrderHeader>();

    public virtual ICollection<SalesOrderHeader> SalesOrderHeaderUpdatedByUsers { get; set; } = new List<SalesOrderHeader>();

    public virtual FileLocation? Signature { get; set; }

    public virtual ICollection<SoInvoiceCreditNoteHeader> SoInvoiceCreditNoteHeaderCreatedByUsers { get; set; } = new List<SoInvoiceCreditNoteHeader>();

    public virtual ICollection<SoInvoiceCreditNoteHeader> SoInvoiceCreditNoteHeaderSalePersonUsers { get; set; } = new List<SoInvoiceCreditNoteHeader>();

    public virtual ICollection<SoInvoiceCreditNoteHeader> SoInvoiceCreditNoteHeaderUpdatedByUsers { get; set; } = new List<SoInvoiceCreditNoteHeader>();

    public virtual ICollection<SoInvoiceDebitNoteHeader> SoInvoiceDebitNoteHeaderCreatedBies { get; set; } = new List<SoInvoiceDebitNoteHeader>();

    public virtual ICollection<SoInvoiceDebitNoteHeader> SoInvoiceDebitNoteHeaderSalePersonUsers { get; set; } = new List<SoInvoiceDebitNoteHeader>();

    public virtual ICollection<StateProvinceMaster> StateProvinceMasterCreatedByUsers { get; set; } = new List<StateProvinceMaster>();

    public virtual ICollection<StateProvinceMaster> StateProvinceMasterUpdatedByUsers { get; set; } = new List<StateProvinceMaster>();

    public virtual ICollection<StockTakeAdjustmentHeader> StockTakeAdjustmentHeaderCreatedByUsers { get; set; } = new List<StockTakeAdjustmentHeader>();

    public virtual ICollection<StockTakeAdjustmentHeader> StockTakeAdjustmentHeaderUpdatedByUsers { get; set; } = new List<StockTakeAdjustmentHeader>();

    public virtual ICollection<StockTakePlanHeader> StockTakePlanHeaderConfirmByUsers { get; set; } = new List<StockTakePlanHeader>();

    public virtual ICollection<StockTakePlanHeader> StockTakePlanHeaderCreatedByUsers { get; set; } = new List<StockTakePlanHeader>();

    public virtual ICollection<StockTakePlanHeader> StockTakePlanHeaderExecutedByUsers { get; set; } = new List<StockTakePlanHeader>();

    public virtual ICollection<StockTakePlanHeader> StockTakePlanHeaderUpdatedByUsers { get; set; } = new List<StockTakePlanHeader>();

    public virtual ICollection<StockTakeSubmissionHeader> StockTakeSubmissionHeaderCreatedByUsers { get; set; } = new List<StockTakeSubmissionHeader>();

    public virtual ICollection<StockTakeSubmissionHeader> StockTakeSubmissionHeaderUpdatedByUsers { get; set; } = new List<StockTakeSubmissionHeader>();

    public virtual ICollection<StoreGroup> StoreGroupCreatedByUsers { get; set; } = new List<StoreGroup>();

    public virtual ICollection<StoreGroup> StoreGroupUpdatedByUsers { get; set; } = new List<StoreGroup>();

    public virtual ICollection<StoreMaster> StoreMasterCreatedByUsers { get; set; } = new List<StoreMaster>();

    public virtual ICollection<StoreMaster> StoreMasterStoreManagerUsers { get; set; } = new List<StoreMaster>();

    public virtual ICollection<StoreMaster> StoreMasterUpdatedByUsers { get; set; } = new List<StoreMaster>();

    public virtual ICollection<SupplierContractMaster> SupplierContractMasterCreatedByUsers { get; set; } = new List<SupplierContractMaster>();

    public virtual ICollection<SupplierContractMaster> SupplierContractMasterUpdatedByUsers { get; set; } = new List<SupplierContractMaster>();

    public virtual ICollection<SupplierMaster> SupplierMasterCreatedByUsers { get; set; } = new List<SupplierMaster>();

    public virtual ICollection<SupplierMaster> SupplierMasterUpdatedByUsers { get; set; } = new List<SupplierMaster>();

    public virtual ICollection<SupplierRebate> SupplierRebateCreatedByUsers { get; set; } = new List<SupplierRebate>();

    public virtual ICollection<SupplierRebate> SupplierRebateUpdatedByUsers { get; set; } = new List<SupplierRebate>();

    public virtual ICollection<SystemSetting> SystemSettingCreatedByUsers { get; set; } = new List<SystemSetting>();

    public virtual ICollection<SystemSetting> SystemSettingUpdatedByUsers { get; set; } = new List<SystemSetting>();

    public virtual ICollection<TaxMaster> TaxMasterCreatedByUsers { get; set; } = new List<TaxMaster>();

    public virtual ICollection<TaxMaster> TaxMasterUpdatedByUsers { get; set; } = new List<TaxMaster>();

    public virtual ICollection<Template> TemplateCreatedByUsers { get; set; } = new List<Template>();

    public virtual ICollection<Template> TemplateUpdatedByUsers { get; set; } = new List<Template>();

    public virtual ICollection<TransferHeader> TransferHeaderCreatedByUsers { get; set; } = new List<TransferHeader>();

    public virtual ICollection<TransferHeader> TransferHeaderUpdatedByUsers { get; set; } = new List<TransferHeader>();

    public virtual ICollection<TransferHeader> TransferHeaderVerifiedByUsers { get; set; } = new List<TransferHeader>();

    public virtual ICollection<TransferVarianceHeader> TransferVarianceHeaderCreatedByUsers { get; set; } = new List<TransferVarianceHeader>();

    public virtual ICollection<TransferVarianceHeader> TransferVarianceHeaderUpdatedByUsers { get; set; } = new List<TransferVarianceHeader>();

    public virtual ICollection<TransferVerifyInHeader> TransferVerifyInHeaderCreatedByUsers { get; set; } = new List<TransferVerifyInHeader>();

    public virtual ICollection<TransferVerifyInHeader> TransferVerifyInHeaderUpdatedByUsers { get; set; } = new List<TransferVerifyInHeader>();

    public virtual ICollection<TransferVerifyInHeader> TransferVerifyInHeaderVerifiedByUsers { get; set; } = new List<TransferVerifyInHeader>();

    public virtual ICollection<UomMaster> UomMasterCreatedByUsers { get; set; } = new List<UomMaster>();

    public virtual ICollection<UomMaster> UomMasterUpdatedByUsers { get; set; } = new List<UomMaster>();

    public virtual ICollection<UserDeviceLog> UserDeviceLogs { get; set; } = new List<UserDeviceLog>();

    public virtual ICollection<VoucherHeader> VoucherHeaderCreatedByUsers { get; set; } = new List<VoucherHeader>();

    public virtual ICollection<VoucherHeader> VoucherHeaderUpdatedByUsers { get; set; } = new List<VoucherHeader>();

    public virtual ICollection<WorkflowInstance> WorkflowInstances { get; set; } = new List<WorkflowInstance>();

    public virtual ICollection<WorkflowPending> WorkflowPendingCompletedByUsers { get; set; } = new List<WorkflowPending>();

    public virtual ICollection<WorkflowPending> WorkflowPendingCreatedByUsers { get; set; } = new List<WorkflowPending>();

    public virtual ICollection<WorkflowStatusHistory> WorkflowStatusHistories { get; set; } = new List<WorkflowStatusHistory>();

    public virtual ICollection<WorkflowStep> WorkflowSteps { get; set; } = new List<WorkflowStep>();

    public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
