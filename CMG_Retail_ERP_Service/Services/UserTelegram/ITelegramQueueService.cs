using CMG_Retail_ERP_Service.Services.Jobs;
using StackExchange.Redis;
using System.Text.Json;

// Generic queue interface
public interface ITelegramQueueService<TJob>
{
    Task EnqueueAsync(TJob job);
    Task<TJob?> DequeueAsync();
}

// Concrete implementation for RedisTelegramJob
public class TelegramQueueService : ITelegramQueueService<RedisTelegramJob>
{
    private readonly IDatabase _redis;
    private const string QueueKey = "telegram_queue";

    public TelegramQueueService(IConnectionMultiplexer redis)
    {
        _redis = redis.GetDatabase();
    }

    public async Task EnqueueAsync(RedisTelegramJob job)
    {
        var json = JsonSerializer.Serialize(job);
        await _redis.ListLeftPushAsync(QueueKey, json);
    }

    public async Task<RedisTelegramJob?> DequeueAsync()
    {
        var result = await _redis.ListRightPopAsync(QueueKey);
        if (result.IsNullOrEmpty) return null;

        return JsonSerializer.Deserialize<RedisTelegramJob>(result!);
    }
}
