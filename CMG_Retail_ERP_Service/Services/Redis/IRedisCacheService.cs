using System;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.AuditLog.Dto;
using CMG_Retail_ERP_Service.Services.Jobs;

namespace CMG_Retail_ERP_Service.Services.Redis
{
    public interface IRedisCacheService
    {
        // ============================================================
        // BASIC STRING OPERATIONS
        // ============================================================

        Task<string> GetValueAsync(string key);


        Task SetStringAsync(string key, string value, TimeSpan? expiry = null);

        // KEEP YOUR ORIGINAL METHOD
        Task<bool> RemoveKeyAsync(string key);

        // NEW — ALSO SUPPORTED BY CLASS
        Task<bool> DeleteKeyAsync(string key);

        Task SetExpireAsync(string key, TimeSpan expire);

        Task<long> IncrementAsync(string key);

        // ============================================================
        // OBJECT OPERATIONS
        // ============================================================

        Task SetObjectAsync<T>(string key, T value, TimeSpan? expiry = null);

        Task<T> GetObjectAsync<T>(string key);

        // ============================================================
        // MASS DELETE (BY PREFIX)
        // ============================================================

        Task DeleteByPrefixAsync(string pattern);

        // ============================================================
        // QUEUE SUPPORT (LIST OPERATIONS)
        // ============================================================

        Task ListLeftPushAsync(string key, string value);

        Task<string> ListRightPopAsync(string key);

        Task<string> GetStringAsync(string key);

       
        Task<ItemSupplierMap> CreateQueueCostChangeAsync(ItemSupplierMap dto);


    }
}
