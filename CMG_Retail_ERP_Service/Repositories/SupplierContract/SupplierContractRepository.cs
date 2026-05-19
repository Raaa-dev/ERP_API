
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;



namespace CMG_Retail_ERP_Service.Repositories.SupplierContract
{
    public class SupplierContractRepository : BaseRepository, ISupplierContractRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public SupplierContractRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;

        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, SupplierContractFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"supplier_contract_master:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "supplier_contract_master:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<SupplierContractReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, SupplierContractFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<SupplierContractReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.SupplierContractMasters
                    .Include(x => x.CreditTerm)
                    .Include(x => x.PurchaseTaxRate)
                    .Include(x => x.Supplier)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.ContractCode).ToLower().Contains(val) || (x.Supplier.SupplierCode).ToLower().Contains(val) || (x.Supplier.SupplierNameEn).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }


                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<SupplierContractReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<SupplierContractReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

                // 5. 🆕 CACHE WRITE: Store the final, complete PagedResponse object in Redis
                // Roles change infrequently, so use a longer TTL (e.g., 30 minutes to 1 hour).
                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public async Task<SupplierContractReadDto> GetByIdAsync(int id)
        {

            var entity = await _context.SupplierContractMasters
                .Include(x => x.CreditTerm)
                .Include(x => x.PurchaseTaxRate)
                .Include(x => x.Supplier)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Supplier Contract with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var readDto = _mapper.Map<SupplierContractReadDto>(entity);



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(SupplierContractWriteDto dto)
        {
            if (!await _context.SupplierMasters.AnyAsync(x => x.Id == dto.SupplierId))
                throw new NotFoundException($"Supplier with ID {dto.SupplierId} not found.");

            if (!await _context.CreditTermMasters.AnyAsync(x => x.Id == dto.CreditTermId))
                throw new NotFoundException($"Credit Term with ID {dto.CreditTermId} not found.");

            if (!await _context.TaxMasters.AnyAsync(x => x.Id == dto.PurchaseTaxRateId))
                throw new NotFoundException($"Purchase Tax Rate with ID {dto.PurchaseTaxRateId} not found.");
            else
            {
                var taxMaster = await _context.TaxMasters.FirstOrDefaultAsync(x => x.Id == dto.PurchaseTaxRateId);
                if(taxMaster.TaxType != "INPUT_TAX")
                {
                    throw new ValidationException($"Purchase Tax Rate allow only INPUT_TAX!");
                }
            }
            
          
        }


        public async Task<SupplierContractReadDto> CreateAsync(SupplierContractWriteDto dto)
        {

            await ValidateCreateDto(dto);



            // Map DTO to entity
            var payload = _mapper.Map<Models.SupplierContractMaster>(dto);


            await ExecuteInTransactionAsync(async () =>
            {
                await _context.SupplierContractMasters.AddAsync(payload);
                await _context.SaveChangesAsync(); // get payload.Id

                if (payload.IsPrimaryContract == true)
                {
                    var supplierMaster = await _context.SupplierMasters
                        .FirstOrDefaultAsync(x => x.Id == dto.SupplierId);

                    if (supplierMaster == null)
                        throw new KeyNotFoundException("Supplier not found.");

                    supplierMaster.PrimaryContractId = payload.Id;

                    const string ListCachePrefix2 = "supplier_master:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCachePrefix2);

                    await _context.SaveChangesAsync(); // save supplier update
                }

                const string listCachePrefix = "supplier_contract_master:list:*";
                await _cacheService.DeleteByPrefixAsync(listCachePrefix);
            });


            // 4. Return the created user
            if (payload == null)
            {
                throw new InternalServerException("Internal error: object was not created after commit.");

            }




            // Return the created
            return await GetByIdAsync(payload.Id);
        }


        private async Task ValidateUpdateDto(int id, SupplierContractUpdateDto dto)
        {

            if (!await _context.SupplierMasters.AnyAsync(x => x.Id == dto.SupplierId))
                throw new NotFoundException($"Supplier with ID {dto.SupplierId} not found.");

            if (!await _context.CreditTermMasters.AnyAsync(x => x.Id == dto.CreditTermId))
                throw new NotFoundException($"Credit Term with ID {dto.CreditTermId} not found.");

            if (!await _context.TaxMasters.AnyAsync(x => x.Id == dto.PurchaseTaxRateId))
                throw new NotFoundException($"Purchase Tax Rate with ID {dto.PurchaseTaxRateId} not found.");
            else
            {
                var taxMaster = await _context.TaxMasters.FirstOrDefaultAsync(x => x.Id == dto.PurchaseTaxRateId);
                if (taxMaster.TaxType != "INPUT_TAX")
                {
                    throw new ValidationException($"Purchase Tax Rate allow only INPUT_TAX!");
                }
            }

            //only update is provide status
            if (!dto.IsActive.HasValue)
            {
                var isActive = await _context.SupplierContractMasters
                        .FirstOrDefaultAsync(x => x.Id == id);

                if (isActive != null)
                    dto.IsActive = isActive.IsActive;
            }


        }

        public async Task<SupplierContractReadDto> UpdateAsync(int id, SupplierContractUpdateDto dto)
        {


            await ValidateUpdateDto(id, dto);


            await ExecuteInTransactionAsync(async () =>
            {
                // 1. Find the existing entity
                var payload = await _context.SupplierContractMasters
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                {
                    // Throws a KeyNotFoundException, which we will map to 404 below
                    throw new ValidationException($"Cannot find Supplier Contract with Id {id}!");

                }

                var supplierMaster = await _context.SupplierMasters.FirstOrDefaultAsync(x => x.Id == dto.SupplierId);

                if (payload.IsPrimaryContract == true)
                {
                    supplierMaster.PrimaryContractId = payload.Id;

                    const string ListCachePrefix2 = "supplier_master:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListCachePrefix2);

                }

                // 2. Update scalar properties using AutoMapper
                _mapper.Map(dto, payload);

                // 3. COMMIT changes
                await _context.SaveChangesAsync();

                // 4. Clear redis Cache
                const string ListCachePrefix = "supplier_contract_master:list:*";
                await _cacheService.DeleteByPrefixAsync(ListCachePrefix);
            });

            // --- Success Response ---
            // Return the updated Item Division
            return await GetByIdAsync(id);
        }


    }
}

