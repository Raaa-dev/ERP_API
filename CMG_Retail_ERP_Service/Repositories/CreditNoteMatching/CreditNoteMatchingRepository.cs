using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto;

using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using TL;
using CMG_Retail_ERP_Service.Repositories.CreditNoteMatching;
using CMG_Retail_ERP_Service.Repositories.CreditNoteMatching.Dto;


namespace CMG_Retail_ERP_Service.Repositories.CreditNoteMatching
{
    public class CreditNoteMatchingRepository : BaseRepository, ICreditNoteMatchingRepository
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

        public CreditNoteMatchingRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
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

        private string CreateCacheKey(
            string? search,
            PaginationFilter pageFilter,
            CreditNoteMatchingFilterDto filter,
            string userId
        )
        {
            var input = JsonSerializer.Serialize(new
            {
                userId, // 🔥 USER-AWARE CACHE
                pageFilter.PageNo,
                pageFilter.PageSize,
                search = search?.ToLower(),
                filter
            });

            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

            return $"credit_note_matching:list:{Convert.ToHexString(hashBytes)}";
        }



        public async Task<PagedResponse<IEnumerable<CreditNoteMatchingReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, CreditNoteMatchingFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            var userId = _currentUserService.UserId ?? "anonymous";

            string cacheKey = CreateCacheKey(search, pageFilter, filter, userId);

            try
            {

                var cachedResponse = await _cacheService
                       .GetObjectAsync<PagedResponse<IEnumerable<CreditNoteMatchingReadDto>>>(cacheKey);

                if (cachedResponse != null)
                    return cachedResponse;

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.CreditNoteMatchingHeaders
                    .Include(x => x.Company)
                    .Include(x => x.Store)
                    .Include(x => x.GoodReturnCollection)
                        .ThenInclude(x => x.GoodReturn)
                            .ThenInclude(x => x.Supplier)
                    .Include(x => x.GoodReturnCollection)
                        .ThenInclude(x => x.GoodReturn)
                            .ThenInclude(x => x.SupplierContract)
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.ApprovedByUser)
                    .AsQueryable();

                // --- Original Filtering Logic ---
                //if (!string.IsNullOrEmpty(search))
                //{
                //    var val = search.ToLower();
                //    queryable = queryable.Where(x => (x.ReturnNumber).ToLower().Contains(val));
                //}

                if (filter.GoodReturnId != null)
                {
                    queryable = queryable.Where(x => x.GoodReturnId == filter.GoodReturnId);
                }


                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.DocumentNumber != null)
                {
                    queryable = queryable.Where(x => x.DocumentNumber == filter.DocumentNumber);
                }



                if (filter.DocumentDate != null)
                {
                    queryable = queryable.Where(x => x.DocumentDate == filter.DocumentDate);
                }

                if (filter.DocumentReceivedDate != null)
                {
                    queryable = queryable.Where(x => x.DocumentReceivedDate == filter.DocumentReceivedDate);
                }

                if (!string.IsNullOrWhiteSpace(filter.ReturnNumber))
                {
                    var returnNumber = filter.ReturnNumber.ToLower();

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.ReturnNumber.ToLower().Contains(returnNumber)
                    );
                }

                if (filter.SupplierId != null)
                {

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.SupplierId == filter.SupplierId
                    );
                }

                if (filter.SupplierContractId != null)
                {

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.SupplierContractId == filter.SupplierContractId
                    );
                }


                if (filter.StoreId != null)
                {

                    queryable = queryable.Where(x => x.StoreId == filter.StoreId);
                }



                if (filter.GoodReturnId != null)
                {
                    queryable = queryable.Where(x => x.GoodReturnId == filter.GoodReturnId);
                }


             

                if (filter.DivisionId != null)
                {

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.DivisionId == filter.DivisionId
                    );
                }

                if (filter.CompanyId != null)
                {

                    queryable = queryable.Where(x => x.CompanyId == filter.CompanyId);
                }

                if (filter.ReasonCodeId != null)
                {

                    queryable = queryable.Where(x =>
                        x.GoodReturn != null &&
                        x.GoodReturn.ReasonCodeId == filter.ReasonCodeId
                    );
                }

                if (filter.CreatedById != null)
                {

                    queryable = queryable.Where(x => x.CreatedByUserId == filter.CreatedById
                    );
                }

                if (filter.CollectedByUserId != null)
                {
                    queryable = queryable.Where(x =>
                                          x.GoodReturn != null &&
                                          x.GoodReturn.CollectedByUserId == filter.CollectedByUserId
                                      );
                }

                if (filter.CollectedDateStart.HasValue || filter.CollectedDateEnd.HasValue)
                {
                    var start = filter.CollectedDateStart?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.CollectedDateEnd?
                        .ToDateTime(TimeOnly.MaxValue);

                    queryable = queryable.Where(x =>
                        (!start.HasValue || x.GoodReturn.CollectedDate >= start) &&
                        (!end.HasValue || x.GoodReturn.CollectedDate <= end)
                    );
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



                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<CreditNoteMatchingReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<CreditNoteMatchingReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<CreditNoteMatchingReadDto> GetByIdAsync(int id)
        {
            var readDto = new CreditNoteMatchingReadDto();

            var histories = await _context.WorkflowStatusHistories
                    .Include(x => x.CreatedByUser)
                    .Where(x => x.EntityType == "CREDIT_NOTE"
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

            var entity = await _context.CreditNoteMatchingHeaders
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(x => x.CreatedByUser)
                    .Include(x => x.ApprovedByUser)
                    .Include(x => x.GoodReturn)
                        .ThenInclude(x => x.GoodsReturnDetails)
                            .ThenInclude(x => x.Item)
                                .ThenInclude(x => x.Uom)
                    .Include(x => x.Company)
                    .Include(x => x.Store)
                    .Include(x => x.GoodReturnCollection)
                        .ThenInclude(x => x.GoodReturn)
                            .ThenInclude(x => x.Supplier)
                    .Include(x => x.GoodReturnCollection)
                        .ThenInclude(x => x.GoodReturn)
                            .ThenInclude(x => x.SupplierContract)
                    .Include(x => x.GoodReturnCollection)
                        .ThenInclude(x => x.GoodsReturnCollectionDetails)

                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Credit Note with ID {id} not found.");
            }

            try
            {
                // 2. Map the Entity to the DTO
                readDto = _mapper.Map<CreditNoteMatchingReadDto>(entity);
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
        private async Task ValidateCreateDto(CreditNoteMatchingWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.GoodsReturnCollectionHeaders.AnyAsync(x => x.Id == dto.GoodReturnCollectionId))
                throw new NotFoundException($"Good Return with ID {dto.GoodReturnCollectionId} not found.");


            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");




        }



        public async Task<CreditNoteMatchingReadDto> CreateAsync(CreditNoteMatchingWriteDto dto)
        {
            await ValidateCreateDto(dto);

            try
            {
                var payload = _mapper.Map<Models.CreditNoteMatchingHeader>(dto);


                // Map DTO → entity

                await ExecuteInTransactionAsync(async () =>
                {

                    var store = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.StoreId);

                    if(store != null)
                    {
                        payload.CompanyId = store.CompanyId;
                    }

                    var goodReturnCollection = await _context.GoodsReturnCollectionHeaders.FirstOrDefaultAsync(x => x.Id == dto.GoodReturnCollectionId);


                    if (goodReturnCollection != null)
                    {
                        payload.GoodReturnId = goodReturnCollection.GoodReturnId;
                    }

                    // Add header, EF tracks it but does not save yet
                    _context.CreditNoteMatchingHeaders.Add(payload);


                    // Save everything at once
                    await _context.SaveChangesAsync();

                    // Clear cache & optionally cache the entity
                    await _cacheService.DeleteByPrefixAsync("credit_note_matching:list:*");

                });

                //
                // ============================================
                // 8. RETURN CREATED DETAIL
                // ============================================
                //
                return await GetByIdAsync(payload.Id);

            }
            catch (Exception e)
            {

                throw;

            }


        }




        private async Task ValidateUpdateDto(int id, CreditNoteMatchingUpdateDto dto)
        {

            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================

            if (!await _context.GoodsReturnCollectionHeaders.AnyAsync(x => x.Id == dto.GoodReturnCollectionId))
                throw new NotFoundException($"Good Return with ID {dto.GoodReturnCollectionId} not found.");

            if (!await _context.StoreMasters.AnyAsync(x => x.Id == dto.StoreId))
                throw new NotFoundException($"Store with ID {dto.StoreId} not found.");


        }

        public async Task<CreditNoteMatchingReadDto> UpdateAsync(int id, CreditNoteMatchingUpdateDto dto)
        {
            await ValidateUpdateDto(id, dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1️⃣ Load header WITH details
                var payload = await _context.CreditNoteMatchingHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

             

                if (payload == null)
                    throw new NotFoundException($"Credit Note with ID {id} not found");


                var store = await _context.StoreMasters.FirstOrDefaultAsync(x => x.Id == dto.StoreId);

                if (store != null)
                {
                    payload.CompanyId = store.CompanyId;
                }

                // 2️⃣ Map HEADER ONLY
                _mapper.Map(dto, payload);


             
                // ============================
                // 6️⃣ SAVE ONCE
                // ============================
                await _context.SaveChangesAsync();

                // 7️⃣ Clear cache
                await _cacheService.DeleteByPrefixAsync("credit_note_matching:list:*");
            });

            return await GetByIdAsync(id);
        }


        public async Task<CreditNoteMatchingReadDto> UpdateStatusAsync(int id, CreditNoteMatchingStatusUpdateDto dto)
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
                var payload = await _context.CreditNoteMatchingHeaders
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (payload == null)
                    throw new NotFoundException($"Credit Note with ID {id} not found");

                var goodReturn = await _context.GoodsReturnHeaders.FirstOrDefaultAsync(x => x.Id == payload.GoodReturnId);

                if (goodReturn == null)
                    throw new NotFoundException($"Good Return with ID {payload.GoodReturnId} not found.");

                if (goodReturn.Status != "COLLECTED")
                {
                    throw new ValidationException("Only goods returns with status 'COLLECTED' can be processed.");

                }

                if (payload.Status != "DRAFTED")
                {
                    throw new ValidationException(
                        $"Credit Note with Good Return {goodReturn.ReturnNumber} has already been updated.");
                }

                var goodReturnCollection = await _context.GoodsReturnCollectionHeaders.FirstOrDefaultAsync(x => x.Id == payload.GoodReturnCollectionId);

                if (goodReturnCollection == null)
                    throw new NotFoundException($"Good Return Collection with ID {payload.GoodReturnCollectionId} not found.");



                if (goodReturnCollection.TotalAmtInclTax != payload.Amount)
                {
                    throw new ValidationException(
                        $"Amount mismatch. Expected {goodReturnCollection.TotalAmtInclTax}, but received {payload.Amount}."
                    );
                }

              



                payload.Status = "UPDATED";

                var datetime = DateTime.UtcNow.AddHours(7);
                payload.ApprovedDate = DateTime.SpecifyKind(datetime, DateTimeKind.Unspecified);

                payload.ApprovedByUserId = dbUserId;


                await WorkflowHistoryHelper.AddAsync(
                    _context,
                    _httpContextAccessor,
                    entityType: "CREDIT_NOTE",
                    entityId: payload.Id,
                    status: "UPDATED",
                    action: "APPROVE",
                    remark: $"Credit Note with Good Return {goodReturn.ReturnNumber} has been approved by {userMaster.Username}{(string.IsNullOrWhiteSpace(dto.Remark) ? "" : $". with remark: {dto.Remark}")}"
                );



                // SAVE ONCE
                await _context.SaveChangesAsync();


                await _cacheService.DeleteByPrefixAsync("credit_note_matching:list:*");

                // Clear cache
            });

            return await GetByIdAsync(id);


        }



    }
}

