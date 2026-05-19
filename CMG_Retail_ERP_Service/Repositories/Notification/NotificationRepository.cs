using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

using Google.Apis.Auth.OAuth2;
using CMG_Retail_ERP_Service.Enums;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;

using CMG_Retail_ERP_Service.Repositories.Notification.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography; // For cache key hashing
using System.Text; // For cache key hashing
using System.Text.Json; // For serialization
using CMG_Retail_ERP_Service.Services.Redis; // Assuming IRedisCacheService is here


namespace CMG_Retail_ERP_Service.Repositories.Notification
{

    public class NotificationRepository : INotificationRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        public NotificationRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, NotificationFilterDto filter)
        {
            // Combine all relevant parameters into a single string
            var input = $"notifications:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "notifications:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<NotificationReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, NotificationFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key
            string cacheKey = CreateCacheKey(search, pageFilter, filter);
            //System.Diagnostics.Debug.WriteLine($"[DEBUG] Cache Key Generated: {cacheKey}");

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<NotificationReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with your original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.Notifications
                    .Include(x => x.ActorUser)
                    .AsQueryable();

                // --- Start Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.Title).ToLower().Contains(val) || (x.Body).ToLower().Contains(val));
                }

                if (filter.Type != null)
                {
                    queryable = queryable.Where(x => x.NotificationType == filter.Type);
                }

                if (filter.SubType != null)
                {
                    queryable = queryable.Where(x => x.NotificationSubType == filter.SubType);
                }

                if (filter.UserId != null)
                {
                   
                   queryable = queryable.Where(x => x.UserId == filter.UserId);
                    
                }

                if (filter.ActorUserId != null)
                {

                    queryable = queryable.Where(x => x.ActorUserId == filter.ActorUserId);

                }

                if (filter.IsRead != null)
                {

                    queryable = queryable.Where(x => x.IsRead == filter.IsRead);

                }

                if (filter.IsCleared != null)
                {
                    queryable = queryable.Where(x => x.IsCleared == filter.IsCleared);

                }



                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();

                var result = _mapper.Map<List<NotificationReadDto>>(resultList);

                // --- End Original Filtering Logic ---

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<NotificationReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

                // 5. 🆕 CACHE WRITE: Store the final, complete PagedResponse object in Redis
                // Cache expiration set to 5 minutes.
                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                // Re-throw the exception after potential logging
                throw new Exception(ex.Message);
            }

        }

        public async Task<bool> PushAsync(NotificationWriteDto model)
        {
            try
            {
                // 1. Get active tokens with UserId (Keeping this to fetch user IDs, even if we don't send FCM)
                // If the 't.FcmToken' property is only used for FCM, you might simplify this query
                // to only fetch UserId, or even pass in the target user IDs separately if 'activeTokens'
                // is not the full set of users who should receive the database notification.
                var activeUserId = _context.UserMasters
                    .Where(t => t.IsActive == true )
                    .Select(t => t.Id)
                    .ToList();

                if (!activeUserId.Any())
                    // Consider if this should throw an exception if you only want to save to the DB.
                    // If the goal is just saving, maybe just return true or log a message.
                    throw new Exception("No active device tokens found!");

                // 2. Create a notification per user/token
                var notificationEntities = new List<Models.Notification>();
                foreach (var id in activeUserId) // 'token' here represents a user's device/user info
                {
                    notificationEntities.Add(new Models.Notification
                    {
                        ReferenceId = model.ReferenceId,
                        Title = model.Title,
                        Body = model.Body,
                        IsRead = false,
                        NotificationType = model.NotificationType,
                        NotificationSubType = model.NotificationSubType,
                        NotificationApp = model.NotificationApp,
                        UserId = id,
                    });
                }

                _context.Notifications.AddRange(notificationEntities);
                await _context.SaveChangesAsync();

                // 3. The Firebase/FCM sending logic is REMOVED.
                // The PushAsync now only handles saving the notification to the database.

                return true;
            }
            catch (Exception ex)
            {
                // You might want to log the exception instead of re-throwing a generic one,
                // depending on your error handling strategy.
                throw new Exception($"Failed to save notification: {ex.Message}", ex);
            }
        }



        // Helper method to split tokens into batches of N
        private List<List<string>> SplitTokens(List<string> tokens, int batchSize)
        {
            var result = new List<List<string>>();
            for (int i = 0; i < tokens.Count; i += batchSize)
            {
                result.Add(tokens.GetRange(i, Math.Min(batchSize, tokens.Count - i)));
            }
            return result;
        }

        public async Task<NotificationReadDto> ReadAsync(int id)
        {
            var payload = await _context.Notifications
                .Include(x => x.ActorUser)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (payload == null)
                throw new NotFoundException($"Notification with ID {id} not found");


            // Mark as read (idempotent)
            if (!payload.IsRead)
            {
                var dt = DateTime.UtcNow.AddHours(7);

                payload.IsRead = true;
                payload.ReadOn = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);
                await _context.SaveChangesAsync();

                // Clear notification cache
                await _cacheService.DeleteByPrefixAsync("notifications:list:");
            }

            return _mapper.Map<NotificationReadDto>(payload);
        }

        public async Task<NotificationReadDto> ClearAsync(int id)
        {
            var payload = await _context.Notifications
                .Include(x => x.ActorUser)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (payload == null)
                throw new NotFoundException($"Notification with ID {id} not found");

            // Mark as read (idempotent)
            if (!payload.IsCleared)
            {
                var dt = DateTime.UtcNow.AddHours(7);

                payload.IsCleared = true;
                payload.ClearOn = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);
                await _context.SaveChangesAsync();

                // Clear notification cache
                await _cacheService.DeleteByPrefixAsync("notifications:list:");
            }

            return _mapper.Map<NotificationReadDto>(payload);
        }


    }
}
