using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemMaster
{
    public int Id { get; set; }

    public string ItemCode { get; set; } = null!;

    public string ItemDescriptionEn { get; set; } = null!;

    public string ItemDescriptionKh { get; set; } = null!;

    public int ItemSubCategoryId { get; set; }

    public int ItemSegmentId { get; set; }

    public int? BrandId { get; set; }

    public int UomId { get; set; }

    public decimal QtyPerCase { get; set; }

    public decimal? OrderUnit { get; set; }

    /// <summary>
    /// •	Yes: select this option when the item is required POS system to capture and control the batch information.
    /// </summary>
    public bool IsPosControlBatch { get; set; }

    public short? BatchRetentionDays { get; set; }

    public bool IsReturnable { get; set; }

    /// <summary>
    /// INVENTORY,NON_INVENTORY
    /// 
    /// •	Inventory:  select this option if the item required to trace inventory.
    /// •	Non-Inventory: select this option if the item not required to trace inventory.
    /// </summary>
    public string InventoryType { get; set; } = null!;

    /// <summary>
    /// DIRECT_PURCHASE, CONSIGNMENT
    /// </summary>
    public string MerchandiseType { get; set; } = null!;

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
    /// GENERAL, POSTPACK, BOM, BUNDLE
    /// </summary>
    public string ItemType { get; set; } = null!;

    public string? ItemModel { get; set; }

    public string? ItemSize { get; set; }

    public string? ItemColor { get; set; }

    public string? ItemSeasonCode { get; set; }

    public string? ItemStyleCode { get; set; }

    /// <summary>
    /// IN_PROGRESS, ACTIVE, DEACTIVATE, HOLD_ORDER, STOP_SELLING, DISCONTINUE
    /// 
    /// 1. In Progress: The item is not yet completed the setup process. 
    /// 2. Active: The item is available for all transactions and can be sold or used in processes normally. 
    /// 3. Deactivate: The item is temporarily disabled and cannot be used in transactions until reactivated. 
    /// 4. Hold Order: The item can exist in the system, but cannot be included in new orders temporarily. 
    /// 5. Stop Selling: The item is no longer available for sale, but existing stock and historical transactions remain. 
    /// 6. Discontinue: The item is permanently removed from active use and is not available for future transactions.
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// NO_CONTROL, BATCH_CONTROL
    /// •	No Control: select this when the item not required for batch control.
    /// •	Batch Control: select this option when the item requires for batch control by batch ID and expiry date. Once flag as ‘batch and expiry date’, batch information of the item is mandatory for every transaction.
    /// </summary>
    public string BatchControlItem { get; set; } = null!;

    /// <summary>
    /// •	Yes: select this option when the item needs to be included during warehouse auto ordering suggestion.
    /// •	No: select this option when the item does not need to be included during warehouse auto order suggestion. (default “No”)
    /// </summary>
    public bool IsAutoOrderWarehouse { get; set; }

    /// <summary>
    /// •	Yes: select this option when the item needs to be included during store auto ordering suggestion.
    /// •	No: select this option when the item does not need to be included during store auto order suggestion. (default “No”)
    /// </summary>
    public bool IsAutoOrderStore { get; set; }

    public DateOnly? EffectiveStartDate { get; set; }

    public DateOnly? EffectiveEndDate { get; set; }

    /// <summary>
    /// •	Yes: select this option when the item is an online item.
    /// •	No: select this option when the item is not an online item. (default “No”)
    /// </summary>
    public bool IsOnline { get; set; }

    /// <summary>
    /// •	Yes: select this option when the item is defines as delivery mart item. Once flag as Yes, system will download the respective item to registered Delivery Mart platform (e.g., CMMB, Grabmart, ...).
    /// •	No: select this option when the item is not a delivery mart item. Once flag as No, the respective item will not download to registered Delivery Mart platform. (default “No”)
    /// </summary>
    public bool IsDeliveryMart { get; set; }

    public bool IsOrdering { get; set; }

    public bool IsSelling { get; set; }

    /// <summary>
    /// Auto populate from primary item images
    /// </summary>
    public int? ItemImagePrimaryId { get; set; }

    /// <summary>
    /// Auto populate from item barcode map primary
    /// </summary>
    public int? ItemBarcodePrimaryId { get; set; }

    /// <summary>
    /// Auto populate from item supplier map primary
    /// </summary>
    public int? ItemSupplierPrimaryId { get; set; }

    /// <summary>
    /// Auto populate from item selling price map primary
    /// </summary>
    public int? OutletPriceId { get; set; }

    /// <summary>
    /// Auto populate from item selling price map primary
    /// </summary>
    public int? WholesalePriceId { get; set; }

    /// <summary>
    /// Auto populate from item selling price map primary
    /// </summary>
    public int? DeliveryMartPriceId { get; set; }

    public DateOnly? HoldOrderFromDate { get; set; }

    public DateOnly? HoldOrderToDate { get; set; }

    public int? ItemReturnPolicyId { get; set; }

    public int ItemCategoryId { get; set; }

    public int ItemDepartmentId { get; set; }

    public int ItemDivisionId { get; set; }

    public int? PromotionGroupId { get; set; }

    public virtual BrandMaster? Brand { get; set; }

    public virtual ICollection<CostChangeDetail> CostChangeDetails { get; set; } = new List<CostChangeDetail>();

    public virtual ItemSellingPriceMap? DeliveryMartPrice { get; set; }

    public virtual ICollection<DisposalDetail> DisposalDetails { get; set; } = new List<DisposalDetail>();

    public virtual ICollection<GoodReceivingDetail> GoodReceivingDetails { get; set; } = new List<GoodReceivingDetail>();

    public virtual ICollection<GoodsReturnCollectionDetail> GoodsReturnCollectionDetails { get; set; } = new List<GoodsReturnCollectionDetail>();

    public virtual ICollection<GoodsReturnDetail> GoodsReturnDetails { get; set; } = new List<GoodsReturnDetail>();

    public virtual ICollection<ImplodeExplodeDetail> ImplodeExplodeDetails { get; set; } = new List<ImplodeExplodeDetail>();

    public virtual ICollection<ImplodeExplodeHeader> ImplodeExplodeHeaders { get; set; } = new List<ImplodeExplodeHeader>();

    public virtual ICollection<InventoryAdjustmentDetail> InventoryAdjustmentDetails { get; set; } = new List<InventoryAdjustmentDetail>();

    public virtual ICollection<InventoryAvgCost> InventoryAvgCosts { get; set; } = new List<InventoryAvgCost>();

    public virtual ICollection<InventoryBatch> InventoryBatches { get; set; } = new List<InventoryBatch>();

    public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();

    public virtual ICollection<InvoiceMatchingProformaInvoice> InvoiceMatchingProformaInvoices { get; set; } = new List<InvoiceMatchingProformaInvoice>();

    public virtual ICollection<ItemBarcodeMap> ItemBarcodeMaps { get; set; } = new List<ItemBarcodeMap>();

    public virtual ItemBarcodeMap? ItemBarcodePrimary { get; set; }

    public virtual ItemCategory ItemCategory { get; set; } = null!;

    public virtual ICollection<ItemComponentMap> ItemComponentMapComponentItems { get; set; } = new List<ItemComponentMap>();

    public virtual ICollection<ItemComponentMap> ItemComponentMapItems { get; set; } = new List<ItemComponentMap>();

    public virtual ItemDepartment ItemDepartment { get; set; } = null!;

    public virtual ItemDivision ItemDivision { get; set; } = null!;

    public virtual ICollection<ItemGroupDetail> ItemGroupDetails { get; set; } = new List<ItemGroupDetail>();

    public virtual ItemImage? ItemImage { get; set; }

    public virtual ItemImage? ItemImagePrimary { get; set; }

    public virtual ItemReturnPolicy? ItemReturnPolicy { get; set; }

    public virtual ItemSegment ItemSegment { get; set; } = null!;

    public virtual ICollection<ItemSellingPriceMap> ItemSellingPriceMaps { get; set; } = new List<ItemSellingPriceMap>();

    public virtual ICollection<ItemStoreMap> ItemStoreMaps { get; set; } = new List<ItemStoreMap>();

    public virtual ItemSubCategory ItemSubCategory { get; set; } = null!;

    public virtual ICollection<ItemSupplierMap> ItemSupplierMaps { get; set; } = new List<ItemSupplierMap>();

    public virtual ItemSupplierMap? ItemSupplierPrimary { get; set; }

    public virtual ICollection<MembershipTierItemMap> MembershipTierItemMaps { get; set; } = new List<MembershipTierItemMap>();

    public virtual ICollection<MixMatchBillDetail> MixMatchBillDetails { get; set; } = new List<MixMatchBillDetail>();

    public virtual ICollection<MixMatchDetail> MixMatchDetails { get; set; } = new List<MixMatchDetail>();

    public virtual ItemSellingPriceMap? OutletPrice { get; set; }

    public virtual ICollection<PriceChangeDetail> PriceChangeDetails { get; set; } = new List<PriceChangeDetail>();

    public virtual PromotionGroup? PromotionGroup { get; set; }

    public virtual ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; set; } = new List<PurchaseOrderDetail>();

    public virtual ICollection<PurchaseRequestDetail> PurchaseRequestDetails { get; set; } = new List<PurchaseRequestDetail>();

    public virtual ICollection<SalesReceiptDetail> SalesReceiptDetails { get; set; } = new List<SalesReceiptDetail>();

    public virtual ICollection<StockTakeAdjustmentAudit> StockTakeAdjustmentAudits { get; set; } = new List<StockTakeAdjustmentAudit>();

    public virtual ICollection<StockTakeAdjustmentDetail> StockTakeAdjustmentDetails { get; set; } = new List<StockTakeAdjustmentDetail>();

    public virtual ICollection<StockTakePlanDetail> StockTakePlanDetails { get; set; } = new List<StockTakePlanDetail>();

    public virtual ICollection<StockTakeSubmissionDetail> StockTakeSubmissionDetails { get; set; } = new List<StockTakeSubmissionDetail>();

    public virtual ICollection<TransferDetail> TransferDetails { get; set; } = new List<TransferDetail>();

    public virtual ICollection<TransferVarianceDetail> TransferVarianceDetails { get; set; } = new List<TransferVarianceDetail>();

    public virtual ICollection<TransferVerifyInDetail> TransferVerifyInDetails { get; set; } = new List<TransferVerifyInDetail>();

    public virtual UomMaster Uom { get; set; } = null!;

    public virtual ItemSellingPriceMap? WholesalePrice { get; set; }
}
