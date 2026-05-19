namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSMultipleDataUpdateResponseDto
{
    public required string[] SuccessData { get; set; } = [];
    public required string[] NotFoundData { get; set; } = [];
    public required POSFailedDataDto[] FailedData { get; set; } = [];
}
