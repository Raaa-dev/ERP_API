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
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.Country.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.Company
{
    public class CompanyRepository : BaseRepository, ICompanyRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public CompanyRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }
        private string CreateCacheKey(string search, PaginationFilter pageFilter, CompanyFilterDto filter)
        {
            var input = $"companies:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "companies:list:" + Convert.ToHexString(hashBytes);
        }
        public async Task<PagedResponse<IEnumerable<CompanyReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, CompanyFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<CompanyReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    return cachedResponse;
                }

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.CompanyMasters
                    .Include(x => x.TaxRetail)
                    .Include(x => x.TaxCost)
                    .Include(x => x.Country)
                    .Include(c => c.Currency)
                    .Include(x => x.StateProvince)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => x.Id.ToString().Contains(val) || (x.CompanyCode).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }
                if (!string.IsNullOrEmpty(filter.CompanyCode))
                {
                    queryable = queryable.Where(c => c.CompanyCode.Contains(filter.CompanyCode));
                }
                if (!string.IsNullOrEmpty(filter.CompanyNameEn))
                {
                    queryable = queryable.Where(c => c.CompanyNameEn.Contains(filter.CompanyNameEn));
                }
              
                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                     .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<CompanyReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<CompanyReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");


                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<CompanyReadDto> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _context.CompanyMasters
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.Country)
                    .Include(x => x.StateProvince)
                    .Include(x => x.Currency)
                    .Include(x => x.TaxCost)
                    .Include(x => x.TaxRetail)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (entity == null)
                {
                    throw new NotFoundException($"Company with ID {id} not found.");
                }

                var readDto = _mapper.Map<CompanyReadDto>(entity);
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

        public async Task<CompanyReadDto> CreateAsync(CompanyWriteDto dto)
        {
            if (string.IsNullOrEmpty(dto.CompanyNameEn))
                throw new ValidationException($"Company name English is required!");

            var company = await _context.CompanyMasters.FirstOrDefaultAsync(c => c.CompanyCode == dto.CompanyCode);
            if (company != null)
                throw new ConflictException($"Company code {dto.CompanyCode} is already exist!");

            var payload = _mapper.Map<Models.CompanyMaster>(dto);


            await ExecuteInTransactionAsync(async () =>
            {
                await _context.CompanyMasters.AddAsync(payload);
                await _context.SaveChangesAsync();

                // Clear redis cache
                const string ListCachePrefix = "companies:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

            // 4. Return the created country
            if (payload == null)
            {
                throw new InternalServerException("Internal error: object was not created after commit.");

            }

            // Return the created
            return await GetByIdAsync(payload.Id);
        }

        public async Task<CompanyReadDto> UpdateAsync(int id, CompanyUpdateDto dto)
        {
            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    var company = await _context.CompanyMasters.FirstOrDefaultAsync(c => c.Id == id);
                    if (company == null)
                        throw new ConflictException($"Company id {id} is not found!");


                    _mapper.Map(dto, company);
                    await _context.SaveChangesAsync();

                    // Clear redis cache
                    const string ListCachePrefix = "companies:list:*";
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
