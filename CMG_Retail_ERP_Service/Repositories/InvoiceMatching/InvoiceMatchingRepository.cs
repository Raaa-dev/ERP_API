using System.Data;
using System.Security.Claims;
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using Azure.Core;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto;
using CMG_Retail_ERP_Service.Repositories.InvoiceMatching.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using TL;


namespace CMG_Retail_ERP_Service.Repositories.InvoiceMatching
{
    public class InvoiceMatchingRepository : BaseRepository, IInvoiceMatchingRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IFileLocationRepository _fileLocationRepository;
        private readonly ICurrentUserService _currentUserService;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public InvoiceMatchingRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
            IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository,
            IRedisCacheService cacheService, IWebHostEnvironment webHostEnvironment,
            IFileLocationRepository fileLocationRepository,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _webHostEnvironment = webHostEnvironment;
            _fileLocationRepository = fileLocationRepository;
            _currentUserService = currentUserService;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, InvoiceMatchingHeaderFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"invoice_matching:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "invoice_matching:list:" + Convert.ToHexString(hashBytes);
            }
        }


        public async Task<PagedResponse<IEnumerable<InvoiceMatchingHeaderReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, InvoiceMatchingHeaderFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<InvoiceMatchingHeaderReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.InvoiceMatchingHeaders
                    .Include(x => x.InvoiceMatchingInvoices)
                    //.Include(x => x.Company)
                    //.Include(x => x.Store)
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.CreditTerm)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.MatchNumber).ToLower().Contains(val));
                }

                if (!string.IsNullOrWhiteSpace(filter.MatchNumber))
                {
                    queryable = queryable.Where(x => (x.MatchNumber).ToLower().Contains(filter.MatchNumber));

                }

                if (!string.IsNullOrWhiteSpace(filter.InvoiceNumber))
                {
                    queryable = queryable.Where(x => (x.InvoiceMatchingInvoices.First().InvoiceNumber).ToLower().Contains(filter.InvoiceNumber));

                }


                if (!string.IsNullOrWhiteSpace(filter.PoNo))
                {
                    var poNo = filter.PoNo.ToLower();

                    queryable = queryable.Where(x =>
                        x.InvoiceMatchingProformaInvoices.Any(i =>
                            _context.GoodReceivingHeaders
                                .Where(gr => gr.Id == i.GrId)
                                .Join(
                                    _context.PurchaseOrderHeaders
                                        .Where(po => po.PurchaseOrderNo.ToLower().Contains(poNo)),
                                    gr => gr.PoId,
                                    po => po.Id,
                                    (gr, po) => gr.Id
                                )
                                .Contains(i.GrId)
                        )
                    );
                }

                if (!string.IsNullOrWhiteSpace(filter.ReceivingNo))
                {
                    var receivingNo = filter.ReceivingNo.ToLower();

                    queryable = queryable.Where(x =>
                        x.InvoiceMatchingProformaInvoices.Any(i =>
                            _context.GoodReceivingHeaders.Any(gr =>
                                gr.Id == i.GrId &&
                                gr.GrNumber.ToLower().Contains(receivingNo)
                            )
                        )
                    );
                }


                if (filter.CompanyId != null)
                {
                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }

                if (filter.StoreId != null)
                {
                    queryable = queryable.Where(x => x.StoreId == filter.StoreId);
                }


                if (filter.CurrencyId != null)
                {
                    queryable = queryable.Where(x => x.CurrencyId == filter.CurrencyId);
                }


                if (filter.SupplierType != null)
                {
                    queryable = queryable.Where(x => x.SupplierType == filter.SupplierType);
                }


                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }


                if (filter.CreditTermId != null)
                {
                    queryable = queryable.Where(x => x.CreditTermId == filter.CreditTermId);
                }


                if (filter.SupplierId != null)
                {
                    queryable = queryable.Where(x => x.SupplierId == filter.SupplierId);
                }

                if (filter.SupplierContractId != null)
                {
                    queryable = queryable.Where(x => x.SupplierContractId == filter.SupplierContractId);
                }

                if (filter.CreatedDateStart.HasValue || filter.CreatedDateEnd.HasValue)
                {
                    var start = filter.CreatedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.CreatedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.CreatedAt >= start) &&
                        (!end.HasValue || x.CreatedAt <= end)
                    );
                }

                if (filter.MatchedDateStart.HasValue || filter.MatchedDateEnd.HasValue)
                {
                    var start = filter.MatchedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.MatchedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.MatchedDate >= start) &&
                        (!end.HasValue || x.MatchedDate <= end)
                    );
                }

                if (filter.IsAwaitingApproval != null)
                {

                    if (filter.IsAwaitingApproval == true)
                    {
                        queryable = queryable.Where(x => x.Status == "PENDING");

                    }
                }


                    var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<InvoiceMatchingHeaderReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<InvoiceMatchingHeaderReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<InvoiceMatchingHeaderReadDto> GetByIdAsync(int id)
        {
            var readDto = new InvoiceMatchingHeaderReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "INVOICE_MATCHING"
                             && x.EntityId == id)
                    .OrderBy(x => x.CreatedAt)
                    .Select(x => new WorkflowStatusHistoryReadDto
                    {
                        Status = x.Status,
                        Action = x.Action,
                        CreatedAt = x.CreatedAt,
                        CreatedByUserId = x.CreatedByUserId,
                        Remark = x.Remark,
                        EntityType = x.EntityType,
                        CreatedByUser = x.CreatedByUser == null
                            ? null
                            : new UserReadDto
                            {
                                Id = x.CreatedByUser.Id,
                                Username = x.CreatedByUser.Username,
                                EmployeeId = x.CreatedByUser.EmployeeId,
                                PhoneNumber = x.CreatedByUser.PhoneNumber,
                                UserType = x.CreatedByUser.UserType
                                // map only what you need
                            }
                    })
                    .ToListAsync();

            var entity = await _context.InvoiceMatchingHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.Store)
                    .Include(x => x.Company)
                    .Include(x => x.Currency)
                    .Include(x => x.Supplier)
                    .Include(x => x.SupplierContract)
                    .Include(x => x.TaxRate)
                    .Include(x => x.CreditTerm)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.UpdatedByUser)
                    .Include(x => x.InvoiceMatchingInvoices)
                        .ThenInclude(x => x.Tax)
                    .Include(x => x.InvoiceMatchingProformaInvoices)
                        .ThenInclude(x => x.Gr)
                            .ThenInclude(x => x.Po)
                    .Include(x => x.InvoiceMatchingProformaInvoices)
                        .ThenInclude(x => x.GrLine)
                    .Include(x => x.InvoiceMatchingProformaInvoices)
                        .ThenInclude(x => x.ItemStore)
                    .Include(x => x.InvoiceMatchingProformaInvoices)
                        .ThenInclude(x => x.Item)
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Good receiving with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<InvoiceMatchingHeaderReadDto>(entity);
                readDto.WorkflowStatusHistories = histories;

            }
            catch (Exception e)
            {

                throw;
            }



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(InvoiceMatchingHeaderWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================


            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");

            if (!await _context.SupplierContractMasters.AnyAsync(x => x.Id == dto.SupplierContractId))
                throw new NotFoundException($"Supplier Contract ID {dto.SupplierContractId} not found.");


            if(dto.CreditTermId != null)
            {
                if (!await _context.CreditTermMasters.AnyAsync(x => x.Id == dto.CreditTermId))
                    throw new NotFoundException($"Credit Term ID {dto.CreditTermId} not found.");

            }


            //Check if duplicate invoice matching gr
            var invoiceMatching = await _context.InvoiceMatchingHeaders
                .Where(x => x.Status != "REJECTED")    
                .Include(x => x.InvoiceMatchingProformaInvoices)
                .ToListAsync();

            var invoiceProformaIds = invoiceMatching.Select(x => x.Id).Distinct().ToHashSet();

            var invoiceMatchingProformas = await _context.InvoiceMatchingProformaInvoices.Where(x => invoiceProformaIds.Contains(x.Id)).ToListAsync();


            var dtoInvoiceMatchingProformas = dto.InvoiceMatchingProformaInvoices;

            var grIds = invoiceMatchingProformas.Select(x => x.GrId).ToHashSet();
            var grLineIds = invoiceMatchingProformas.Select(x => x.GrLineId).ToHashSet();

            var goodReceivings = await _context.GoodReceivingHeaders
                .Where(x => grIds.Contains(x.Id))
                .ToListAsync();

            var goodReceivingDetails = await _context.GoodReceivingDetails
                .Where(x => grLineIds.Contains(x.Id))
                .ToListAsync();

            foreach (var profoma in invoiceMatchingProformas)
            {
                var imProforma = dtoInvoiceMatchingProformas.FirstOrDefault(x => x.GrLineId == profoma.GrLineId);
                var goodReceivingDetail = goodReceivingDetails.FirstOrDefault(x => x.Id == profoma.GrLineId);
                var goodReceiving = goodReceivings.FirstOrDefault(x => x.Id == goodReceivingDetail.GrId);

                if (imProforma != null)
                {
                    throw new ValidationException(
                        $"Good Receiving {goodReceiving.GrNumber} has already been added to Invoice Matching."
                    );

                }
            }



        }



        public async Task<InvoiceMatchingHeaderReadDto> CreateAsync(InvoiceMatchingHeaderWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // Map DTO → entity
            var payload = _mapper.Map<InvoiceMatchingHeader>(dto);



            await ExecuteInTransactionAsync(async () =>
            {
                var storeMaster = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.StoreId);
                if (storeMaster != null)
                {
                    payload.CompanyId = storeMaster.CompanyId;
                }

                var supplierContract = await _context.SupplierContractMasters.FirstOrDefaultAsync(x => x.Id == dto.SupplierContractId);
                if (supplierContract == null)
                {
                    throw new NotFoundException($"Supplier Contract ID {dto.SupplierContractId} not found.");

                }
                var supplier = await _context.SupplierMasters.FirstOrDefaultAsync(x => x.Id == supplierContract.SupplierId);

                if (supplier == null)
                {
                    throw new NotFoundException($"Supplier ID {supplierContract.SupplierId} not found.");

                }

                var goodReceivingContract = await _context.GoodReceivingHeaders
                                        .Where(x => x.Status == "COMPLETED_RECEIVED")
                                        .Where(x => x.SupplierContractId == dto.SupplierContractId)
                                        .FirstOrDefaultAsync();

                if(goodReceivingContract == null)
                {
                    throw new ValidationException(
                        $"Supplier contract '{supplierContract.ContractCode}' does not exist in any completed goods receiving transaction."
                    );

                }

                var taxMaster = await _context.TaxMasters.FirstOrDefaultAsync(x => x.Id == supplierContract.PurchaseTaxRateId);



                payload.SupplierId = supplierContract.SupplierId;
                payload.CurrencyId = supplier.CurrencyId;
                payload.SupplierType = supplier.SupplierSource;
                payload.CreateMethod = "MANUAL";
                payload.TaxRateId = supplierContract?.PurchaseTaxRateId ?? null;
                payload.TaxRatePercentage = taxMaster?.TaxRatePercentage ?? 0;



                // Add header, EF tracks it but does not save yet
                _context.InvoiceMatchingHeaders.Add(payload);

                
                var goodReceivingDetails = await _context.GoodReceivingDetails.ToListAsync();
                var goodIds = goodReceivingDetails
                        .Select(x => x.GrId)
                        .Distinct()
                        .ToList();

                var goodReceivings = await _context.GoodReceivingHeaders.Where(x => goodIds.Contains(x.Id)).ToListAsync();

                var payloadProformas = payload.InvoiceMatchingProformaInvoices;

                var requestedStoreIds = goodReceivingDetails
                        .Select(x => x.ItemStoreId)
                        .Distinct()
                        .ToList();
                var itemStores = await _context.ItemStoreMaps
                      .Where(x => requestedStoreIds.Contains(x.Id))
                      .ToListAsync();

                var inventoryTransactions = await _context.InventoryTransactions.Where(x => goodIds.Contains(x.ReferenceId)).ToListAsync();


                if (dto.InvoiceMatchingInvoices != null && dto.InvoiceMatchingInvoices.Any())
                {
                    var dtoInvoices = dto.InvoiceMatchingInvoices;


                    foreach (var dInvoice in payload.InvoiceMatchingInvoices)
                    {
                    
                        dInvoice.TaxId = taxMaster?.Id ?? null;
                        dInvoice.TaxRatePercentage = taxMaster?.TaxRatePercentage ?? 0;
                    }
                }

                if (dto.InvoiceMatchingProformaInvoices != null && dto.InvoiceMatchingProformaInvoices.Any())
                {
                    foreach (var impi in dto.InvoiceMatchingProformaInvoices)
                    {

                        

                        var goodReceivingDetail = goodReceivingDetails.FirstOrDefault(x => x.Id == impi.GrLineId);
                        if (goodReceivingDetail == null)
                            throw new NotFoundException($"Good Receiving Detail with ID {impi.GrLineId} not found.");

                        var goodReceiving = goodReceivings.FirstOrDefault(x => x.Id == goodReceivingDetail.GrId);
                        if (goodReceiving == null)
                            throw new NotFoundException($"Good Receiving with ID {goodReceivingDetail.GrId} not found.");

                        if (goodReceiving.Status != "COMPLETED_RECEIVED")
                        {
                            throw new ValidationException(
                                $"Invalid Goods Receiving status for '{goodReceiving.GrNumber}'. Expected status: COMPLETED_RECEIVED."
                            );
                        }

                        if(goodReceiving.SupplierContractId != payload.SupplierContractId)
                        {
                            throw new ValidationException(
                               $"Invalid Goods Receiving Supplier Contract for '{goodReceiving.GrNumber}'. Not belong to supplier contract: {supplierContract.ContractCode}."
                           );
                        }

                       

                        var proforma = payloadProformas.FirstOrDefault(x => x.GrLineId == impi.GrLineId);
                        proforma.GrId = goodReceivingDetail.GrId;
                        proforma.ItemStoreId = goodReceivingDetail.ItemStoreId;
                        proforma.ItemId = goodReceivingDetail.ItemId;
                        proforma.TaxId = taxMaster?.Id ?? null;
                        proforma.TaxRatePercentage = taxMaster?.TaxRatePercentage ?? 0;
                        proforma.Type = "INV";

                        var inventoryTransaction = inventoryTransactions.FirstOrDefault(x => x.ReferenceLineId == goodReceivingDetail.Id);

                        if(inventoryTransaction?.UnitCost2dp <= 0)
                        {
                            throw new ValidationException(
                              $"Invalid Unit Cost for '{goodReceiving.GrNumber}' line id: {goodReceivingDetail.Id}."
                          );
                        }
                        var pfiProforma = new InvoiceMatchingProformaInvoice
                        {
                            InvoiceMatching = payload,
                            GrLineId = goodReceivingDetail.Id,
                            ItemStoreId = goodReceivingDetail.ItemStoreId,
                            Qty = goodReceivingDetail.ReceivingQty,
                            UnitCostExclTax = inventoryTransaction?.UnitCost2dp ?? 0,
                            FocQty = goodReceivingDetail.FocQty ?? 0,
                            AmountExclTax = inventoryTransaction?.TotalCost2dp ?? 0,
                            GrId = goodReceivingDetail.GrId,
                            ItemId = goodReceivingDetail.ItemId,
                            TaxId = taxMaster?.Id ?? null,
                            TaxRatePercentage = taxMaster?.TaxRatePercentage ?? 0,
                            Type = "PFI",
                            

                        };

                        payload.InvoiceMatchingProformaInvoices.Add(pfiProforma);
                        
                    }
                }

                // Save everything at once
                await _context.SaveChangesAsync();

                // Clear cache & optionally cache the entity
                await _cacheService.DeleteByPrefixAsync("invoice_matching:list:*");


            });


            //
            // ============================================
            // 8. RETURN CREATED DETAIL
            // ============================================
            //
            return await GetByIdAsync(payload.Id);
        }




        private async Task ValidateUpdateDto(int id, InvoiceMatchingHeaderUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================


            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");

            if (!await _context.SupplierContractMasters.AnyAsync(x => x.Id == dto.SupplierContractId))
                throw new NotFoundException($"Supplier Contract ID {dto.SupplierContractId} not found.");


            if (dto.CreditTermId != null)
            {
                if (!await _context.CreditTermMasters.AnyAsync(x => x.Id == dto.CreditTermId))
                    throw new NotFoundException($"Credit Term ID {dto.CreditTermId} not found.");

            }


            //Check if duplicate invoice matching gr
            var invoiceMatching = await _context.InvoiceMatchingHeaders
                .Where(x => x.Status != "REJECTED")
                .Include(x => x.InvoiceMatchingProformaInvoices)
                .ToListAsync();

            var invoiceProformaIds = invoiceMatching.Select(x => x.Id).Distinct().ToHashSet();

            var invoiceMatchingProformas = await _context.InvoiceMatchingProformaInvoices
                .Where(x => invoiceProformaIds.Contains(x.Id))
                .Where(x => x.InvoiceMatchingId != id)
                .ToListAsync();


            var dtoInvoiceMatchingProformas = dto.InvoiceMatchingProformaInvoices;

            var grIds = invoiceMatchingProformas.Select(x => x.GrId).ToHashSet();
            var grLineIds = invoiceMatchingProformas.Select(x => x.GrLineId).ToHashSet();

            var goodReceivings = await _context.GoodReceivingHeaders
                .Where(x => grIds.Contains(x.Id))
                .ToListAsync();

            var goodReceivingDetails = await _context.GoodReceivingDetails
                .Where(x => grLineIds.Contains(x.Id))
                .ToListAsync();

            foreach (var profoma in invoiceMatchingProformas)
            {
                var imProforma = dtoInvoiceMatchingProformas.FirstOrDefault(x => x.GrLineId == profoma.GrLineId);
                var goodReceivingDetail = goodReceivingDetails.FirstOrDefault(x => x.Id == profoma.GrLineId);
                var goodReceiving = goodReceivings.FirstOrDefault(x => x.Id == goodReceivingDetail.GrId);

                if (imProforma != null)
                {
                    throw new ValidationException(
                        $"Good Receiving {goodReceiving.GrNumber} has already been added to Invoice Matching."
                    );

                }
            }


        }

        public async Task<InvoiceMatchingHeaderReadDto> UpdateAsync(int id, InvoiceMatchingHeaderUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.InvoiceMatchingHeaders
                    .Include(x => x.InvoiceMatchingInvoices)
                    .Include(x => x.InvoiceMatchingProformaInvoices)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Invoice Matching with ID {id} not found");

                var storeMaster = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.StoreId);
                if (storeMaster != null)
                {
                    payload.CompanyId = storeMaster.CompanyId;
                }

                var supplierContract = await _context.SupplierContractMasters.FirstOrDefaultAsync(x => x.Id == dto.SupplierContractId);
                if (supplierContract == null)
                {
                    throw new NotFoundException($"Supplier Contract ID {dto.SupplierContractId} not found.");

                }
                var supplier = await _context.SupplierMasters.FirstOrDefaultAsync(x => x.Id == supplierContract.SupplierId);

                if (supplier == null)
                {
                    throw new NotFoundException($"Supplier ID {supplierContract.SupplierId} not found.");

                }

                if (payload.Status != "DRAFTED" && payload.Status != "PENDING")
                    throw new ValidationException(
                        $"Invoice Matching {payload.MatchNumber} has already been updated and cannot be edited."
                    );



                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);

                // DTO is the source of truth
                var dtoInvoiceIds = dto.InvoiceMatchingInvoices
                    .Select(x => x.Id)
                    .ToHashSet();

                // Get tracked children from payload
                //var invoiceToRemove = payload.InvoiceMatchingInvoices
                //    .Where(x => !dtoInvoiceIds.Contains(x.Id))
                //    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                //_context.InvoiceMatchingInvoices.RemoveRange(invoiceToRemove);

                var dtoPfiIds = dto.InvoiceMatchingProformaInvoices
                    .Select(x => x.GrLineId)
                    .ToHashSet();

                // Get tracked children from payload
                var pfiToRemove = payload.InvoiceMatchingProformaInvoices
                    .Where(x => !dtoPfiIds.Contains(x.GrLineId))
                    .ToList();

                // 🔥 DELETE via DbSet (NOT navigation)
                _context.InvoiceMatchingProformaInvoices.RemoveRange(pfiToRemove);

                var goodReceivingDetails = await _context.GoodReceivingDetails.ToListAsync();
                var goodIds = goodReceivingDetails
                        .Select(x => x.GrId)
                        .Distinct()
                        .ToList();

                var goodReceivings = await _context.GoodReceivingHeaders.Where(x => goodIds.Contains(x.Id)).ToListAsync();

                var payloadInvoices = payload.InvoiceMatchingInvoices;
                var payloadProformas = payload.InvoiceMatchingProformaInvoices;


                var requestedStoreIds = goodReceivingDetails
                        .Select(x => x.ItemStoreId)
                        .Distinct()
                        .ToList();
                var itemStores = await _context.ItemStoreMaps
                      .Where(x => requestedStoreIds.Contains(x.Id))
                      .ToListAsync();

                var inventoryTransactions = await _context.InventoryTransactions.Where(x => goodIds.Contains(x.ReferenceId)).ToListAsync();


                var taxMaster = await _context.TaxMasters.FirstOrDefaultAsync(x => x.Id == supplierContract.PurchaseTaxRateId);


                if (dto.InvoiceMatchingInvoices != null && dto.InvoiceMatchingInvoices.Any())
                {
                    foreach (var dtoInvoice in dto.InvoiceMatchingInvoices)
                    {
                        var existing = payload.InvoiceMatchingInvoices
                            .FirstOrDefault(x => x.InvoiceNumber == dtoInvoice.InvoiceNumber);

                        if (existing != null)
                        {
                            existing.InvoiceNumber = dtoInvoice.InvoiceNumber;
                            existing.InvoiceReceivedDate = dtoInvoice.InvoiceReceivedDate;
                            existing.InvoiceDate = dtoInvoice.InvoiceDate;
                            existing.AmountExclTax = dtoInvoice.AmountExclTax;
                            existing.TaxId = taxMaster?.Id;
                            existing.TaxRatePercentage = taxMaster?.TaxRatePercentage ?? 0;
                        }
                        else
                        {
                            var invoiceMatchingInvoice = new InvoiceMatchingInvoice
                            {
                                InvoiceMatchingId = payload.Id,
                                InvoiceNumber = dtoInvoice.InvoiceNumber,
                                InvoiceReceivedDate = dtoInvoice.InvoiceReceivedDate,
                                InvoiceDate = dtoInvoice.InvoiceDate,
                                AmountExclTax = dtoInvoice.AmountExclTax,
                                TaxId = taxMaster?.Id,
                                TaxRatePercentage = taxMaster?.TaxRatePercentage ?? 0
                            };

                            _context.InvoiceMatchingInvoices.Add(invoiceMatchingInvoice);
                        }
                    }
                }

                if (dto.InvoiceMatchingProformaInvoices != null && dto.InvoiceMatchingProformaInvoices.Any())
                {

                    foreach (var impi in dto.InvoiceMatchingProformaInvoices)
                    {
                        var goodReceivingDetail = goodReceivingDetails.FirstOrDefault(x => x.Id == impi.GrLineId);
                        if (goodReceivingDetail == null)
                            throw new NotFoundException($"Good Receiving Detail with ID {impi.GrLineId} not found.");

                        var goodReceiving = goodReceivings.FirstOrDefault(x => x.Id == goodReceivingDetail.GrId);
                        if (goodReceiving == null)
                            throw new NotFoundException($"Good Receiving with ID {goodReceivingDetail.GrId} not found.");

                        if (goodReceiving.Status != "COMPLETED_RECEIVED")
                        {
                            throw new ValidationException(
                                $"Invalid Goods Receiving status for '{goodReceiving.GrNumber}'. Expected status: COMPLETED_RECEIVED."
                            );
                        }

                        if (goodReceiving.SupplierContractId != payload.SupplierContractId)
                        {
                            throw new ValidationException(
                               $"Invalid Goods Receiving Supplier Contract for '{goodReceiving.GrNumber}'. Not belong to supplier contract: {supplierContract.ContractCode}."
                           );
                        }

                        var existing = await _context.InvoiceMatchingProformaInvoices.Where(x => x.InvoiceMatchingId == payload.Id)
                            .Where(x => x.GrLineId == impi.GrLineId)
                            .FirstOrDefaultAsync();

                        //if(existing.Type != "INV")
                        //{
                        //    throw new ValidationException(
                        //          $"Invalid Type for '{goodReceiving.GrNumber}' line id: {goodReceivingDetail.Id}."
                        //      );
                        //}

                        var inventoryTransaction = inventoryTransactions.FirstOrDefault(x => x.ReferenceLineId == goodReceivingDetail.Id);

                        if (existing != null)
                        {
                            existing.Qty = impi.Qty;
                            existing.FocQty = impi.FocQty;
                            existing.UnitCostExclTax = impi.UnitCostExclTax;

                            //var pfiProforma = new InvoiceMatchingProformaInvoice
                            //{
                            //    InvoiceMatching = payload,
                            //    GrLineId = goodReceivingDetail.Id,
                            //    ItemStoreId = goodReceivingDetail.ItemStoreId,
                            //    Qty = goodReceivingDetail.ReceivingQty,
                            //    UnitCostExclTax = inventoryTransaction?.UnitCost2dp ?? 0,
                            //    FocQty = goodReceivingDetail.FocQty ?? 0,
                            //    AmountExclTax = inventoryTransaction?.TotalCost2dp ?? 0,
                            //    GrId = goodReceivingDetail.GrId,
                            //    ItemId = goodReceivingDetail.ItemId,
                            //    TaxId = taxMaster?.Id ?? null,
                            //    TaxRatePercentage = taxMaster?.TaxRatePercentage ?? 0,
                            //    Type = "PFI",


                            //};

                            //payload.InvoiceMatchingProformaInvoices.Add(pfiProforma);

                        }
                        else
                        {
                            var proforma = payloadProformas.FirstOrDefault(x => x.GrLineId == impi.GrLineId);
                            proforma.GrId = goodReceivingDetail.GrId;
                            proforma.ItemStoreId = goodReceivingDetail.ItemStoreId;
                            proforma.ItemId = goodReceivingDetail.ItemId;
                            proforma.TaxId = taxMaster?.Id ?? null;
                            proforma.TaxRatePercentage = taxMaster?.TaxRatePercentage ?? 0;
                            proforma.Type = "INV";


                            if (inventoryTransaction?.UnitCost2dp <= 0)
                            {
                                throw new ValidationException(
                                  $"Invalid Unit Cost for '{goodReceiving.GrNumber}' line id: {goodReceivingDetail.Id}."
                              );
                            }
                            var pfiProforma = new InvoiceMatchingProformaInvoice
                            {
                                InvoiceMatching = payload,
                                GrLineId = goodReceivingDetail.Id,
                                ItemStoreId = goodReceivingDetail.ItemStoreId,
                                Qty = goodReceivingDetail.ReceivingQty,
                                UnitCostExclTax = inventoryTransaction?.UnitCost2dp ?? 0,
                                FocQty = goodReceivingDetail.FocQty ?? 0,
                                AmountExclTax = inventoryTransaction?.TotalCost2dp ?? 0,
                                GrId = goodReceivingDetail.GrId,
                                ItemId = goodReceivingDetail.ItemId,
                                TaxId = taxMaster?.Id ?? null,
                                TaxRatePercentage = taxMaster?.TaxRatePercentage ?? 0,
                                Type = "PFI",


                            };

                            payload.InvoiceMatchingProformaInvoices.Add(pfiProforma);


                        }

                        

                    }
                }



                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // reload computed columns
                await _context.Entry(payload).ReloadAsync();

                payload.Status = payload.TotalToleranceAmount >= -0.05m && payload.TotalToleranceAmount <= 0.05m
                    ? "PENDING"
                    : "DRAFTED";

                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("invoice_matching:list:*");
            });

            return await GetByIdAsync(id);
        }

        public async Task<InvoiceMatchingHeaderReadDto> SubmitStatusAsync(int id, InvoiceMatchingHeaderStatusDto dto)
        {
            var userId = _currentUserService.UserId ?? null; // get authenticated user as int
            var userMaster = await _context.UserMasters
               .Where(u => u.EmployeeId == userId)
               .Select(u => new
               {
                   u.Id,
                   u.EmployeeId,
                   u.Username
               })
               .FirstOrDefaultAsync();

            if (userMaster == null)
            {
                throw new ValidationException($"Employee {userId} not fcound.");
            }

            int dbUserId = userMaster.Id;


            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.InvoiceMatchingHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);
                
                if (payload == null)
                    throw new KeyNotFoundException($"Invoice Matching with ID {id} not found");


                if (payload.Status != "SUBMITTED")
                    throw new ValidationException(
                        $"Invoice Matching {payload.MatchNumber} has already been submitted."
                    );


                payload.Status = "PENDING";

                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "INVOICE_MATCHING",
                    entityId: payload.Id,
                    status: "SUBMITTED",
                    action: "SUBMIT",
                    remark: $"Invoice Matching with number {payload.MatchNumber} has been submitted by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );



                // SAVE ONCE
                await _context.SaveChangesAsync();


                await _context.Database.ExecuteSqlRawAsync(
                    "SELECT fn_workflow_create(@module, @id, @userId, @remark)",
                    new NpgsqlParameter("module", "INVOICE_MATCHING"),
                    new NpgsqlParameter("id", payload.Id),
                    new NpgsqlParameter("userId", dbUserId),
                    new NpgsqlParameter("remark", dto.Remark)
                );


                // Clear cache
                await _cacheService.DeleteByPrefixAsync("invoice_matching:list:*");
            });

            return await GetByIdAsync(id);


        }

        public async Task<InvoiceMatchingHeaderReadDto> ApproveStatusAsync(int id, InvoiceMatchingHeaderStatusDto dto)
        {


            await ExecuteInTransactionAsync(async () =>
            {

                var userId = _currentUserService.UserId ?? null; // get authenticated user as int
                                                                 // This will hold the internal DB ID (int) if found.
                var userMaster = await _context.UserMasters
                   .Where(u => u.EmployeeId == userId)
                   .Select(u => new
                   {
                       u.Id,
                       u.EmployeeId,
                       u.Username
                   })
                   .FirstOrDefaultAsync();

                if (userMaster == null)
                {
                    throw new ValidationException($"Employee {userId} not found.");
                }

                int dbUserId = userMaster.Id;


                // 1️⃣ Load header WITH details
                var payload = await _context.InvoiceMatchingHeaders
                    .Include(x => x.InvoiceMatchingInvoices)
                    .Include(x => x.InvoiceMatchingProformaInvoices)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new KeyNotFoundException($"Invoice Matching with ID {id} not found");


                if (payload.Status != "PENDING")
                    throw new ValidationException(
                        $"Invoice Matching {payload.MatchNumber} has already been completed."
                    );


                payload.Status = "COMPLETED_MATCHING";

                var datetime = DateTime.UtcNow.AddHours(7);
                payload.MatchedDate = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);


                var grIds = payload.InvoiceMatchingProformaInvoices.Select(x => x.GrId).ToList();

                var grs = await _context.GoodReceivingHeaders.Where(x => grIds.Contains(x.Id)).ToListAsync();

                //update all good receiving to completed matching
                foreach(var impi in payload.InvoiceMatchingProformaInvoices.Where(x => x.Type == "PFI"))
                {

                    var gr = grs.FirstOrDefault(x => x.Id == impi.GrId);
                    
                    if(gr != null)
                    {
                        if(gr.Status != "COMPLETED_RECEIVED")
                        {
                            throw new ValidationException(
                               $"Invalid Goods Receiving status for '{gr.GrNumber}'. Expected status: COMPLETED_RECEIVED."
                           );

                        }

                        gr.Status = "COMPLETED_MATCHING";
                        gr.CompletedMatchingByUserId = dbUserId;

                    }

                    
                }


                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "INVOICE_MATCHING",
                    entityId: payload.Id,
                    status: "COMPLETED_MATCHING",
                    action: "APPROVE",
                    remark: $"Invoice Matching {payload.MatchNumber} has been approved by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                );

                await _context.SaveChangesAsync();

                await _cacheService.DeleteByPrefixAsync("invoice_matching:list:*");

                // 2️⃣ Call workflow approve
                //bool isFinal;
                //await using (var command = _context.Database.GetDbConnection().CreateCommand())
                //{
                //    command.CommandText = "SELECT fn_workflow_approve(@module, @id, @userId, @remark)";
                //    command.Parameters.Add(new NpgsqlParameter("module", "INVOICE_MATCHING"));
                //    command.Parameters.Add(new NpgsqlParameter("id", id));
                //    command.Parameters.Add(new NpgsqlParameter("userId", dbUserId));
                //    command.Parameters.Add(new NpgsqlParameter("remark", dto.Remark));
                //    if (command.Connection.State != ConnectionState.Open)
                //        await command.Connection.OpenAsync();

                //    isFinal = (bool)await command.ExecuteScalarAsync();
                //}

                //// 3️⃣ NOT FINAL → STOP HERE
                //if (!isFinal)
                //{
                //    await WorkflowHistoryHelper.AddAsync(
                //        _context,
                //        _httpContextAccessor,
                //        entityType: "INVOICE_MATCHING",
                //        entityId: payload.Id,
                //        status: "SUBMITTED",
                //        action: "APPROVE",
                //        remark: $"Invoice Matching {payload.MatchNumber} has been approved by {userMaster.Username} (step approval){(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                //    );

                //    await _context.SaveChangesAsync();

                //}

                //if (isFinal)
                //{




                //}

                // Clear cache
            });

            return await GetByIdAsync(id);


        }

        public async Task<InvoiceMatchingHeaderReadDto> RejectStatusAsync(int id, InvoiceMatchingHeaderStatusDto dto)
        {

            await ExecuteInTransactionAsync(async () =>
            {
                var userId = _currentUserService.UserId ?? null; // get authenticated user as int
                var userMaster = await _context.UserMasters
                   .Where(u => u.EmployeeId == userId)
                   .Select(u => new
                   {
                       u.Id,
                       u.EmployeeId,
                       u.Username
                   })
                   .FirstOrDefaultAsync();

                if (userMaster == null)
                {
                    throw new ValidationException($"Employee {userId} not found.");
                }

                int dbUserId = userMaster.Id;


                // 1️⃣ Load header WITH details
                var payload = await _context.InvoiceMatchingHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);


                if (payload == null)
                    throw new KeyNotFoundException($"Invoice Matching with ID {id} not found");


                if (payload.Status != "SUBMITTED")
                    throw new ValidationException(
                        $"Invoice Matching {payload.MatchNumber} has already been completed or has not been submitted yet."
                    );

                payload.Status = "REJECTED";

                await using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "SELECT fn_workflow_reject(@module, @id, @userId, @remark)";
                    command.Parameters.Add(new NpgsqlParameter("module", "INVOICE_MATCHING"));
                    command.Parameters.Add(new NpgsqlParameter("id", id));
                    command.Parameters.Add(new NpgsqlParameter("userId", dbUserId));
                    command.Parameters.Add(new NpgsqlParameter("remark", dto.Remark));

                    if (command.Connection.State != ConnectionState.Open)
                        await command.Connection.OpenAsync();

                    await command.ExecuteScalarAsync(); // returns TRUE, not needed
                }

                await WorkflowHistoryHelper.AddAsync(
                   _context,
                    _httpContextAccessor,
                    entityType: "INVOICE_MATCHING",
                    entityId: payload.Id,
                    status: "REJECTED",
                    action: "REJECT",
                    remark: $"Invoice Matching {payload.MatchNumber} has been rejected by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"

                );

                // SAVE ONCE
                await _context.SaveChangesAsync();

                // Clear cache
                await _cacheService.DeleteByPrefixAsync("invoice_matching:list:*");
            });

            return await GetByIdAsync(id);


        }

    }
}

