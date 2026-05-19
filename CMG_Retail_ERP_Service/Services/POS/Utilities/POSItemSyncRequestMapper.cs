using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Services.POS.Dto;

namespace CMG_Retail_ERP_Service.Services.POS.Utilities;

public class POSItemSyncRequestMapper : POSSyncMapper<ItemMasterReadDto, POSItemSyncDto>
{
    public override POSItemSyncDto MapSetup(ItemMasterReadDto input) => new()
    {
        Barcode = input.ItemBarcodePrimary!.Barcode,
        BarcodeType = input.ItemBarcodePrimary.BarcodeType,
        BatchControlItem = input.BatchControlItem == "BATCH_CONTROL",
        Brand = input.Brand.BrandCode,
        Category = input.ItemCategory.CategoryCode,
        Components = input.ItemComponentMapItems?.Select(c => new ErpItemComponentDto
        {
            RequiredQty = c.RequiredQty,
            SkuCode = c.ComponentItem.ItemCode,
            Uom = c.ComponentItem.Uom.UomDescription
        }).ToArray() ?? [],
        CreatedBy = Guid.NewGuid(),
        CreatedOn = input.CreatedAt ?? DateTime.Now,
        Department = input.ItemDepartment.DepartmentCode,
        Division = input.ItemDivision.DivisionCode,
        IsPosControlBatch = input.IsPosControlBatch,
        ItemSize = input.ItemSize,
        ItemType = input.ItemType,
        MerchandiseType = input.MerchandiseType,
        NameEn = input.ItemDescriptionEn,
        NameKh = input.ItemDescriptionKh,
        Price = input.OutletPrice!.SellPrice,
        PromotionGroup = input.PromotionGroup?.PromotionGroupId,
        Segment = input.ItemSegment.SegmentCode,
        SelfLife = input.BatchRetentionDays ?? 0,
        SkuCode = input.ItemCode,
        Status = input.Status!,
        SubCategory = input.ItemSubCategory.SubCategoryCode,
        TaxCode = input.OutletPrice.TaxRate.TaxCode,
        TaxRate = input.OutletPrice.TaxRate.TaxRatePercentage,
        UOM = input.Uom.UomDescription,
    };
}
