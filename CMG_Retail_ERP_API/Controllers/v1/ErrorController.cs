using CMG_Retail_ERP_Service.Configurations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]

[Tags("30.5 Other - Telegram")]

public class ErrorController : ControllerBase
{
    private readonly ILogger<ErrorController> _logger;
    private readonly ITelegramService _telegramService;


    public ErrorController(ILogger<ErrorController> logger, ITelegramService telegramService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _telegramService = telegramService ?? throw new ArgumentNullException(nameof(telegramService));
    }

    [HttpPost("log")]
    public async Task<IActionResult> LogError([FromBody] ErrorLogDto error)
    {
        if (error == null)
        {
            _logger.LogWarning("Received null error log");
            return BadRequest(new { success = false, message = "Error log cannot be null." });
        }

        // Log locally
        _logger.LogError("Error logged from {Source}: {Message}\n{StackTrace}",
            error.Source, error.Message, error.StackTrace);

        try
        {
            var message = $"🚨 *Error Alert*\n" +
                    $"*Message*: {error.Message}\n" +
                    //$"*Path*: {error.Path}\n" +
                    $"*Method*: {error.Method}\n" +
                    $"*TraceId*: {error.CorrelationId}\n" +
                    $"*Time*: {error.Timestamp:O}";

            // Send to Telegram (best effort, won't fail API)
            await _telegramService.SendMessageAsync($"[{error.Source}] {message}");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send Telegram message");
        }

        return Ok(new { success = true });
    }
}
