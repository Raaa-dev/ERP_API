namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSMultipleDataRequestDto<T>
{
    public required T[] Data { get; set; } = [];
}
