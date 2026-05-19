using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.Customer.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.Customer
{
    public class CustomerRepository : BaseRepository, ICustomerRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public CustomerRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }
        private string CreateCacheKey(string search, PaginationFilter pageFilter, CustomerFilterDto filter)
        {
            var input = $"customers:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "customers:list:" + Convert.ToHexString(hashBytes);
        }

        public async Task<PagedResponse<IEnumerable<CustomerReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, CustomerFilterDto filter)
        {
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<CustomerReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    return cachedResponse;
                }

                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.CustomerMasters
                    .Include(x => x.Currency)
                    .Include(x => x.CreatedByUser).AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => x.Id.ToString().Contains(val) || (x.CustomerCode).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }
                if (!string.IsNullOrEmpty(filter.CustomerCode))
                {
                    queryable = queryable.Where(c => c.CustomerCode.Contains(filter.CustomerCode));
                }
                if (!string.IsNullOrEmpty(filter.CustomerType))
                {
                    queryable = queryable.Where(c => c.CustomerType.Contains(filter.CustomerType));
                }
                if (!string.IsNullOrEmpty(filter.CustomerName))
                {
                    queryable = queryable.Where(c => c.CustomerNameEn.Contains(filter.CustomerName) || c.CustomerNameKh.Contains(filter.CustomerName));
                }

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                     .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<CustomerReadDto>>(resultList);

                var pagedResponse = PaginationHelper.CreatePagedResponse<CustomerReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");


                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<CustomerReadDto> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _context.CustomerMasters
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.Country)
                    .Include(x => x.CreditTerm)
                    .Include(x => x.Currency)
                    .Include(x => x.StateProvince)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (entity == null)
                {
                    throw new NotFoundException($"Customer with ID {id} not found.");
                }

                var readDto = _mapper.Map<CustomerReadDto>(entity);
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

        private async Task ValidateCreateDto(CustomerWriteDto dto)
        {

            if (!await _context.CurrencyMasters.AnyAsync(x => x.Id == dto.CurrencyId))
                throw new NotFoundException($"Currency with ID {dto.CurrencyId} not found.");

            if (!await _context.CreditTermMasters.AnyAsync(x => x.Id == dto.CreditTermId))
                throw new NotFoundException($"Credit term with ID {dto.CreditTermId} not found.");



            if (!await _context.StateProvinceMasters.AnyAsync(x => x.Id == dto.StateProvinceId))
                throw new NotFoundException($"State with ID {dto.StateProvinceId} not found.");

            if (!await _context.CountryMasters.AnyAsync(x => x.Id == dto.CountryId))
                throw new NotFoundException($"Country with ID {dto.CountryId} not found.");

            if (dto.IsTaxCustomer)
            {
                if(string.IsNullOrEmpty(dto.TaxRegistrationNo))
                    throw new NotFoundException($"Tax Registration Number is required!");
            }
            if (dto.IsTaxExempted)
            {
                if (string.IsNullOrEmpty(dto.TaxExemptionCertificateNo))
                    throw new NotFoundException($"Tax Exemption Certificate Number is required!");
            }

            if (dto.CustomerType == "SUPPLIER_REBATE")
            {
                if (dto.SupplierId == null)
                {
                    throw new NotFoundException($"Supplier is required!");

                }

                if (dto.SupplierContractId == null)
                {
                    throw new NotFoundException($"Supplier Contract is required!");

                }

                if (!await _context.SupplierMasters.AnyAsync(x => x.Id == dto.SupplierId))
                    throw new NotFoundException($"Supplier with ID {dto.SupplierId} not found.");

                if (!await _context.SupplierContractMasters.AnyAsync(x => x.Id == dto.SupplierContractId))
                    throw new NotFoundException($"Supplier contract with ID {dto.SupplierContractId} not found.");

            }

        }
        public async Task<CustomerReadDto> CreateAsync(CustomerWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // Map DTO → entity
            var payload = _mapper.Map<Models.CustomerMaster>(dto);



            await ExecuteInTransactionAsync(async () =>
            {


                // Add header, EF tracks it but does not save yet
                _context.CustomerMasters.Add(payload);


                // Save everything at once
                await _context.SaveChangesAsync();

                // Clear cache & optionally cache the entity
                await _cacheService.DeleteByPrefixAsync("customers:list:*");

            });


            return await GetByIdAsync(payload.Id);
        }

        private async Task ValidateUpdateDto(CustomerUpdateDto dto)
        {
            if (!await _context.CurrencyMasters.AnyAsync(x => x.Id == dto.CurrencyId))
                throw new NotFoundException($"Currency with ID {dto.CurrencyId} not found.");

            if (!await _context.CreditTermMasters.AnyAsync(x => x.Id == dto.CreditTermId))
                throw new NotFoundException($"Credit term with ID {dto.CreditTermId} not found.");



            if (!await _context.StateProvinceMasters.AnyAsync(x => x.Id == dto.StateProvinceId))
                throw new NotFoundException($"State with ID {dto.StateProvinceId} not found.");

            if (!await _context.CountryMasters.AnyAsync(x => x.Id == dto.CountryId))
                throw new NotFoundException($"Country with ID {dto.CountryId} not found.");

            if (dto.IsTaxCustomer)
            {
                if (string.IsNullOrEmpty(dto.TaxRegistrationNo))
                    throw new NotFoundException($"Tax Registration Number is required!");
            }
            if (dto.IsTaxExempted)
            {
                if (string.IsNullOrEmpty(dto.TaxExemptionCertificateNo))
                    throw new NotFoundException($"Tax Exemption Certificate Number is required!");
            }

            if (dto.CustomerType == "SUPPLIER_REBATE")
            {
                if (dto.SupplierId == null)
                {
                    throw new NotFoundException($"Supplier is required!");

                }

                if (dto.SupplierContractId == null)
                {
                    throw new NotFoundException($"Supplier Contract is required!");

                }

                if (!await _context.SupplierMasters.AnyAsync(x => x.Id == dto.SupplierId))
                    throw new NotFoundException($"Supplier with ID {dto.SupplierId} not found.");

                if (!await _context.SupplierContractMasters.AnyAsync(x => x.Id == dto.SupplierContractId))
                    throw new NotFoundException($"Supplier contract with ID {dto.SupplierContractId} not found.");

            }

        }

        public async Task<CustomerReadDto> UpdateAsync(int id, CustomerUpdateDto dto)
        {
            await ValidateUpdateDto(dto);

            // Map DTO → entity
            var payload = _mapper.Map<Models.CustomerMaster>(dto);



            await ExecuteInTransactionAsync(async () =>
            {
                var customerMaster = await _context.CustomerMasters.FirstOrDefaultAsync(c => c.Id == id);
                if (customerMaster == null)
                    throw new ConflictException($"Customer id {id} is not found!");


                _mapper.Map(dto, customerMaster);
                await _context.SaveChangesAsync();

                // Clear cache & optionally cache the entity
                await _cacheService.DeleteByPrefixAsync("customers:list:*");

            });


            return await GetByIdAsync(payload.Id);
        }
    }
}
