using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.RebateCodeMaster.Dto;
using CMG_Retail_ERP_Service.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using CMG_Retail_ERP_Service.Services.Redis;
using CMG_Retail_ERP_Service.Handlers;

namespace CMG_Retail_ERP_Service.Repositories.RebateCodeMaster
{
    public class RebateCodeMasterRepository : BaseRepository, IRebateCodeMasterRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override DbContext Context => _context;

        public RebateCodeMasterRepository(
            RetailErpContext context,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository,
            IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, RebateCodeMasterFilterDto filter)
        {
            var input =
                $"rebateCodes:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "rebateCodes:list:" + Convert.ToHexString(hash);
        }

        public async Task<PagedResponse<IEnumerable<RebateCodeMasterReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            RebateCodeMasterFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);
            var cached =
                await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<RebateCodeMasterReadDto>>>(cacheKey);
            if (cached != null) return cached;

            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

            var query = _context.RebateCodeMasters
                .Include(x => x.Tax)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var val = search.ToLower();
                query = query.Where(x =>
                    x.RebateCode.ToLower().Contains(val) || x.RebateDescription.ToLower().Contains(val));
            }

            if (!string.IsNullOrWhiteSpace(filter.RebateCode))
                query = query.Where(x => x.RebateCode.ToLower().Contains(filter.RebateCode.ToLower()));

            if (!string.IsNullOrWhiteSpace(filter.RebateDescription))
                query = query.Where(x => x.RebateDescription.ToLower().Contains(filter.RebateDescription.ToLower()));

            if (!string.IsNullOrWhiteSpace(filter.GlCode))
            {
                var val = filter.GlCode.ToLower();
                query = query.Where(x => x.GlCode.ToLower().Contains(val));
            }

            if (filter.IsReallocateToStore.HasValue)
                query = query.Where(x => x.IsReallocateToStore == filter.IsReallocateToStore.Value);

            if (filter.IsActive.HasValue)
                query = query.Where(x => x.IsActive == filter.IsActive.Value);

            var totalRecords = await query.CountAsync();

            var list = await query
                .OrderBy(x => x.RebateCode)
                .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                .Take(pageFilter.PageSize)
                .AsSplitQuery()
                .ToListAsync();

            var mapped = _mapper.Map<IEnumerable<RebateCodeMasterReadDto>>(list);

            var response =
                PaginationHelper.CreatePagedResponse(mapped, pageFilter, totalRecords, _uriRepository, route ?? "");
            await _cacheService.SetObjectAsync(cacheKey, response, TimeSpan.FromSeconds(1));
            return response;
        }

        public async Task<RebateCodeMasterReadDto> GetByIdAsync(int id)
        {
            var entity = await _context.RebateCodeMasters
                .Include(x => x.Tax)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null) throw new NotFoundException($"Rebate Code with ID {id} not found.");

            return _mapper.Map<RebateCodeMasterReadDto>(entity);
        }

        public async Task<RebateCodeMasterReadDto> CreateAsync(RebateCodeMasterWriteDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RebateCode))
                throw new ValidationException("Rebate Code is required.");

            if (string.IsNullOrWhiteSpace(dto.RebateDescription))
                throw new ValidationException("Rebate Description is required.");

            var exists =
                await _context.RebateCodeMasters.AnyAsync(x => x.RebateCode.ToLower() == dto.RebateCode.ToLower());
            if (exists) throw new ConflictException($"Rebate Code '{dto.RebateCode}' already exists.");

            var payload = _mapper.Map<Models.RebateCodeMaster>(dto);

            await ExecuteInTransactionAsync(async () =>
            {
                await _context.RebateCodeMasters.AddAsync(payload);
                await _context.SaveChangesAsync();
                await _cacheService.DeleteByPrefixAsync("rebateCodes:list:*");
            });

            return await GetByIdAsync(payload.Id);
        }

        public async Task<RebateCodeMasterReadDto> UpdateAsync(int id, RebateCodeMasterUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RebateDescription))
                throw new ValidationException("Rebate Description is required.");

            var entity = await _context.RebateCodeMasters.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) throw new NotFoundException($"Rebate Code ID {id} not found.");

            _mapper.Map(dto, entity);

            await ExecuteInTransactionAsync(async () =>
            {
                await _context.SaveChangesAsync();
                await _cacheService.DeleteByPrefixAsync("rebateCodes:list:*");
            });

            return await GetByIdAsync(id);
        }
    }
}