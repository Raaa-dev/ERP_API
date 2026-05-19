namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSFailedDataDto
{
    public required string Key { get; set; }
    public Exception? Details { get; set; }
}
