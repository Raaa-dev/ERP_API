namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSItemsFilterRequestDto : POSFilterRequestDto
{
    public string? Status { get; set; }
    public string? Category { get; set; }
    public string? Division { get; set; }
    public string? Department { get; set; }
    public string? Segment { get; set; }
    public string? SubCategory { get; set; }
    public string? Brand { get; set; }
    public string? PromotionGroup { get; set; }
    public string? UOM { get; set; }
    public string? BarcodeType { get; set; }
    public string? ItemType { get; set; }
    public int BatchControlItem { get; set; } = -1;
    public int IsPosControlBatch { get; set; } = -1;
    public int OutOfStock { get; set; } = -1;
}
