using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.MembershipTier.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CMG_Retail_ERP_Service.Repositories.MembershipTier
{
    public class MembershipTierRepository : BaseRepository, IMembershipTierRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override DbContext Context => _context;

        public MembershipTierRepository(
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

        private string CreateCacheKey(string? search, PaginationFilter filter, MembershipTierFilterDto dto)
        {
            var input = $"membershipTiers:{filter.PageNo}:{filter.PageSize}|{search}|{JsonSerializer.Serialize(dto)}";
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "membershipTier:list:" + Convert.ToHexString(hash);
        }

        public async Task<PagedResponse<IEnumerable<MembershipTierReadDto>>> GetAllAsync(
            string? search,
            PaginationFilter pageFilter,
            MembershipTierFilterDto filter)
        {
            var cacheKey = CreateCacheKey(search, pageFilter, filter);

            var cached = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<MembershipTierReadDto>>>(cacheKey);
            if (cached != null)
                return cached;

            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

            var query = _context.MembershipTiers
                .Include(x => x.Membership)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .Include(x => x.MembershipTierItemMaps)
                .ThenInclude(x => x.Item)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                query = query.Where(x => x.TierDescription.ToLower().Contains(s));
            }

            if (filter.MembershipId != null)
                query = query.Where(x => x.MembershipId == filter.MembershipId);

            if (!string.IsNullOrWhiteSpace(filter.TierDescription))
                query = query.Where(x => x.TierDescription.ToLower().Contains(filter.TierDescription.ToLower()));

            if (filter.IsUsed != null)
                query = query.Where(x => x.IsUsed == filter.IsUsed);

            var totalRecords = await query.CountAsync();

            var items = await query
                .OrderBy(x => x.ThresholdAmount)
                .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                .Take(pageFilter.PageSize)
                .AsSplitQuery()
                .ToListAsync();

            var mapped = _mapper.Map<IEnumerable<MembershipTierReadDto>>(items);

            var response = PaginationHelper.CreatePagedResponse(
                mapped, pageFilter, totalRecords, _uriRepository, route ?? "");

            await _cacheService.SetObjectAsync(cacheKey, response, TimeSpan.FromSeconds(1));

            return response;
        }

        public async Task<MembershipTierReadDto> GetByIdAsync(int id)
        {
            var entity = await _context.MembershipTiers
                .Include(x => x.Membership)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .Include(x => x.MembershipTierItemMaps)
                    .ThenInclude(m => m.Item)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
                throw new NotFoundException($"Membership Tier ID {id} not found.");

            return _mapper.Map<MembershipTierReadDto>(entity);
        }

        public async Task<MembershipTierReadDto> CreateAsync(MembershipTierWriteDto dto)
        {
            await ValidateMembershipTierDto(
                dto.MembershipId,
                dto.TierDescription,
                dto.ThresholdAmount,
                dto.TierDiscountPercentage,
                dto.IsAllowAdditionalDiscount
            );

            var tierEntity = _mapper.Map<Models.MembershipTier>(dto);

            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    // Insert tier
                    await _context.MembershipTiers.AddAsync(tierEntity);
                    await _context.SaveChangesAsync(); // generate Id

                    var newTierId = tierEntity.Id;

                    // Insert item maps
                    if (dto.MembershipTierItemMap?.Any() == true)
                    {
                        var distinctItemMaps = dto.MembershipTierItemMap
                            .GroupBy(x => x.ItemId)
                            .Select(g => g.First())
                            .Select(x => new MembershipTierItemMap
                            {
                                MembershipTierId = newTierId,
                                ItemId = x.ItemId
                            }).ToList();

                        await _context.MembershipTierItemMaps.AddRangeAsync(distinctItemMaps);
                        await _context.SaveChangesAsync();
                    }

                    // Clear cache
                    await _cacheService.DeleteByPrefixAsync("membershipTier:list:*");
                });
            }
            catch (Exception ex)
            {
                throw new InternalServerException($"Unexpected error while creating membership tier. {ex.Message}");
            }

            return await GetByIdAsync(tierEntity.Id);
        }

        public async Task<MembershipTierReadDto> UpdateAsync(int id, MembershipTierUpdateDto dto)
        {
            var tierEntity = await _context.MembershipTiers
                .Include(x => x.MembershipTierItemMaps)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (tierEntity == null)
                throw new NotFoundException("Membership tier not found.");

            await ValidateMembershipTierDto(
                tierEntity.MembershipId,
                dto.TierDescription,
                dto.ThresholdAmount,
                dto.TierDiscountPercentage,
                dto.IsAllowAdditionalDiscount,
                isUpdate: true,
                tierId: id
            );

            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    // Update tier properties
                    tierEntity.TierDescription = dto.TierDescription;
                    tierEntity.ThresholdAmount = dto.ThresholdAmount;
                    tierEntity.TierDiscountPercentage = dto.TierDiscountPercentage;
                    tierEntity.IsAllowAdditionalDiscount = dto.IsAllowAdditionalDiscount;
                    tierEntity.IsUsed = dto.IsUsed;

                    await _context.SaveChangesAsync();

                    // ============================================
                    // Update many-to-many item maps
                    // ============================================
                    if (dto.MembershipTierItemMap != null)
                    {
                        var newItemIds = dto.MembershipTierItemMap
                            .Select(x => x.ItemId)
                            .Distinct()
                            .ToList();

                        var existingItemIds = tierEntity.MembershipTierItemMaps
                            .Select(x => x.ItemId)
                            .ToList();

                        // Items to remove
                        var toRemove = tierEntity.MembershipTierItemMaps
                            .Where(x => !newItemIds.Contains(x.ItemId))
                            .ToList();

                        // Items to add
                        var toAdd = newItemIds
                            .Where(x => !existingItemIds.Contains(x))
                            .Select(itemId => new MembershipTierItemMap
                            {
                                MembershipTierId = id,
                                ItemId = itemId
                            }).ToList();

                        if (toRemove.Any())
                            _context.MembershipTierItemMaps.RemoveRange(toRemove);

                        if (toAdd.Any())
                            await _context.MembershipTierItemMaps.AddRangeAsync(toAdd);

                        await _context.SaveChangesAsync();
                    }

                    // Clear cache
                    await _cacheService.DeleteByPrefixAsync("membershipTier:list:*");
                });
            }
            catch (Exception ex)
            {
                throw new InternalServerException($"Unexpected error while updating membership tier. {ex.Message}");
            }

            return await GetByIdAsync(tierEntity.Id);
        }




        private async Task ValidateMembershipTierDto(
            int membershipId,
            string tierDescription,
            decimal thresholdAmount,
            decimal tierDiscountPercentage,
            bool isAllowAdditionalDiscount,
            bool isUpdate = false,
            int? tierId = null)
        {
            // 1. Basic validations
            if (string.IsNullOrWhiteSpace(tierDescription))
                throw new ValidationException("Tier description is required.");

            if (thresholdAmount < 0)
                throw new ValidationException("Threshold amount cannot be negative.");

            if (tierDiscountPercentage < 0 || tierDiscountPercentage > 100)
                throw new ValidationException("Discount percentage must be between 0 and 100.");

            if (tierDiscountPercentage == 100 && isAllowAdditionalDiscount)
                throw new ValidationException("Cannot allow additional discount when tier discount is already 100%.");

            // 2. Membership exists
            var membershipExists = await _context.MembershipMasters
                .AnyAsync(x => x.Id == membershipId);

            if (!membershipExists)
                throw new ValidationException("Membership does not exist.");

            // 3. Duplicate tier description
            var duplicateQuery = _context.MembershipTiers
                .Where(x => x.MembershipId == membershipId &&
                            x.TierDescription.ToLower() == tierDescription.ToLower());

            if (isUpdate && tierId.HasValue)
                duplicateQuery = duplicateQuery.Where(x => x.Id != tierId.Value);

            if (await duplicateQuery.AnyAsync())
                throw new ValidationException("A tier with the same description already exists for this membership.");
        }
    }
}
