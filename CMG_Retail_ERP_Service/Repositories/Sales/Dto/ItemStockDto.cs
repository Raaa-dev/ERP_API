namespace CMG_Retail_ERP_Service.Repositories.Sales.Dto;

public class ItemStockDto
{
    public decimal Qty { get; set; }
    public string? BatchNumber { get; set; }
    public DateOnly? ExpireDate { get; set; }
}
