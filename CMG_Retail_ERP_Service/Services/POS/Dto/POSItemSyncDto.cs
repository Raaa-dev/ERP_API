namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSItemSyncDto
{
    public required string Barcode { get; set; }
    public required string SkuCode { get; set; }
    public required string BarcodeType { get; set; }
    public required string NameEn { get; set; }
    public string? NameKh { get; set; }
    public required string Division { get; set; }
    public required string Department { get; set; }
    public required string Category { get; set; }
    public required string SubCategory { get; set; }
    public required string Brand { get; set; }
    public required string Segment { get; set; }
    public string? PromotionGroup { get; set; }
    public decimal Price { get; set; }
    public string? TaxCode { get; set; }
    public decimal TaxRate { get; set; }
    public required string UOM { get; set; }
    public required string Status { get; set; }
    public required string ItemType { get; set; }
    public required string MerchandiseType { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public Guid? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public int SelfLife { get; set; }
    public string? ItemSize { get; set; }
    public bool BatchControlItem { get; set; }
    public bool IsPosControlBatch { get; set; }
    public ErpItemComponentDto[] Components { get; set; } = [];
}
public class ErpItemComponentDto
{
    public required string SkuCode { get; set; }
    public decimal RequiredQty { get; set; }
    public string? Uom { get; set; }
}
