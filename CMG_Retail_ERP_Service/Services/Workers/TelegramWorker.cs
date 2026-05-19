using System.Threading;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Services.Jobs;
using CMG_Retail_ERP_Service.Services.UserTelegram;
using CMG_Retail_ERP_Service.Services.Workers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public class TelegramWorker : BackgroundService
{
    private readonly ITelegramQueueService<RedisTelegramJob> _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TelegramWorker> _logger;
    private readonly WorkerSettings _settings;

    public TelegramWorker(
        ITelegramQueueService<RedisTelegramJob> queue,
        IServiceScopeFactory scopeFactory,
        ILogger<TelegramWorker> logger,
        IOptions<WorkerSettings> settings)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Telegram worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var job = await _queue.DequeueAsync();

                if (job == null)
                {
                    await Task.Delay(TimeSpan.FromSeconds(_settings.UserTelegramDelaySeconds), stoppingToken);
                    continue;
                }

                using var scope = _scopeFactory.CreateScope();
                var telegramService = scope.ServiceProvider.GetRequiredService<UserTelegramService>();

                try
                {
                    if (!string.IsNullOrEmpty(job.PdfPath))
                    {
                        await telegramService.SendPdfAsync(job.PhoneNumber, job.PdfPath, job.Caption);
                        _logger.LogInformation($"Telegram PDF sent to: {job.PhoneNumber}");
                    }
                    else
                    {
                        await telegramService.SendMessageAsync(job.PhoneNumber, job.Message);
                        _logger.LogInformation($"Telegram message sent to: {job.PhoneNumber}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Telegram send failed for {job.PhoneNumber}");

                    if (job.RetryCount < 3)
                    {
                        job.RetryCount++;
                        await _queue.EnqueueAsync(job);
                        _logger.LogWarning($"Retrying Telegram job ({job.RetryCount}/3)");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Telegram worker error");
            }
        }
    }
}
