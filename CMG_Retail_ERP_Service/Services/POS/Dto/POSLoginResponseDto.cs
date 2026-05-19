namespace CMG_Retail_ERP_Service.Services.POS.Dto;

public class POSLoginResponseDto
{
    public required string Token { get; set; }
    public required string RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
}
