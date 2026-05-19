namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSFilterResponseDto<T>
{
    public int Total { get; set; }
    public int FilteredTotal { get; set; }
    public T[] Data { get; set; } = [];
}
