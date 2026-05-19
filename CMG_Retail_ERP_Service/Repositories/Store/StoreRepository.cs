using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.Store
{
    public class StoreRepository: BaseRepository, IStoreRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public StoreRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }
        private string CreateCacheKey(string search, PaginationFilter pageFilter, StoreFilterDto filter)
        {
            var input = $"stores:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "stores:list:" + Convert.ToHexString(hashBytes);
        }
        public async Task<PagedResponse<IEnumerable<StoreReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, StoreFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<StoreReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    return cachedResponse;
                }

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.StoreMasters
                    .Include(c=>c.Company)
                    .Include(c=>c.StoreGroup)
                    .Include(x => x.CreatedByUser).AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => x.Id.ToString().Contains(val) || (x.StoreCode).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }
                if (!string.IsNullOrEmpty(filter.StoreCode))
                {
                    queryable = queryable.Where(c => c.StoreCode.Contains(filter.StoreCode));
                }
                if (!string.IsNullOrEmpty(filter.StoreName))
                {
                    queryable = queryable.Where(c => c.StoreNameEn.Contains(filter.StoreName) || c.StoreNameKh.Contains(filter.StoreName));
                }

                if(filter.CountryId != null)
                {
                    queryable = queryable.Where(x => x.CountryId == filter.CountryId);
                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                     .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<StoreReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<StoreReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");


                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<StoreReadDto> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _context.StoreMasters
                    .Include(x => x.Company)
                    .Include(x => x.StoreGroup)
                    .Include(x => x.StateProvince)
                    .Include(x => x.Country)
                    .Include(x => x.StoreManagerUser)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (entity == null)
                    throw new NotFoundException($"Store with ID {id} not found.");

                return _mapper.Map<StoreReadDto>(entity);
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
        public async Task<StoreReadDto> CreateAsync(StoreWriteDto dto)
        {

            //var store = await _context.StoreMasters.FirstOrDefaultAsync(c => c.StoreCode == dto.StoreCode);
            //if (store != null)
            //    throw new ConflictException($"Store code {dto.StoreCode} is already exist!");

            var payload = _mapper.Map<Models.StoreMaster>(dto);


            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    await _context.StoreMasters.AddAsync(payload);


                    await _context.SaveChangesAsync();


                    // Clear redis cache
                    const string ListCachePrefix = "stores:list:*";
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

            // 4. Return the created currency
            if (payload == null)
            {
                throw new InternalServerException("Internal error: object was not created after commit.");

            }

            // Return the created
            return await GetByIdAsync(payload.Id);
        }

        public async Task<StoreReadDto> UpdateAsync(int id, StoreUpdateDto dto)
        {

            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    var store = await _context.StoreMasters.FirstOrDefaultAsync(c => c.Id == id);
                    if (store == null)
                        throw new ConflictException($"Store id {id} is not found!");


                    _mapper.Map(dto, store);
                    await _context.SaveChangesAsync();

                    // Clear redis cache
                    const string ListCachePrefix = "stores:list:*";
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
