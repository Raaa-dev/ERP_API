namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSFilterRequestDto
{
    public string? Search { get; set; }
    public int Page { get; set; }
    public int Take { get; set; }
    public string? SortBy { get; set; }
    public bool SortDesc { get; set; }
}
