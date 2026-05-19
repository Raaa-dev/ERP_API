using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Services.Redis;

namespace CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster
{
    public class ReasonCodeMasterRepository : BaseRepository, IReasonCodeMasterRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override DbContext Context => _context;

        public ReasonCodeMasterRepository(
            RetailErpContext context,
            IMapper mapper,
            IConfiguration config,
            IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository,
            IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
        }
        private string CreateCacheKey(string search, PaginationFilter pageFilter, ReasonCodeMasterFilterDto filter)
        {
            var input = $"reasonCodes:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

            return "reasonCodes:list:" + Convert.ToHexString(hash);
        }

        public async Task<PagedResponse<IEnumerable<ReasonCodeMasterReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            ReasonCodeMasterFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            var cached = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<ReasonCodeMasterReadDto>>>(cacheKey);
            if (cached != null)
                return cached;

            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

            var query = _context.ReasonCodeMasters
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var val = search.ToLower();
                query = query.Where(x =>
                    x.ReasonCode.ToLower().Contains(val) ||
                    x.ReasonCodeDescription.ToLower().Contains(val));
            }

            if (!string.IsNullOrWhiteSpace(filter.ReasonCode))
            {
                var val = filter.ReasonCode.ToLower();
                query = query.Where(x => x.ReasonCode.ToLower().Contains(val));
            }

            if (!string.IsNullOrWhiteSpace(filter.ReasonDescription))
            {
                var val = filter.ReasonDescription.ToLower();
                query = query.Where(x => x.ReasonCodeDescription.ToLower().Contains(val));
            }

            if (filter.ReasonType != null)
                query = query.Where(x => x.ReasonType == filter.ReasonType);

            if (filter.ReasonGroup != null)
                query = query.Where(x => x.ReasonGroup == filter.ReasonGroup);

            if (filter.IsActive != null)
                query = query.Where(x => x.IsActive == filter.IsActive);

            var totalRecords = await query.CountAsync();

            var list = await query
                 .OrderByDescending(x => x.Id)
                .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                .Take(pageFilter.PageSize)
                .AsSplitQuery()
                .ToListAsync();

            var mapped = _mapper.Map<IEnumerable<ReasonCodeMasterReadDto>>(list);

            var response = PaginationHelper.CreatePagedResponse(
                mapped, pageFilter, totalRecords, _uriRepository, route ?? "");

            await _cacheService.SetObjectAsync(cacheKey, response, TimeSpan.FromSeconds(1));

            return response;
        }

    
        public async Task<ReasonCodeMasterReadDto> GetByIdAsync(int id)
        {
            var entity = await _context.ReasonCodeMasters
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new NotFoundException($"Reason Code with ID {id} not found.");

            return _mapper.Map<ReasonCodeMasterReadDto>(entity);
        }

        public async Task<ReasonCodeMasterReadDto> CreateAsync(ReasonCodeMasterWriteDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ReasonCode))
                throw new ValidationException("Reason Code is required.");

            if (string.IsNullOrWhiteSpace(dto.ReasonCodeDescription))
                throw new ValidationException("Reason Description is required.");

            // Check duplicates
            var exists = await _context.ReasonCodeMasters
                .AnyAsync(x => x.ReasonCode.ToLower() == dto.ReasonCode.ToLower());

            if (exists)
                throw new ConflictException($"Reason Code '{dto.ReasonCode}' already exists.");

            var payload = _mapper.Map<Models.ReasonCodeMaster>(dto);

            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    await _context.ReasonCodeMasters.AddAsync(payload);
                    await _context.SaveChangesAsync();

                    // Clear cache
                    await _cacheService.DeleteByPrefixAsync("reasonCodes:list:*");
                });
            }
            catch (Exception ex)
            {
                throw new InternalServerException($"Unexpected error while creating Reason Code. {ex.Message}");
            }

            return await GetByIdAsync(payload.Id);
        }

        public async Task<ReasonCodeMasterReadDto> UpdateAsync(int id, ReasonCodeMasterUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ReasonCodeDescription))
                throw new ValidationException("Reason Description is required.");

            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    var entity = await _context.ReasonCodeMasters.FirstOrDefaultAsync(x => x.Id == id);
                    if (entity == null)
                        throw new NotFoundException($"Reason Code ID {id} not found.");

                    _mapper.Map(dto, entity);

                    await _context.SaveChangesAsync();
                    await _cacheService.DeleteByPrefixAsync("reasonCodes:list:*");
                });
            }
            catch (Exception ex)
            {
                throw new InternalServerException($"Error during update: {ex.Message}");
            }

            return await GetByIdAsync(id);
        }
    }
}
