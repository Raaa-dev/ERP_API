using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemMasterWriteDto
    {

        //[StringLength(8, MinimumLength = 1, ErrorMessage = "Item Code must be 1 or 8 characters.")]
        //[Required(ErrorMessage = "Item Code is required.")]
        //[RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Item Code cannot start or end with a space.")]
        //public string ItemCode { get; set; } = null!;


        [Required(ErrorMessage = "Item Description English is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Item Description English cannot start or end with a space.")]
        [MaxLength(200, ErrorMessage = "Item Description Khmer cannot exceed 200 characters.")]
        public string ItemDescriptionEn { get; set; } = null!;

        [Required(ErrorMessage = "Item Description Khmer is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Item Description Khmer cannot start or end with a space.")]
        [MaxLength(200, ErrorMessage = "Item Description Khmer cannot exceed 200 characters.")]

        public string ItemDescriptionKh { get; set; } = null!;

        //[Range(1, int.MaxValue, ErrorMessage = "Sub Category ID must be positive.")]
        //[Required(ErrorMessage = "Sub Category ID is required.")]
        //public int ItemSubCategoryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Segment ID must be positive.")]
        [Required(ErrorMessage = "Segment ID is required.")]
        public int ItemSegmentId { get; set; }


        public int? BrandId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "UOM ID must be positive.")]
        [Required(ErrorMessage = "UOM ID is required.")]
        public int UomId { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Qty Per Case must be greater than zero.")]
        [Required(ErrorMessage = "Qty Per Case is required.")]
        public decimal QtyPerCase { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Order Unit must be greater than zero.")]
        public decimal? OrderUnit { get; set; }

        /// <summary>
        /// •	Yes: select this option when the item is required POS system to capture and control the batch information.
        /// </summary>
        /// 
        [Required(ErrorMessage = "Pos Control Batch is required.")]
        public bool IsPosControlBatch { get; set; }

        [Range(1, 2000, ErrorMessage = "Batch Retention Days must be greater than zero.")]

        public short? BatchRetentionDays { get; set; }

        public bool? IsReturnable { get; set; } = false;

        [RegularExpression(
             "^(IN_PROGRESS|ACTIVE|DEACTIVATE|HOLD_ORDER|STOP_SELLING|DISCONTINUE)$",
             ErrorMessage = "Item Status must be one of: IN_PROGRESS, ACTIVE, DEACTIVATE, HOLD_ORDER, STOP_SELLING, DISCONTINUE."
         )]
        //[Required(ErrorMessage = "Status is required.")]
        public string? Status { get; set; } = "ACTIVE";
        //public bool? IsActive { get; set; } = true;

        /// <summary>
        /// INVENTORY,NON_INVENTORY
        /// 
        /// •	Inventory:  select this option if the item required to trace inventory.
        /// •	Non-Inventory: select this option if the item not required to trace inventory.
        /// </summary>
        [RegularExpression(
           "^(INVENTORY|NON_INVENTORY)$",
           ErrorMessage = "Inventory Type must be one of: INVENTORY, NON_INVENTORY."
       )]
        [Required(ErrorMessage = "Inventory Type is required.")]
        public string InventoryType { get; set; } = null!;

        /// <summary>
        /// DIRECT_PURCHASE, CONSIGNMENT
        /// </summary>
        [RegularExpression(
           "^(DIRECT_PURCHASE|CONSIGNMENT)$",
           ErrorMessage = "Merchandise Type must be one of: DIRECT_PURCHASE, CONSIGNMENT."
        )]
        [Required(ErrorMessage = "Merchandise Type is required.")]
        public string MerchandiseType { get; set; } = null!;


        /// <summary>
        /// GENERAL, POSTPACK, BOM, BUNDLE
        /// </summary>
        [RegularExpression(
            "^(GENERAL|POSTPACK|BOM|BUNDLE)$",
            ErrorMessage = "Item Type must be one of: GENERAL, POSTPACK, BOM, BUNDLE."
        )]
        [Required(ErrorMessage = "Item Type is required.")]
        public string ItemType { get; set; } = null!;

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Item Model cannot start or end with a space.")]
        public string? ItemModel { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Item Size cannot start or end with a space.")]
        public string? ItemSize { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Item Color cannot start or end with a space.")]
        public string? ItemColor { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Item Season Code cannot start or end with a space.")]
        public string? ItemSeasonCode { get; set; }

        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Item Style Code cannot start or end with a space.")]
        public string? ItemStyleCode { get; set; }

 
        /// <summary>
        /// NO_CONTROL, BATCH_CONTROL
        /// •	No Control: select this when the item not required for batch control.
        /// •	Batch Control: select this option when the item requires for batch control by batch ID and expiry date. Once flag as ‘batch and expiry date’, batch information of the item is mandatory for every transaction.
        /// </summary>
        [RegularExpression(
            "^(NO_CONTROL|BATCH_CONTROL)$",
            ErrorMessage = "Batch Control Item must be one of: NO_CONTROL, BATCH_CONTROL."
        )]
        [Required(ErrorMessage = "Batch Control Item is required.")]
        public string BatchControlItem { get; set; } = null!;

        /// <summary>
        /// •	Yes: select this option when the item needs to be included during warehouse auto ordering suggestion.
        /// •	No: select this option when the item does not need to be included during warehouse auto order suggestion. (default “No”)
        /// </summary>
        public bool IsAutoOrderWarehouse { get; set; } = false;

        /// <summary>
        /// •	Yes: select this option when the item needs to be included during store auto ordering suggestion.
        /// •	No: select this option when the item does not need to be included during store auto order suggestion. (default “No”)
        /// </summary>
        public bool IsAutoOrderStore { get; set; } = false;

        public DateOnly? EffectiveStartDate { get; set; }

        public DateOnly? EffectiveEndDate { get; set; }

        /// <summary>
        /// •	Yes: select this option when the item is an online item.
        /// •	No: select this option when the item is not an online item. (default “No”)
        /// </summary>
        [Required(ErrorMessage = "Is Online is required.")]
        public bool IsOnline { get; set; } = false;

        /// <summary>
        /// •	Yes: select this option when the item is defines as delivery mart item. Once flag as Yes, system will download the respective item to registered Delivery Mart platform (e.g., CMMB, Grabmart, ...).
        /// •	No: select this option when the item is not a delivery mart item. Once flag as No, the respective item will not download to registered Delivery Mart platform. (default “No”)
        /// </summary>
        [Required(ErrorMessage = "Is Delivery Mart is required.")]
        public bool IsDeliveryMart { get; set; } = false;

        public bool? IsOrdering { get; set; } = false;

        public bool? IsSelling { get; set; } = false;

        public int? PromotionGroupId { get; set; }

        public List<ItemBarcodeMapWriteDto>? ItemBarcodes { get; set; }

        public List<ItemSupplierMapWriteDto>? ItemSuppliers { get; set; }

        public List<ItemSellingPriceMapWriteDto>? ItemSellingPrices { get; set; }

        public List<ItemStoreMapWriteDto>? ItemStores { get; set; }

        public List<ItemComponentWriteDto>? ItemComponents { get; set; }

    }
}
