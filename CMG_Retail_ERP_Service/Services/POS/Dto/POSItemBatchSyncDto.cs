namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSItemBatchSyncDto
{
    public required string SkuCode { get; set; }
    public string? BatchNumber { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public decimal StockQty { get; set; }
}
