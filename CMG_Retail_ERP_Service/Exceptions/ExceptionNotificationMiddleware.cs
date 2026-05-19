using CMG_Retail_ERP_Service.Exceptions.Telegram;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

public class ExceptionNotificationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionNotificationMiddleware> _logger;
    private readonly IErrorNotifier _notifier;

    public ExceptionNotificationMiddleware(RequestDelegate next,
                                           ILogger<ExceptionNotificationMiddleware> logger,
                                           IErrorNotifier notifier)
    {
        _next = next;
        _logger = logger;
        _notifier = notifier;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception on {Path}", context.Request.Path);

            var info = new ErrorInfo
            {
                Message = ex.Message,
                StackTrace = ex.ToString(),
                Path = context.Request.Path,
                Method = context.Request.Method,
                CorrelationId = context.TraceIdentifier,
                Timestamp = DateTime.UtcNow
            };

            try
            {
                await _notifier.NotifyAsync(info);
            }
            catch (Exception notifyEx)
            {
                _logger.LogWarning(notifyEx, "Telegram notification failed");
            }

            throw; // rethrow to preserve original behavior
        }
    }
}
