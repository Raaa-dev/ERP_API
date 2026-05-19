using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StateProvince.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.StateProvince
{
    public class StateProvinceRepository : BaseRepository,IStateProvinceRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public StateProvinceRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }
        private string CreateCacheKey(string search, PaginationFilter pageFilter, StateProvinceFilterDto filter)
        {
            var input = $"stateprovinces:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "stateprovinces:list:" + Convert.ToHexString(hashBytes);
        }
        public async Task<PagedResponse<IEnumerable<StateProvinceReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, StateProvinceFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<StateProvinceReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    return cachedResponse;
                }

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.StateProvinceMasters.Include(x => x.CreatedByUser).Include(x => x.Country).AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => x.Id.ToString().Contains(val) || (x.StateCode).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }
                if (!string.IsNullOrEmpty(filter.StateCode))
                {
                    queryable = queryable.Where(c => c.StateCode.Contains(filter.StateCode));
                }
                if (!string.IsNullOrEmpty(filter.StateName))
                {
                    queryable = queryable.Where(c => c.StateName.Contains(filter.StateName));
                }
                if (filter.CountryId != null)
                {
                    queryable = queryable.Where(c => c.CountryId.Equals(filter.CountryId));
                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<StateProvinceReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<StateProvinceReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");


                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<StateProvinceReadDto> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _context.StateProvinceMasters
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.Country)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (entity == null)
                {
                    throw new NotFoundException($"State province with ID {id} not found.");
                }

                var readDto = _mapper.Map<StateProvinceReadDto>(entity);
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
        public async Task<StateProvinceReadDto> CreateAsync(StateProvinceWriteDto dto)
        {
            if (string.IsNullOrEmpty(dto.StateCode))
                throw new ValidationException($"State code is required!");

            if (string.IsNullOrEmpty(dto.StateName))
                throw new ValidationException($"State name is required!");

            if (dto.CountryId == null)
                throw new ValidationException($"country is required!");

            var country = await _context.CountryMasters.FirstOrDefaultAsync(c => c.Id == dto.CountryId);
            if (country == null)
                throw new NotFoundException($"Country id {dto.CountryId} not found!");


            var currency = await _context.StateProvinceMasters.FirstOrDefaultAsync(c => c.StateCode == dto.StateCode);
            if (currency != null)
                throw new ConflictException($"State code {dto.StateCode} is already exist!");

            var payload = _mapper.Map<Models.StateProvinceMaster>(dto);


            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    await _context.StateProvinceMasters.AddAsync(payload);


                    await _context.SaveChangesAsync();


                    // Clear redis cache
                    const string ListCachePrefix = "stateprovinces:list:*";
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
        public async Task<StateProvinceReadDto> UpdateAsync(int id, StateProvinceUpdateDto dto)
        {


            if (string.IsNullOrEmpty(dto.StateName))
                throw new ValidationException($"State name is required!");

            if (dto.CountryId == null)
                throw new ValidationException($"country is required!");


            var country = await _context.CountryMasters.FirstOrDefaultAsync(c => c.Id == dto.CountryId);
            if (country == null)
                throw new NotFoundException($"Country id {dto.CountryId} not found!");
            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    var state = await _context.StateProvinceMasters.FirstOrDefaultAsync(c => c.Id == id);
                    if (state == null)
                        throw new ConflictException($"State id {id} is not found!");


                    state.StateName = dto.StateName;
                    state.CountryId = dto.CountryId;
                    state.IsActive = dto.IsActive;

                    _context.Entry(state).State = EntityState.Modified;
                    await _context.SaveChangesAsync();

                    // Clear redis cache
                    const string ListCachePrefix = "stateprovinces:list:*";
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
