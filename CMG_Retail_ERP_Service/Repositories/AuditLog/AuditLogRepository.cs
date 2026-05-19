
using System.Text;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
//using System.Text.Json; // 👈 Needed for JsonSerializer
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing

using CMG_Retail_ERP_Service.Repositories.AuditLog.Dto;
using Newtonsoft.Json;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Services.Redis;



namespace CMG_Retail_ERP_Service.Repositories.AuditLog
{
    public class AuditLogRepository : BaseRepository, IAuditLogRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public AuditLogRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, AuditLogFilterDto filter)
        {
            var filterJson = System.Text.Json.JsonSerializer.Serialize(filter);

            var input =
                $"audit_logs:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{filterJson}";

            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "audit_logs:list:" + Convert.ToHexString(hashBytes);
            }
        }



        public async Task<PagedResponse<IEnumerable<AuditLogGroupedDto>>> GetAllAsync(
      string? search,
      PaginationFilter pageFilter,
      AuditLogFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 1️⃣ Check cache first
                var cachedResponse = await _cacheService
                    .GetObjectAsync<PagedResponse<IEnumerable<AuditLogGroupedDto>>>(cacheKey);

                if (cachedResponse != null)
                    return cachedResponse;

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

                var baseQuery = _context.AuditLogs.AsQueryable();

                // 2️⃣ Filtering (same as before)
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    baseQuery = baseQuery.Where(x =>
                        x.TableName.ToLower().Contains(val) ||
                        (x.OldValues != null && x.OldValues.ToLower().Contains(val)) ||
                        (x.NewValues != null && x.NewValues.ToLower().Contains(val))
                    );
                }

                if (filter.ActionType != null)
                    baseQuery = baseQuery.Where(x => x.Action == filter.ActionType);

                if (filter.UserId != null)
                    baseQuery = baseQuery.Where(x => x.UserId == filter.UserId);

                // ⭐⭐⭐ SUPER-OPTIMIZATION ⭐⭐⭐
                // STEP 1: Get distinct GroupIds for this page
                var groupedIdsQuery = baseQuery
                    .OrderByDescending(x => x.Id)
                    .Select(x => x.GroupId)
                    .Distinct();

                int totalGroups = await groupedIdsQuery.CountAsync();

                var pageGroupIds = await groupedIdsQuery
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .ToListAsync();

                if (pageGroupIds.Count == 0)
                {
                    return new PagedResponse<IEnumerable<AuditLogGroupedDto>>(Enumerable.Empty<AuditLogGroupedDto>(), pageFilter.PageNo, pageFilter.PageSize);
                }

                // STEP 2: Load only logs belonging to these group IDs
                var logs = await _context.AuditLogs
                    .Include(x => x.User)
                    .Where(x => pageGroupIds.Contains(x.GroupId))
                    .OrderByDescending(x => x.Id)
                    .AsSplitQuery()
                    .ToListAsync();

                // STEP 3: Build grouped response
                var grouped = logs
                    .GroupBy(x => x.GroupId)
                    .Select(g => new AuditLogGroupedDto
                    {
                        GroupId = g.Key.ToString(),
                        AffectedTables = g.Select(x => x.TableName).Distinct().ToList(),
                        Actions = g.Select(x => x.Action).Distinct().ToList(),
                        Timestamp = g.Max(x => x.Timestamp),
                        User = g.First().User != null ? _mapper.Map<UserReadDto>(g.First().User) : null,
                        OldValues = g
                            .Where(x => x.OldValues != null)
                            .Select(x =>
                                JsonConvert.DeserializeObject<Dictionary<string, object>>(x.OldValues!)
                            ).ToList(),
                        NewValues = g
                            .Where(x => x.NewValues != null)
                            .Select(x =>
                                JsonConvert.DeserializeObject<Dictionary<string, object>>(x.NewValues!)
                            ).ToList()
                    })
                    .OrderByDescending(x => x.Timestamp)
                    .ToList();

                // STEP 4: Build paged response
                var pagedResponse = PaginationHelper.CreatePagedResponse(
                    grouped,
                    pageFilter,
                    totalGroups,
                    _uriRepository,
                    route ?? ""
                );

                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving grouped audit logs: " + ex.Message, ex);
            }
        }


        public async Task<AuditLogReadDto> GetByIdAsync(int id)
        {

            var entity = await _context.AuditLogs
                .Include(x => x.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Audit Log with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var readDto = _mapper.Map<AuditLogReadDto>(entity);



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }


        


    }
}

