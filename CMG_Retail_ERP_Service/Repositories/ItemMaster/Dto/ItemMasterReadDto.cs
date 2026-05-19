using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemCategory.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSegment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSubCategory.Dto;
using CMG_Retail_ERP_Service.Repositories.PromotionGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.UOM.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemMasterReadDto
    {
        public int Id { get; set; }

        public string ItemCode { get; set; } = null!;

        public string ItemDescriptionEn { get; set; } = null!;

        public string ItemDescriptionKh { get; set; } = null!;

        public int ItemDepartmentId { get; set; }

        public int ItemDivisionId { get; set; }

        public int ItemSubCategoryId { get; set; }

        public int ItemSegmentId { get; set; }

        public int? BrandId { get; set; }

        public int UomId { get; set; }

        public int? PromotionGroupId { get; set; }

        public decimal QtyPerCase { get; set; }

        public decimal? OrderUnit { get; set; }

        /// <summary>
        /// •	Yes: select this option when the item is required POS system to capture and control the batch information.
        /// </summary>
        public bool IsPosControlBatch { get; set; }

        public short? BatchRetentionDays { get; set; }

        public bool IsReturnable { get; set; }

        public bool IsActive { get; set; }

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


        public string? Status { get; set; }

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

        public decimal? QtyOnHand { get; set; }


        public DivisionShortReadDto ItemDivision { get; set; }

        public DepartmentShortReadDto ItemDepartment { get; set; }

        public CategoryShortReadDto ItemCategory { get; set; }

        public SubCategoryShortReadDto ItemSubCategory { get; set; }

        public SegmentShortReadDto ItemSegment { get; set; }

        public BrandReadDto Brand { get; set; }


        public UOMReadDto Uom { get; set; }

        public PromotionGroupReadDto? PromotionGroup { get; set; }

        public ItemImageReadDto? ItemImagePrimary { get; set; }

        public ItemBarcodeMapReadDto? ItemBarcodePrimary { get; set; }

        public ItemSupplierMapReadDto? ItemSupplierPrimary { get; set; }

        public ItemSellingPriceMapReadDto? OutletPrice { get; set; }
        public ItemSellingPriceMapReadDto? WholesalePrice { get; set; }
        public ItemSellingPriceMapReadDto? DeliveryMartPrice { get; set; }

        public List<ItemBarcodeMapReadDto>? ItemBarcodeMaps { get; set; }

        public List<ItemSupplierMapReadDto>? ItemSupplierMaps { get; set; }

        public List<ItemComponentReadDto>? ItemComponentMapItems { get; set; }

        public List<ItemMasterStoreMapReadDto>? ItemStoreMaps { get; set; }
        public List<ItemMasterStoreMapReadDto>? StoreGroupMaps { get; set; }

        public List<InventoryBatchReadDto>? InventoryBatches { get; set; }


    }

    public class ItemMasterStoreMapReadDto
    {
        public int Id { get; set; }

        public int ItemId { get; set; }

        public int StoreId { get; set; }

        public bool IsActive { get; set; }

        public int StoreGroupId { get; set; }

        public int? ItemSupplierPrimaryId { get; set; }

        public int? ItemSellingPricePrimaryId { get; set; }

        public int? ItemSellingWholesalePrimaryId { get; set; }

        public int? ItemSellingDeliveryMartPrimaryId { get; set; }


        public ItemSupplierPrimaryReadDto ItemSupplierPrimary { get; set; }

        public ItemSellingPricePrimaryReadDto ItemSellingPricePrimary { get; set; }

        public ItemSellingPricePrimaryReadDto ItemSellingWholesalePrimary { get; set; }
        public ItemSellingPricePrimaryReadDto ItemSellingDeliveryMartPrimary { get; set; }

        public StoreReadDto Store { get; set; }

        public StoreGroupReadDto StoreGroup { get; set; }
    }

    public class ItemSupplierPrimaryReadDto
    {
        public int Id { get; set; }


        public decimal UnitCostExclTax { get; set; }


        /// <summary>
        /// Auto populate from supplier
        /// </summary>
        public int? PurchaseTaxId { get; set; }

        /// <summary>
        /// Formula:
        /// Unit Cost Incl. Tax = (Unit Cost Excl. Tax + (Unit Cost Excl. Tax * Purchase Tax Rate))
        /// </summary>
        public decimal UnitCostInclTax { get; set; }

        /// <summary>
        /// Auto populate from supplier
        /// </summary>
        public decimal PurchaseTaxRatePercentage { get; set; }

        /// <summary>
        /// Auto generate from unit_cost_incl_tax
        /// </summary>
        public decimal UnitCostExclTax2dp { get; set; }

        /// <summary>
        /// Auto generate from unit_cost_excl_tax
        /// </summary>
        public decimal UnitCostInclTax2dp { get; set; }


    }

    public class ItemSellingPricePrimaryReadDto
    {
        public int Id { get; set; }

        /// <summary>
        /// To select the retail tax rate of the item.
        /// The available options are displayed based on Tax Master (Output Type)
        /// </summary>
        public int TaxRateId { get; set; }

        /// <summary>
        /// To input selling price, include tax, outlet price, wholesale, and delivery mart.
        /// </summary>
        public decimal PriceIncTax { get; set; }

        /// <summary>
        /// Formula: Price Exc. Tax = (Price Inc. Tax – (Price Inc. Tax * Retail Tax Rate))
        /// </summary>
        public decimal PriceExcTax { get; set; }

        /// <summary>
        /// Formula:
        /// Gross Margin = ((Price Inc. Tax – Unit Cost Excl. Tax) / Price Inc. Tax) * 100
        /// </summary>
        public decimal GrossMargin { get; set; }

        /// <summary>
        /// Formula: Net Margin = ((Price Exc. Tax – Unit Cost Excl. Tax) / Price Exc. Tax) * 100
        /// </summary>
        public decimal NetMargin { get; set; }

        public decimal SellPrice { get; set; }

        /// <summary>
        /// OUTLET_PRICE, WHOLESALE_PRICE, DELIVERY_MART_PRICE
        /// </summary>
        public string SellingPriceType { get; set; } = null!;

        /// <summary>
        /// Auto populate from Tax ID
        /// </summary>
        public decimal TaxRatePercentage { get; set; }

        /// <summary>
        /// Auto populate from Primary Supplier Contract tax
        /// </summary>
        public decimal UnitCostExclTax { get; set; }

        /// <summary>
        /// Auto populate from Primary Supplier Contract tax
        /// </summary>
        public int UnitCostExclTaxId { get; set; }

        /// <summary>
        /// Formula:
        /// Gross Margin = ((Price Inc. Tax – Unit Cost Excl. Tax) / Price Inc. Tax) * 100
        /// </summary>
        public decimal GrossMargin2dp { get; set; }

        /// <summary>
        /// Formula: Net Margin = ((Price Exc. Tax – Unit Cost Excl. Tax) / Price Exc. Tax) * 100
        /// </summary>
        public decimal NetMargin2dp { get; set; }

        /// <summary>
        /// Formula: Price Exc. Tax = (Price Inc. Tax – (Price Inc. Tax * Retail Tax Rate))
        /// </summary>
        public decimal PriceExcTax2dp { get; set; }


    }

    public class DivisionShortReadDto
    {
        public int Id { get; set; }

        public string DivisionCode { get; set; } = null!;

        public string DivisionDescription { get; set; } = null!;

    }

    public class DepartmentShortReadDto
    {
        public int Id { get; set; }

        public string DepartmentCode { get; set; } = null!;

        public string DepartmentDescription { get; set; } = null!;

    }


    public class CategoryShortReadDto
    {
        public int Id { get; set; }

        public string CategoryCode { get; set; } = null!;

        public string CategoryDescription { get; set; } = null!;
    }

    public class SubCategoryShortReadDto
    {
        public int Id { get; set; }

        public string SubCategoryCode { get; set; } = null!;

        public string SubCategoryDescription { get; set; } = null!;
    }

    public class SegmentShortReadDto
    {
        public int Id { get; set; }

        public string SegmentCode { get; set; } = null!;

        public string SegmentDescription { get; set; } = null!;

    }


}
