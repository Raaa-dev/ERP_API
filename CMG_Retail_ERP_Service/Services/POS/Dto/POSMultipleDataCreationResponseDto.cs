namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSMultipleDataCreationResponseDto
{
    public required string[] SuccessData { get; set; } = [];
    public required POSFailedDataDto[] FailedData { get; set; } = [];
    public required string[] ExistedData { get; set; } = [];
}
