using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.MembershipAccount.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CMG_Retail_ERP_Service.Repositories.MembershipAccount
{
    public class MembershipAccountRepository : BaseRepository, IMembershipAccountRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cache;

        protected override DbContext Context => _context;

        public MembershipAccountRepository(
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

        private string CreateCacheKey(string? search, PaginationFilter page, MembershipAccountFilterDto filter)
        {
            var input =
                $"membershipAccount:{page.PageNo}:{page.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));

            return "membershipAccount:list:" + Convert.ToHexString(hash);
        }

        public async Task<PagedResponse<IEnumerable<MembershipAccountReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter page,
            MembershipAccountFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, page, filter);
            var cached = await _cache.GetObjectAsync<PagedResponse<IEnumerable<MembershipAccountReadDto>>>(cacheKey);

            if (cached != null)
                return cached;

            var route = _httpContextAccessor.HttpContext?.Request?.Path.Value;

            var query = _context.MembershipAccounts
                .Include(x => x.CreatedStore)
                .Include(x => x.CurrentTier)
                .Include(x => x.Membership)
                .AsQueryable();

            // SEARCH
            if (!string.IsNullOrWhiteSpace(search))
            {
                var lower = search.ToLower();
                query = query.Where(x =>
                    x.MembershipAccountId.ToLower().Contains(lower) ||
                    x.FirstName.ToLower().Contains(lower) ||
                    x.LastName.ToLower().Contains(lower) ||
                    (x.Email ?? "").ToLower().Contains(lower)
                );
            }

            // FILTERS
            if (!string.IsNullOrWhiteSpace(filter.MembershipAccountId))
            {
                var lower = filter.MembershipAccountId.ToLower();
                query = query.Where(x => x.MembershipAccountId.ToLower().Contains(lower));
            }

            if (!string.IsNullOrWhiteSpace(filter.Email))
            {
                var lower = filter.Email.ToLower();
                query = query.Where(x => (x.Email ?? "").ToLower().Contains(lower));
            }

            if (filter.MembershipId != null)
                query = query.Where(x => x.MembershipId == filter.MembershipId);

            if (filter.CurrentTierId != null)
                query = query.Where(x => x.CurrentTierId == filter.CurrentTierId);

            if (filter.CreatedStoreId != null)
                query = query.Where(x => x.CreatedStoreId == filter.CreatedStoreId);

            if (filter.IsActive != null)
                query = query.Where(x => x.IsActive == filter.IsActive);

            var totalRecords = await query.CountAsync();

            var list = await query
                .OrderBy(x => x.MembershipAccountId)
                .Skip((page.PageNo - 1) * page.PageSize)
                .Take(page.PageSize)
                .AsSplitQuery()
                .ToListAsync();

            var mapped = _mapper.Map<IEnumerable<MembershipAccountReadDto>>(list);

            var response = PaginationHelper.CreatePagedResponse(
                mapped, page, totalRecords, _uriRepository, route ?? "");

            await _cache.SetObjectAsync(cacheKey, response, TimeSpan.FromSeconds(1));

            return response;
        }

        public async Task<MembershipAccountReadDto> GetByIdAsync(int id)
        {
            var entity = await _context.MembershipAccounts
                .Include(x => x.CreatedStore)
                .Include(x => x.CurrentTier)
                .Include(x => x.Membership)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new NotFoundException($"Membership Account ID {id} not found.");

            return _mapper.Map<MembershipAccountReadDto>(entity);
        }

        public async Task<MembershipAccountReadDto> CreateAsync(MembershipAccountWriteDto dto)
        {
            // VALIDATION
            if (string.IsNullOrWhiteSpace(dto.MembershipAccountId))
                throw new ValidationException("Membership Account ID is required.");

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                throw new ValidationException("First Name is required.");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                throw new ValidationException("Last Name is required.");

            // UNIQUE CHECK
            var exists = await _context.MembershipAccounts
                .AnyAsync(x => x.MembershipAccountId.ToLower() == dto.MembershipAccountId.ToLower());

            if (exists)
                throw new ConflictException($"Membership Account ID '{dto.MembershipAccountId}' already exists.");

            var entity = _mapper.Map<Models.MembershipAccount>(dto);
            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    await _context.MembershipAccounts.AddAsync(entity);
                    await _context.SaveChangesAsync();
                    await _cache.DeleteByPrefixAsync("membershipAccount:list:*");
                });
            }
            catch (Exception ex)
            {
                throw new InternalServerException("Failed to create membership account: " + ex.Message);
            }

            return await GetByIdAsync(entity.Id);
        }

        public async Task<MembershipAccountReadDto> UpdateAsync(int id, MembershipAccountUpdateDto dto)
        {
            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    var entity = await _context.MembershipAccounts.FirstOrDefaultAsync(x => x.Id == id);
                    if (entity == null)
                        throw new NotFoundException($"Membership Account ID {id} not found.");

                    _mapper.Map(dto, entity);

                    await _context.SaveChangesAsync();
                    await _cache.DeleteByPrefixAsync("membershipAccount:list:*");
                });
            }
            catch (Exception ex)
            {
                throw new InternalServerException("Failed to update membership account: " + ex.Message);
            }

            return await GetByIdAsync(id);
        }
    }
}
