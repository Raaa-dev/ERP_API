using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.MembershipMaster.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CMG_Retail_ERP_Service.Repositories.MembershipMaster
{
    public class MembershipMasterRepository : BaseRepository, IMembershipMasterRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cache;

        protected override DbContext Context => _context;

        public MembershipMasterRepository(
            RetailErpContext context,
            IMapper mapper,
            IHttpContextAccessor accessor,
            IUriRepository uriRepository,
            IRedisCacheService cache)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = accessor;
            _uriRepository = uriRepository;
            _cache = cache;
        }

        private string CreateCacheKey(string? search, PaginationFilter page, MembershipMasterFilterDto filter)
        {
            var input =
                $"membership:{page.PageNo}:{page.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));

            return "membership:list:" + Convert.ToHexString(hash);
        }

        public async Task<PagedResponse<IEnumerable<MembershipMasterReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter page,
            MembershipMasterFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, page, filter);
            var cached = await _cache.GetObjectAsync<PagedResponse<IEnumerable<MembershipMasterReadDto>>>(cacheKey);

            if (cached != null)
                return cached;

            var route = _httpContextAccessor.HttpContext?.Request?.Path.Value;

            var query = _context.MembershipMasters
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                var lower = search.ToLower();
                query = query.Where(x =>
                    x.MembershipCode.ToLower().Contains(lower) ||
                    x.MembershipName.ToLower().Contains(lower));
            }

            // Filters
            if (!string.IsNullOrWhiteSpace(filter.MembershipCode))
            {
                var lower = filter.MembershipCode.ToLower();
                query = query.Where(x => x.MembershipCode.ToLower().Contains(lower));
            }

            if (!string.IsNullOrWhiteSpace(filter.MembershipName))
            {
                var lower = filter.MembershipName.ToLower();
                query = query.Where(x => x.MembershipName.ToLower().Contains(lower));
            }

            if (filter.IsActive != null)
                query = query.Where(x => x.IsActive == filter.IsActive);

            var totalRecords = await query.CountAsync();

            var list = await query
                .OrderBy(x => x.MembershipCode)
                .Skip((page.PageNo - 1) * page.PageSize)
                .Take(page.PageSize)
                .AsSplitQuery()
                .ToListAsync();

            var mapped = _mapper.Map<IEnumerable<MembershipMasterReadDto>>(list);

            var response = PaginationHelper.CreatePagedResponse(
                mapped, page, totalRecords, _uriRepository, route ?? "");

            await _cache.SetObjectAsync(cacheKey, response, TimeSpan.FromSeconds(1));

            return response;
        }

        public async Task<MembershipMasterReadDto> GetByIdAsync(int id)
        {
            var entity = await _context.MembershipMasters
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new NotFoundException($"Membership Master ID {id} not found.");

            return _mapper.Map<MembershipMasterReadDto>(entity);
        }

        public async Task<MembershipMasterReadDto> CreateAsync(MembershipMasterWriteDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MembershipCode))
                throw new ValidationException("Membership Master Code is required.");

            if (string.IsNullOrWhiteSpace(dto.MembershipName))
                throw new ValidationException("Membership Master Name is required.");

            var exists = await _context.MembershipMasters
                .AnyAsync(x => x.MembershipCode.ToLower() == dto.MembershipCode.ToLower());

            if (exists)
                throw new ConflictException($"Membership Master Code '{dto.MembershipCode}' already exists.");

            var entity = _mapper.Map<Models.MembershipMaster>(dto);

            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    await _context.MembershipMasters.AddAsync(entity);
                    await _context.SaveChangesAsync();

                    await _cache.DeleteByPrefixAsync("membership:list:*");
                });
            }
            catch (Exception ex)
            {
                throw new InternalServerException("Failed to create membership master: " + ex.Message);
            }

            return await GetByIdAsync(entity.Id);
        }

        public async Task<MembershipMasterReadDto> UpdateAsync(int id, MembershipMasterUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.MembershipCode))
                throw new ValidationException("Membership Master Code is required.");

            if (string.IsNullOrWhiteSpace(dto.MembershipName))
                throw new ValidationException("Membership Master Name is required.");

            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    var entity = await _context.MembershipMasters.FirstOrDefaultAsync(x => x.Id == id);
                    if (entity == null)
                        throw new NotFoundException($"Membership Master ID {id} not found.");

                    // Only allow code update if IsUsed == false
                    if (entity.IsUsed && dto.MembershipCode != entity.MembershipCode)
                        throw new ValidationException("Cannot update Membership Master Code because it is already used.");

                    _mapper.Map(dto, entity);

                    await _context.SaveChangesAsync();
                    await _cache.DeleteByPrefixAsync("membership:list:*");
                });
            }
            catch (Exception ex)
            {
                throw new InternalServerException("Failed to update membership master: " + ex.Message);
            }

            return await GetByIdAsync(id);
        }
    }
}
