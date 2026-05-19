using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ImportLog.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.UserRole.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;


namespace CMG_Retail_ERP_Service.Repositories.Role
{
    public class ImportLogRepository : BaseRepository, IImportLogRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ISignalRService _signalRService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public ImportLogRepository(RetailErpContext context, IMapper mapper, IConfiguration config, 
            IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, 
            IRedisCacheService cacheService, ISignalRService signalRService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _signalRService = signalRService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, ImportLogFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"import_logs:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "import_logs:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<ImportLogReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ImportLogFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<ImportLogReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.ImportLogs.AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.FileName).ToLower().Contains(val) || (x.Message).ToLower().Contains(val));
                }

                if (filter.ImportType != null)
                {
                    queryable = queryable.Where(x => x.ImportType == filter.ImportType);
                }

                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);

                }


                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<ImportLogReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<ImportLogReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

                // 5. 🆕 CACHE WRITE: Store the final, complete PagedResponse object in Redis
                // Roles change infrequently, so use a longer TTL (e.g., 30 minutes to 1 hour).
                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromMinutes(2));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public async Task<ImportLogReadDto> GetByIdAsync(int id)
        {
            // 1. Fetch the Entity once, including all related entities (Users and Permissions)
            var entity = await _context.ImportLogs 
              
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Import Log with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var dto = _mapper.Map<ImportLogReadDto>(entity);

          

            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return dto;
        }


        public async Task<BaseResponse<ImportLogReadDto>> RejectImportLog(int importLogId, string? reason)
        {


            var userClaimsPrincipal = _httpContextAccessor.HttpContext?.User;

            // --- Use the standard ClaimTypes.NameIdentifier ---
            // This is the standard .NET way to look for the User ID claim.
            var userIdClaim = userClaimsPrincipal?.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                // Fallback to "sub" if NameIdentifier didn't work (for non-standard setups)
                userIdClaim = userClaimsPrincipal?.FindFirst("sub");
            }

            if (userIdClaim == null)
            {
                throw new NotFoundException("User is authenticated, but the User ID claim ('sub' or NameIdentifier) is missing from the token.");


            }

            // --- 1. Fetch and Validate Import Log ---
            var importLog = await _context.ImportLogs
                .FirstOrDefaultAsync(l => l.Id == importLogId);

            if (importLog == null)
            {
                throw new ValidationException($"Import Log ID {importLogId} not found.");

            }

            // Check if the log is already processed/rejected/approved
            if (importLog.Status != "Pending")
            {
                throw new ValidationException($"Log ID {importLogId} is not currently pending.");

            }

            // Check if it's the correct type for safety
            if (importLog.ImportType != "User-Identity")
            {
                throw new ValidationException($"Log ID {importLogId} is not for Identity Users.");

            }

            // --- 2. Process Rejection ---
            try
            {
                var rejectUser = await _context.UserMasters.FirstOrDefaultAsync(x => x.EmployeeId == userIdClaim.Value);


                string rejectionMessage = $"Rejected by user {rejectUser?.Username}. Reason: {reason}";

                // 🛑 CRUCIAL STATUS CHANGE: Set ImportStatus to false (not pending)
                importLog.Status = "Rejected";

                var dt = DateTime.UtcNow.AddHours(7);

                // Record the reason and rejection details
                importLog.ErrorLogs = rejectionMessage;
                importLog.Message = rejectionMessage; // Use Message for a clean summary
                importLog.Reason = reason;
                importLog.RejectedDate = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);


                importLog.RejectedByUserId = rejectUser?.Id;

                await _context.SaveChangesAsync();

                // --- Signal Rejection ---
                //await _signalRService.BroadcastUpdateAsync("Import Log Rejected", rejectionMessage);

                // --- 3. RETURN: Map the final log entity to the DTO ---
                var importLogReadDto = _mapper.Map<ImportLogReadDto>(importLog);
                return BaseResponse<ImportLogReadDto>.Ok(importLogReadDto, rejectionMessage);
            }
            catch (Exception ex)
            {
                // Catch any failure during the database update
                // We ensure the log is updated with the internal error if necessary
                importLog.ErrorLogs = $"Rejection Failed: Internal server error during log update. {ex.Message}";
                await _context.SaveChangesAsync();

                throw new InternalServerException("Failed to record rejection status: " + ex.Message);

            }

        }



    }
}

