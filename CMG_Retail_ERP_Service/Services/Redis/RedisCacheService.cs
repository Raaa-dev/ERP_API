using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.AuditLog.Dto;
using CMG_Retail_ERP_Service.Services.Jobs;
using StackExchange.Redis;

namespace CMG_Retail_ERP_Service.Services.Redis
{
    public class RedisCacheService : IRedisCacheService
    {
        private readonly IDatabase _db;
        private readonly IConnectionMultiplexer _connection;

        public RedisCacheService(IConnectionMultiplexer redis)
        {
            _connection = redis;
            _db = redis.GetDatabase();
        }

        // ============================================================
        //   BASIC STRING OPERATIONS
        // ============================================================

        public async Task<string> GetValueAsync(string key)
        {
            return await _db.StringGetAsync(key);
        }

        public async Task SetStringAsync(string key, string value, TimeSpan? expiry = null)
        {
            await _db.StringSetAsync(key, value, expiry);
        }

        // YOUR ORIGINAL METHOD — KEEP IT
        public async Task<bool> RemoveKeyAsync(string key)
        {
            return await _db.KeyDeleteAsync(key);
        }

        // NEW METHOD — ALSO KEEP IT (used by new security features)
        public async Task<bool> DeleteKeyAsync(string key)
        {
            return await _db.KeyDeleteAsync(key);
        }

        public async Task SetExpireAsync(string key, TimeSpan expire)
        {
            await _db.KeyExpireAsync(key, expire);
        }

        public async Task<long> IncrementAsync(string key)
        {
            return await _db.StringIncrementAsync(key);
        }

        // ============================================================
        //   OBJECT OPERATIONS
        // ============================================================

        public async Task SetObjectAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            if (value == null) return;

            var jsonString = JsonSerializer.Serialize(value);
            await _db.StringSetAsync(key, jsonString, expiry);
        }

        public async Task<T> GetObjectAsync<T>(string key)
        {
            var jsonString = await _db.StringGetAsync(key);
            if (jsonString.IsNullOrEmpty) return default;

            return JsonSerializer.Deserialize<T>(jsonString!);
        }

        // ============================================================
        //   DELETE BY PREFIX (SCAN)
        // ============================================================

        public async Task DeleteByPrefixAsync(string pattern)
        {
            var endpoints = _connection.GetEndPoints();
            var server = _connection.GetServer(endpoints.First());

            var keys = server.Keys(pattern: pattern + "*").ToArray();
            if (keys.Length > 0)
                await _db.KeyDeleteAsync(keys);
        }

        // ============================================================
        //   QUEUE SUPPORT (LIST OPERATIONS)
        // ============================================================

        public async Task ListLeftPushAsync(string key, string value)
        {
            await _db.ListLeftPushAsync(key, value);
        }

        public async Task<string> ListRightPopAsync(string key)
        {
            var result = await _db.ListRightPopAsync(key);
            return result.IsNullOrEmpty ? null : result.ToString();
        }

        public async Task<string> GetStringAsync(string key)
        {
            return await _db.StringGetAsync(key);
        }



      
        public async Task<ItemSupplierMap> CreateQueueCostChangeAsync(ItemSupplierMap dto)
        {
            var envelope = new SyncCostChangeJob
            {
                Job = dto,
                Attempts = 0,
                CreatedAt = DateTime.UtcNow
            };

            string payload = JsonSerializer.Serialize(envelope);

            // Push to left (so worker can pop from right -> FIFO)
            await _db.ListLeftPushAsync("sync_cost_change_queue", payload);

            return dto;
        }


    }
}
