namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSApiGroup
{
    public required string Name { get; set; }
    public required string Url { get; set; }
    public required string[] Tenants { get; set; }
}
