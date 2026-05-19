using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Country.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.Country
{
    public class CountryRepository : BaseRepository, ICountryRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public CountryRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }
        private string CreateCacheKey(string search, PaginationFilter pageFilter, CountryFilterDto filter)
        {
            var input = $"countries:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "countries:list:" + Convert.ToHexString(hashBytes);
        }
        public async Task<PagedResponse<IEnumerable<CountryReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, CountryFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<CountryReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    return cachedResponse;
                }

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.CountryMasters.Include(x => x.CreatedByUser).AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => x.Id.ToString().Contains(val) || (x.CountryName).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }
                if (!string.IsNullOrEmpty(filter.CountryCode))
                {
                    queryable = queryable.Where(c => c.CountryCode.Contains(filter.CountryCode));
                }
                if (!string.IsNullOrEmpty(filter.CountryName))
                {
                    queryable = queryable.Where(c => c.CountryName.Contains(filter.CountryName));
                }
                if (!string.IsNullOrEmpty(filter.DialingCode))
                {
                    queryable = queryable.Where(c => c.DialingCode.Contains(filter.DialingCode));
                }
                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<CountryReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<CountryReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

              
                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<CountryReadDto> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _context.CountryMasters
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (entity == null)
                {
                    throw new NotFoundException($"Country with ID {id} not found.");
                }

                var readDto = _mapper.Map<CountryReadDto>(entity);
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

        public async Task<CountryReadDto> CreateAsync(CountryWriteDto dto)
        {
            if (string.IsNullOrEmpty(dto.CountryCode))
                throw new ValidationException($"Country code is required!");

            if (string.IsNullOrEmpty(dto.CountryName))
                throw new ValidationException($"Country name is required!");

            if (string.IsNullOrEmpty(dto.DialingCode))
                throw new ValidationException($"Dialing code is required!");

            var country = await _context.CountryMasters.FirstOrDefaultAsync(c => c.CountryCode == dto.CountryCode);
            if (country != null)
                throw new ConflictException($"Country code {dto.CountryCode} is already exist!");

            var payload = _mapper.Map<Models.CountryMaster>(dto);


            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    await _context.CountryMasters.AddAsync(payload);


                    await _context.SaveChangesAsync();


                    // Clear redis cache
                    const string ListCachePrefix = "countries:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
                    const string ListCacheStatePrefix = "stateprovinces:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCacheStatePrefix);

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

            // 4. Return the created country
            if (payload == null)
            {
                throw new InternalServerException("Internal error: object was not created after commit.");

            }

            // Return the created
            return await GetByIdAsync(payload.Id);
        }
        public async Task<CountryReadDto> UpdateAsync(int id,CountryUpdateDto dto)
        {
           

            if (string.IsNullOrEmpty(dto.CountryName))
                throw new ValidationException($"Country name is required!");

            if (string.IsNullOrEmpty(dto.DialingCode))
                throw new ValidationException($"Dialing code is required!");

          
           

            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    var country = await _context.CountryMasters.FirstOrDefaultAsync(c => c.Id == id);
                    if (country == null)
                        throw new ConflictException($"Country id {id} is not found!");


                    _mapper.Map(dto, country);
                    await _context.SaveChangesAsync();

                    // Clear redis cache
                    const string ListCachePrefix = "countries:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
                    const string ListCacheStatePrefix = "stateprovinces:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCacheStatePrefix);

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
