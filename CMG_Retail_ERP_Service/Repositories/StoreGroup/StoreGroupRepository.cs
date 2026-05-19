using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.StoreGroup
{
    public class StoreGroupRepository: BaseRepository, IStoreGroupRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public StoreGroupRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }
        private string CreateCacheKey(string search, PaginationFilter pageFilter, StoreGroupFilterDto filter)
        {
            var input = $"storeGroups:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "storeGroups:list:" + Convert.ToHexString(hashBytes);
        }

        public async Task<PagedResponse<IEnumerable<StoreGroupReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, StoreGroupFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<StoreGroupReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    return cachedResponse;
                }

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.StoreGroups.Include(x => x.CreatedByUser).AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => x.Id.ToString().Contains(val) || (x.StoreGroupCode).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }
                if (!string.IsNullOrEmpty(filter.StoreGroupCode))
                {
                    queryable = queryable.Where(c => c.StoreGroupCode.Contains(filter.StoreGroupCode));
                }
                if (!string.IsNullOrEmpty(filter.StoreGroupName))
                {
                    queryable = queryable.Where(c => c.StoreGroupName.Contains(filter.StoreGroupName));
                }
              
                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                     .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<StoreGroupReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<StoreGroupReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");


                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<StoreGroupReadDto> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _context.StoreGroups
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (entity == null)
                {
                    throw new NotFoundException($"Store group with ID {id} not found.");
                }

                var readDto = _mapper.Map<StoreGroupReadDto>(entity);
                return readDto;
            }
            catch (NotFoundException ex)
            {
                throw new NotFoundException(ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public async Task<StoreGroupReadDto> CreateAsync(StoreGroupWriteDto dto)
        {
            if (string.IsNullOrEmpty(dto.StoreGroupCode))
                throw new ValidationException($"Store group code is required!");

            if (string.IsNullOrEmpty(dto.StoreGroupName))
                throw new ValidationException($"Store group name is required!");



            var storeGroup = await _context.StoreGroups.FirstOrDefaultAsync(c => c.StoreGroupCode == dto.StoreGroupCode);
            if (storeGroup != null)
                throw new ConflictException($"Store group code {dto.StoreGroupCode} is already exist!");

            var payload = _mapper.Map<Models.StoreGroup>(dto);


            await ExecuteInTransactionAsync(async () =>
            {
                await _context.StoreGroups.AddAsync(payload);


                await _context.SaveChangesAsync();


                // Clear redis cache
                const string ListCachePrefix = "storeGroups:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);

            });

            // 4. Return the created currency
            if (payload == null)
            {
                throw new InternalServerException("Internal error: object was not created after commit.");

            }

            // Return the created
            return await GetByIdAsync(payload.Id);
        }
        public async Task<StoreGroupReadDto> UpdateAsync(int id, StoreGroupUpdateDto dto)
        {


            if (string.IsNullOrEmpty(dto.StoreGroupName))
                throw new ValidationException($"Store group name is required!");

            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    var store = await _context.StoreGroups.FirstOrDefaultAsync(c => c.Id == id);
                    if (store == null)
                        throw new ConflictException($"Store group id {id} is not found!");


                    store.StoreGroupName = dto.StoreGroupName;
                    store.IsActive = dto.IsActive;

                    _context.Entry(store).State = EntityState.Modified;
                    await _context.SaveChangesAsync();

                    // Clear redis cache
                    const string ListCachePrefix = "storeGroups:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCachePrefix);


                });


            }
            catch (NotFoundException ex)
            {
                throw new NotFoundException(ex.Message);

            }

            catch (Exception ex)
            {
                throw new InternalServerException($"An unexpected internal error occurred during creation, and the transaction was rolled back. {ex.Message}");
            }


            // Return the created
            return await GetByIdAsync(id);
        }
    }
}
