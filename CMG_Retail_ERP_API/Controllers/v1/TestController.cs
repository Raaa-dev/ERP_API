using CMG_Retail_ERP_API.Hubs;
using CMG_Retail_ERP_Service.Services.Jobs;
using CMG_Retail_ERP_Service.Services.UserTelegram;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

[Route("api/[controller]")]
[ApiController]
[Tags("30.7 Other - Test")]
public class TestController : ControllerBase
{
    private readonly IHubContext<NotificationsHub> _hubContext;
    private readonly IEmailQueueService _emailQueue;
    private readonly ITelegramQueueService<RedisTelegramJob> _telegramQueue;
    private readonly IWebHostEnvironment _env;

    public TestController(
        IHubContext<NotificationsHub> hubContext,
        IEmailQueueService emailQueue,
        ITelegramQueueService<RedisTelegramJob> telegramQueue, // <- Use generic here
        IWebHostEnvironment env)
    {
        _hubContext = hubContext;
        _emailQueue = emailQueue;
        _telegramQueue = telegramQueue;
        _env = env;
    }

    // SignalR Test
    [HttpPost("Broadcast")]
    public async Task<IActionResult> BroadcastMessage([FromBody] TestMessageDto message)
    {
        await _hubContext.Clients.All.SendAsync("ReceiveNotification", message.User, message.Text);
        return Ok($"Message '{message.Text}' broadcast successful.");
    }

    // Email Test
    [HttpGet("Send-Email-Test")]
    public async Task<IActionResult> SendEmailTest()
    {
        var emailFolder = Path.Combine(_env.ContentRootPath, "Uploads", "Files", "Email");
        string fileName = "Email_20251128174912507.pdf";
        var pdfPath = Path.Combine(emailFolder, fileName);

        if (!System.IO.File.Exists(pdfPath))
            return BadRequest("PDF not found: " + pdfPath);

        var pdfBytes = await System.IO.File.ReadAllBytesAsync(pdfPath);

        await _emailQueue.EnqueueAsync(new RedisEmailJob
        {
            To = "chandara.tum@chipmong.com",
            Subject = $"PO Released - 000001",
            BodyHtml = "<h1>PO Released</h1><p>Please check attached PDF.</p>",
            Attachments = new List<EmailAttachment>
            {
                new EmailAttachment
                {
                    FileName = $"PO_000001.pdf",
                    FileBytes = pdfBytes
                }
            }
        });

        return Ok("Email enqueued!");
    }

    // Telegram message test (enqueue)
    [HttpPost("Send-Telegram-Message")]
    public async Task<IActionResult> SendTelegramMessage([FromBody] SendTelegramDto dto)
    {
        await _telegramQueue.EnqueueAsync(new RedisTelegramJob
        {
            PhoneNumber = dto.PhoneNumber,
            Message = dto.Message
        });

        return Ok(new { status = "Telegram message enqueued" });
    }

    // Telegram PDF test (enqueue)
    [HttpPost("Send-Telegram-PDF")]
    public async Task<IActionResult> SendTelegramPdf([FromBody] SendTelegramPdfDto dto)
    {
        var pdfPath = Path.Combine(_env.ContentRootPath, dto.FilePath);

        if (!System.IO.File.Exists(pdfPath))
            return BadRequest("PDF not found: " + pdfPath);

        await _telegramQueue.EnqueueAsync(new RedisTelegramJob
        {
            PhoneNumber = dto.PhoneNumber,
            PdfPath = pdfPath,
            Caption = dto.Caption
        });

        return Ok(new { status = "Telegram PDF enqueued" });
    }
}

// DTOs
public class TestMessageDto
{
    public string User { get; set; } = "System";
    public string Text { get; set; } = "Default Test Message";
}

public class SendTelegramDto
{
    public string PhoneNumber { get; set; }
    public string Message { get; set; }
}

public class SendTelegramPdfDto
{
    public string PhoneNumber { get; set; }
    public string FilePath { get; set; } = ""; // relative path from ContentRoot
    public string Caption { get; set; } = "";
}
