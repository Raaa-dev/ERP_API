using CMG_Retail_ERP_Service.Configurations;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Json;

public static class BaseResponseHelper
{
    private static HttpClient? _httpClient;
    private static string? _errorLogEndpoint;
    private static IHttpContextAccessor? _httpContextAccessor;

    public static void Configure(HttpClient httpClient, string errorLogEndpoint, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _errorLogEndpoint = errorLogEndpoint;
        _httpContextAccessor = httpContextAccessor;
    }

    public static async Task<BaseResponse<T>> FailWithLogAsync<T>(
        int statusCode,
        string message,
        [System.Runtime.CompilerServices.CallerMemberName] string method = ""
    )
    {
        if (_httpClient != null && !string.IsNullOrEmpty(_errorLogEndpoint))
        {
            var httpMethod = _httpContextAccessor?.HttpContext?.Request?.Method ?? "UNKNOWN";
            var path = _httpContextAccessor?.HttpContext?.Request?.Path.Value ?? "N/A";

            if(statusCode != 400)
            {
                var errorLogDto = new ErrorLogDto
                {
                    Source = httpMethod,   // 👈 dynamic GET/POST/PUT
                    Message = message,
                    StackTrace = Environment.StackTrace,
                    Method = method,
                    CorrelationId = Guid.NewGuid().ToString(),
                    Timestamp = DateTime.UtcNow
                };

                // optional: include URL path
                errorLogDto.Message += $" | Path: {path}";

                try
                {
                    await _httpClient.PostAsJsonAsync(_errorLogEndpoint, errorLogDto);
                }
                catch
                {
                    // swallow
                }
            }
            
        }

        return BaseResponse<T>.Fail(statusCode, message);
    }
}
