using CMG_Retail_ERP_Service.Services.Jobs;
using StackExchange.Redis;
using System.Text.Json;

public interface IEmailQueueService
{
    Task EnqueueAsync(RedisEmailJob job);
    Task<RedisEmailJob?> DequeueAsync();
}

public class EmailQueueService : IEmailQueueService
{
    private readonly IDatabase _redis;
    private const string QueueKey = "email_queue";

    public EmailQueueService(IConnectionMultiplexer redis)
    {
        _redis = redis.GetDatabase();
    }

    public async Task EnqueueAsync(RedisEmailJob job)
    {
        var json = JsonSerializer.Serialize(job);
        await _redis.ListLeftPushAsync(QueueKey, json);
    }

    public async Task<RedisEmailJob?> DequeueAsync()
    {
        var result = await _redis.ListRightPopAsync(QueueKey);
        if (result.IsNullOrEmpty) return null;

        return JsonSerializer.Deserialize<RedisEmailJob>(result!);
    }
}
