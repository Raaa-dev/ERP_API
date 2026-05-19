namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSITemBatchesFilterRequestDto : POSFilterRequestDto
{
    public string? SkuCode { get; set; }
    public int IsExpired { get; set; } = -1;
    public int OutOfStock { get; set; } = -1;
}
