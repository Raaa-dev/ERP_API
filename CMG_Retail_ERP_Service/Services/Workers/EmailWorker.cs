using CMG_Retail_ERP_Service.Services.Email;
using CMG_Retail_ERP_Service.Services.Jobs;
using CMG_Retail_ERP_Service.Services.Workers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public class EmailWorker : BackgroundService
{
    private readonly IEmailQueueService _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailWorker> _logger;
    private readonly WorkerSettings _settings;

    public EmailWorker(
        IEmailQueueService queue,
        IServiceScopeFactory scopeFactory,
        ILogger<EmailWorker> logger,
        IOptions<WorkerSettings> settings)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
        _settings = settings.Value;

    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Email worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var job = await _queue.DequeueAsync();

                if (job == null)
                {
                    await Task.Delay(TimeSpan.FromSeconds(_settings.EmailLogDelaySeconds), stoppingToken);
                    continue;
                }

                using var scope = _scopeFactory.CreateScope();
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                try
                {
                    // 🔥 FIX — PASS ATTACHMENTS
                    await emailService.SendEmailAsync(
                        job.To,
                        job.Subject,
                        job.BodyHtml,
                        job.Attachments
                    );

                    _logger.LogInformation($"Email sent to: {job.To}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Email failed for {job.To}");

                    if (job.RetryCount < 3)
                    {
                        job.RetryCount++;
                        await _queue.EnqueueAsync(job);
                        _logger.LogWarning($"Retrying email ({job.RetryCount}/3)");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Worker error");
            }
        }
    }
}
