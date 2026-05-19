using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto;
using CMG_Retail_ERP_Service.Services;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice
{
    public class CustomerSpecialPriceRepository
        : BaseRepository, ICustomerSpecialPriceRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly ICurrentUserService _currentUserService;
        protected override DbContext Context => _context;

        public CustomerSpecialPriceRepository(
            RetailErpContext context,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IUriRepository uriRepository,
            IRedisCacheService cacheService,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _currentUserService = currentUserService;
        }

        private string CreateCacheKey(string? search, PaginationFilter pageFilter)
        {
            var input = $"customer-special-price:{pageFilter.PageNo}:{pageFilter.PageSize}|{search}";
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "customerspecialprice:list:" + Convert.ToHexString(hashBytes);
        }

        // --------------------------------------------------
        // LIST
        // --------------------------------------------------
        public async Task<PagedResponse<IEnumerable<CustomerSpecialPriceReadDto>>>
            GetAllAsync(string? search, PaginationFilter pageFilter)
        {
            var cacheKey = CreateCacheKey(search, pageFilter);
            var cached = await _cacheService
                .GetObjectAsync<PagedResponse<IEnumerable<CustomerSpecialPriceReadDto>>>(cacheKey);

            if (cached != null)
                return cached;

            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

            var queryable = _context.CustomerSpecialPriceHeaders
                .AsNoTracking()
                .Include(x=>x.Customer)
                .Include(x=>x.CreatedByUser)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                queryable = queryable.Where(x =>
                    x.RuleDescription.Contains(search));
            }

            var totalRecord = await queryable.CountAsync();

            var headers = await queryable
                .OrderByDescending(x => x.Id)
                .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                .Take(pageFilter.PageSize)
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<CustomerSpecialPriceReadDto>>(headers);

            var pagedResponse = PaginationHelper.CreatePagedResponse(
                result, pageFilter, totalRecord, _uriRepository, route ?? "");

            await _cacheService.SetObjectAsync(
                cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

            return pagedResponse;
        }

        // --------------------------------------------------
        // GET BY ID (WITH DETAILS + CURRENT PRICE)
        // --------------------------------------------------
        public async Task<CustomerSpecialPriceReadDto> GetByIdAsync(int id)
        {
            // 1. Load header
            var header = await _context.CustomerSpecialPriceHeaders
                .Include(x => x.Customer)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (header == null)
                throw new NotFoundException($"Rule {id} not found");

            // 2. Load details (MANUAL projection)
            var details = await _context.CustomerSpecialPriceDetails
                .Where(d => d.CustomerSpecialPriceId == id)
                .Include(d => d.ItemStore)
                .ThenInclude(s => s.Item)
                .ThenInclude(i => i.Uom)
                .Include(d => d.ItemStore.Item)
                .ThenInclude(i => i.OutletPrice)
                .Select(d => new CustomerSpecialPriceDetailReadDto
                {
                    Id = d.Id,
                    ItemId = d.ItemStore.Item.Id,
                    CustomerSpecialPriceId = d.CustomerSpecialPriceId,
                    ItemStoreMapId = d.ItemStoreId,
                    ItemCode = d.ItemStore.Item.ItemCode,
                    ItemDescription = d.ItemStore.Item.ItemDescriptionEn,
                    Uom = d.ItemStore.Item.Uom.UomCode,
                    CurrentPrice = d.ItemStore.Item.OutletPrice != null
                        ? d.ItemStore.Item.OutletPrice.SellPrice
                        : 0,
                    NewPrice = d.NewPrice
                })
                .AsNoTracking()
                .ToListAsync();

            // 3. Map header
            var result = _mapper.Map<CustomerSpecialPriceReadDto>(header);

            // 4. Attach details
            result.Items = details;
            return result;
        }


        // --------------------------------------------------
        // CREATE
        // --------------------------------------------------
        public async Task<CustomerSpecialPriceReadDto> CreateAsync(
            CustomerSpecialPriceWriteDto dto)
        {
            var entity = _mapper.Map<CustomerSpecialPriceHeader>(dto);

            await ExecuteInTransactionAsync(async () =>
            {
                // 1. Save header
                await _context.CustomerSpecialPriceHeaders.AddAsync(entity);
                await _context.SaveChangesAsync();

                // 2. Save detail items if any
                if (dto.Items != null && dto.Items.Any())
                {
                    var details = dto.Items.Select(i => new CustomerSpecialPriceDetail
                    {
                        CustomerSpecialPriceId = entity.Id,
                        ItemStoreId = i.ItemStoreId,
                        NewPrice = i.NewPrice,
                        CurrentPrice = i.CurrentPrice
                    }).ToList();

                    await _context.CustomerSpecialPriceDetails.AddRangeAsync(details);
                    await _context.SaveChangesAsync();
                }

                // 3. Clear cache
                const string cachePrefix = "customerspecialprice:list:*";
                await _cacheService.DeleteByPrefixAsync(cachePrefix);
            });

            return await GetByIdAsync(entity.Id);
        }
        //public async Task<CustomerSpecialPriceReadDto> CreateFromImportAsync(CustomerSpecialPriceWriteDto dto)
        //{


        //    var entity = _mapper.Map<CustomerSpecialPriceHeader>(dto);

        //    var userId = _currentUserService.UserId ?? null;
        //    var userMaster = await _context.UserMasters
        //        .Where(u => u.EmployeeId == userId)
        //        .Select(u => new { u.Id, u.EmployeeId, u.Username })
        //        .FirstOrDefaultAsync();

        //    entity.CreatedByUserId = userMaster.Id;
        //    entity.CreatedAt = DateTime.Now;

        //    entity.CustomerSpecialPriceDetails = new List<CustomerSpecialPriceDetail>();

        //    try { 
        //    await ExecuteInTransactionAsync(async () =>
        //    {
        //        // 1. Resolve ItemCode -> ALL ItemStore records across all stores FIRST
        //        if (dto.Items != null && dto.Items.Any())
        //        {
        //            var itemCodes = dto.Items
        //                .Where(i => !string.IsNullOrEmpty(i.ItemCode))
        //                .Select(i => i.ItemCode!)
        //                .Distinct()
        //                .ToList();

        //            var itemStoreList = await _context.ItemStoreMaps
        //                .Where(x => itemCodes.Contains(x.Item.ItemCode))
        //                .Select(s => new
        //                {
        //                    s.Item.ItemCode,
        //                    s.Id,
        //                    s.Item.WholesalePrice.SellPrice
        //                })
        //                .ToListAsync();

        //            var itemStoreMap = itemStoreList
        //                .GroupBy(x => x.ItemCode)
        //                .ToDictionary(g => g.Key, g => g.ToList());

        //            foreach (var i in dto.Items)
        //            {
        //                if (string.IsNullOrEmpty(i.ItemCode)) continue;

        //                if (!itemStoreMap.TryGetValue(i.ItemCode, out var storeEntries))
        //                {
        //                    Console.WriteLine($"ItemCode '{i.ItemCode}' not found in any store, skipping.");
        //                    continue;
        //                }

        //                foreach (var store in storeEntries)
        //                {
        //                    var margin = store.SellPrice > 0
        //                        ? Math.Round((i.NewPrice - store.SellPrice) / store.SellPrice * 100, 2)
        //                        : 0;

        //                    // Add directly to entity.CustomerSpecialPriceDetails
        //                    entity.CustomerSpecialPriceDetails.Add(new CustomerSpecialPriceDetail
        //                    {
        //                        ItemStoreId = store.Id,
        //                        NewPrice = i.NewPrice,
        //                        CurrentPrice = store.SellPrice,
        //                        Margin = margin
        //                        // CustomerSpecialPriceId not needed — EF sets it automatically via navigation
        //                    });
        //                }
        //            }
        //        }
        //        try
        //        {
        //            entity.IsActive = true;
        //            entity.EffectiveStartDate = DateTime.SpecifyKind(entity.EffectiveStartDate, DateTimeKind.Unspecified);
        //            entity.EffectiveEndDate = entity.EffectiveEndDate.HasValue
        //                ? DateTime.SpecifyKind(entity.EffectiveEndDate.Value, DateTimeKind.Unspecified)
        //                : null;
        //            // 2. Save header + details together in one shot
        //            await _context.CustomerSpecialPriceHeaders.AddAsync(entity);
        //            await _context.SaveChangesAsync(); // EF handles the FK automatically
        //        }
        //        catch (DbUpdateException ex)
        //        {
        //            var EX = ex.Message;
        //            throw new ValidationException(EX);
        //        }

        //        // 3. Clear cache
        //        const string cachePrefix = "customerspecialprice:list:*";
        //        await _cacheService.DeleteByPrefixAsync(cachePrefix);
        //    });
        //    }
        //    catch (PostgresException ex)
        //    {
        //        var message = ex.MessageText;
        //        throw new ValidationException(message);

        //    }
        //    return await GetByIdAsync(entity.Id);
        //}



        public async Task<CustomerSpecialPriceImportResultDto> CreateFromImportAsync(
           CustomerSpecialPriceWriteDto dto, string fileName)
        {
            var entity = _mapper.Map<CustomerSpecialPriceHeader>(dto);
            entity.CustomerSpecialPriceDetails = new List<CustomerSpecialPriceDetail>();

            var userId = _currentUserService.UserId;
            var userMaster = await _context.UserMasters
                .Where(u => u.EmployeeId == userId)
                .Select(u => new { u.Id, u.EmployeeId, u.Username })
                .FirstOrDefaultAsync();

            if (userMaster == null)
                throw new ValidationException("Current user not found.");

            var importLog = new CustomerSpecialPriceImportLog
            {
                FileName = fileName,
                ImportedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified),
                ImportedByUserId = userMaster.Id,
                PriceType = dto.PriceType,
                TotalRows = dto.Items?.Count ?? 0,
                Status = "PROCESSING",
                CustomerSpecialPriceImportLogDetails = new List<CustomerSpecialPriceImportLogDetail>()
            };

            await ExecuteInTransactionAsync(async () =>
            {
                // 1. Resolve ItemCodes
                var itemCodes = dto.Items
                    .Where(i => !string.IsNullOrEmpty(i.ItemCode))
                    .Select(i => i.ItemCode!)
                    .Distinct()
                    .ToList();

                var itemStoreList = await _context.ItemStoreMaps
                    .Where(x => itemCodes.Contains(x.Item.ItemCode))
                    .Select(s => new { s.Item.ItemCode, s.Id, s.Item.WholesalePrice.SellPrice })
                    .ToListAsync();

                var itemStoreMap = itemStoreList
                    .GroupBy(x => x.ItemCode)
                    .ToDictionary(g => g.Key, g => g.ToList());

                // 2. Build entity details first (no log details yet)
                var failedRows = new List<(int RowNumber, string? ItemCode, decimal NewPrice, string Error)>();
                var successRows = new List<(int RowNumber, string ItemCode, decimal NewPrice)>();

                int rowNumber = 1;

                foreach (var i in dto.Items)
                {
                    if (string.IsNullOrEmpty(i.ItemCode))
                    {
                        failedRows.Add((rowNumber, i.ItemCode, i.NewPrice, "ItemCode is empty"));
                        rowNumber++;
                        continue;
                    }

                    if (!itemStoreMap.TryGetValue(i.ItemCode, out var storeEntries))
                    {
                        failedRows.Add((rowNumber, i.ItemCode, i.NewPrice, $"ItemCode '{i.ItemCode}' not found in any store"));
                        rowNumber++;
                        continue;
                    }

                    foreach (var store in storeEntries)
                    {
                        var margin = store.SellPrice > 0
                            ? Math.Round((i.NewPrice - store.SellPrice) / store.SellPrice * 100, 2)
                            : 0;

                        entity.CustomerSpecialPriceDetails.Add(new CustomerSpecialPriceDetail
                        {
                            ItemStoreId = store.Id,
                            NewPrice = i.NewPrice,
                            CurrentPrice = store.SellPrice,
                            Margin = margin
                        });
                    }

                    successRows.Add((rowNumber, i.ItemCode, i.NewPrice));
                    rowNumber++;
                }

                entity.EffectiveStartDate = DateTime.SpecifyKind(entity.EffectiveStartDate, DateTimeKind.Unspecified);
                entity.EffectiveEndDate = entity.EffectiveEndDate.HasValue
                    ? DateTime.SpecifyKind(entity.EffectiveEndDate.Value, DateTimeKind.Unspecified)
                    : null;

                // 3. FIRST save — header + details → gets real IDs
                try
                {
                    await _context.CustomerSpecialPriceHeaders.AddAsync(entity);
                    await _context.SaveChangesAsync(); // ← entity.CustomerSpecialPriceDetails[x].Id now has real values
                }
                catch (DbUpdateException ex)
                {
                    throw new ValidationException(ex.InnerException?.Message ?? ex.Message);
                }

                // 4. Now build import log details WITH real CustomerSpecialPriceDetailId
                foreach (var row in failedRows)
                {
                    importLog.CustomerSpecialPriceImportLogDetails.Add(new CustomerSpecialPriceImportLogDetail
                    {
                        RowNumber = row.RowNumber,
                        ItemCode = row.ItemCode,
                        NewPrice = row.NewPrice,
                        Status = "FAILED",
                        ErrorMessage = row.Error,
                        CustomerSpecialPriceDetailId = null
                    });
                }

                foreach (var row in successRows)
                {
                    // Now entity.CustomerSpecialPriceDetails has real Ids
                    var savedDetail = entity.CustomerSpecialPriceDetails
                        .FirstOrDefault(d => d.ItemStoreId == itemStoreMap[row.ItemCode].First().Id);

                    importLog.CustomerSpecialPriceImportLogDetails.Add(new CustomerSpecialPriceImportLogDetail
                    {
                        RowNumber = row.RowNumber,
                        ItemCode = row.ItemCode,
                        NewPrice = row.NewPrice,
                        Status = "SUCCESS",
                        ErrorMessage = null,
                        CustomerSpecialPriceDetailId = savedDetail?.Id  // ✅ real Id now
                    });
                }

                // 5. Update log summary
                importLog.SuccessCount = successRows.Count;
                importLog.FailedCount = failedRows.Count;
                importLog.Status = failedRows.Count == 0 ? "SUCCESS"
                                       : successRows.Count == 0 ? "FAILED"
                                       : "PARTIAL_SUCCESS";

                // 6. SECOND save — import log + log details
                try
                {
                    await _context.CustomerSpecialPriceImportLogs.AddAsync(importLog);
                    await _context.SaveChangesAsync(); // ← saves log with correct detail Ids
                }
                catch (DbUpdateException ex)
                {
                    throw new ValidationException(ex.InnerException?.Message ?? ex.Message);
                }

                // 7. Clear cache
                const string cachePrefix = "importcustomerspecialprice:list:*";
                await _cacheService.DeleteByPrefixAsync(cachePrefix);
            });

            // 8. Return result
            return new CustomerSpecialPriceImportResultDto
            {
                ImportLogId = importLog.Id,
                TotalRows = importLog.TotalRows,
                SuccessCount = importLog.SuccessCount,
                FailedCount = importLog.FailedCount,
                Status = importLog.Status,
                PriceType = dto.PriceType,
                SuccessList = importLog.CustomerSpecialPriceImportLogDetails
                    .Where(d => d.Status == "SUCCESS")
                    .Select(d => new ImportSuccessItemDto
                    {
                        RowNumber = d.RowNumber,
                        ItemCode = d.ItemCode,
                        NewPrice = d.NewPrice ?? 0
                    }).ToList(),
                FailedList = importLog.CustomerSpecialPriceImportLogDetails
                    .Where(d => d.Status == "FAILED")
                    .Select(d => new ImportFailedItemDto
                    {
                        RowNumber = d.RowNumber,
                        ItemCode = d.ItemCode,
                        NewPrice = d.NewPrice,
                        ErrorMessage = d.ErrorMessage
                    }).ToList()
            };
        }

        // --------------------------------------------------
        // UPDATE
        // --------------------------------------------------
        public async Task<CustomerSpecialPriceReadDto> UpdateAsync(
            int id, CustomerSpecialPriceUpdateDto dto)
        {
            await ExecuteInTransactionAsync(async () =>
            {
                // 1️ Load header WITH details
                var entity = await _context.CustomerSpecialPriceHeaders
                    .Include(h => h.CustomerSpecialPriceDetails)
                    .ThenInclude(h => h.ItemStore.Item)
                    .FirstOrDefaultAsync(h => h.Id == id);
            
                if (entity == null)
                    throw new NotFoundException($"Customer Special Price with ID {id} not found.");
          
                _mapper.Map(dto, entity);
          
                // 3️ Validate DTO items
                if (dto.Items == null || !dto.Items.Any())
                    throw new ValidationException("At least one item is required.");

                var itemStoreIds = await _context.ItemStoreMaps
                .Where(x => entity.CustomerSpecialPriceDetails.Select(i => i.ItemStore.Item.Id).Contains(x.ItemId))
                .Select(x => new { x.ItemId, x.Id })
                .ToListAsync();


                // 6️ Update existing or add new details
                foreach (var dtoItem in dto.Items)
                {
                    var storeMaps = itemStoreIds
                        .Where(x => x.ItemId == dtoItem.ItemId)
                        .ToList();

                    foreach (var store in storeMaps)
                    {
                        var existing = entity.CustomerSpecialPriceDetails
                            .FirstOrDefault(d =>
                                d.CustomerSpecialPriceId == entity.Id &&
                                d.ItemStoreId == store.Id);

                        if (existing != null)
                        {
                            existing.NewPrice = dtoItem.NewPrice;
                        }
                        else
                        {
                            entity.CustomerSpecialPriceDetails.Add(new CustomerSpecialPriceDetail
                            {
                                CustomerSpecialPriceId = entity.Id,
                                ItemStoreId = store.Id,
                                NewPrice = dtoItem.NewPrice
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();
                await _cacheService.DeleteByPrefixAsync("customerspecialprice:list:*");
            });
            return await GetByIdAsync(id);
        }
        
        
        
        public async Task UpdateStatusByBatch(CustomerSpecialPriceUpdateStatusBatchDto dto)
        {
            await ExecuteInTransactionAsync(async () =>
            {
                // 1. Validate the incoming request
                if (dto.IdList == null || !dto.IdList.Any())
                {
                    throw new ValidationException("At least one header ID is required.");
                }

                // 2. Load all headers for the provided IDs
                var headers = await _context.CustomerSpecialPriceHeaders
                    .Where(h => dto.IdList.Contains(h.Id))
                    .ToListAsync();

                // 3. Check if all requested headers were found
                if (headers.Count != dto.IdList.Count)
                {
                    var foundIds = headers.Select(h => h.Id).ToHashSet();
                    var missingIds = dto.IdList.Except(foundIds);
                    throw new NotFoundException($"Customer Special Price Headers not found for IDs: {string.Join(", ", missingIds)}");
                }

                // 4. Update the IsActive status for all loaded headers
                foreach (var header in headers)
                {
                    header.IsActive = dto.IsActive;
                }

                // 5. Save changes to the database
                await _context.SaveChangesAsync();

                // 6. Clear relevant cache entries
                await _cacheService.DeleteByPrefixAsync("customerspecialprice:list:*");
            });

            // Note: The return type is still a single DTO.
            // You may want to change this to return a list if updating multiple headers.
            // For now, returning the first updated header's data for compatibility.
            if (dto.IdList == null || !dto.IdList.Any())
            {
                // This should not happen due to the validation above, but is kept as a safety check.
                throw new ValidationException("Cannot retrieve result for an empty ID list.");
            }

        }


        private string CreateCacheKeyForImportCustomer(string? search, PaginationFilter pageFilter)
        {
            var input = $"import-customer-special-price:{pageFilter.PageNo}:{pageFilter.PageSize}|{search}";
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return "importcustomerspecialprice:list:" + Convert.ToHexString(hashBytes);
        }


        public async Task<PagedResponse<IEnumerable<CustomerSpecialPriceImportLogReadDto>>>
            GetAllImportCustomerSpecialPriceAsync(string? search, PaginationFilter pageFilter)
        {
            var cacheKey = CreateCacheKeyForImportCustomer(search, pageFilter);
            var cached = await _cacheService
                .GetObjectAsync<PagedResponse<IEnumerable<CustomerSpecialPriceImportLogReadDto>>>(cacheKey);

            if (cached != null)
                return cached;

            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

            var queryable = _context.CustomerSpecialPriceImportLogs
                .Include(x=>x.ImportedByUser)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                queryable = queryable.Where(x =>
                    x.FileName.Contains(search));
            }

            var totalRecord = await queryable.CountAsync();

            var headers = await queryable
                .OrderByDescending(x => x.Id)
                .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                .Take(pageFilter.PageSize)
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<CustomerSpecialPriceImportLogReadDto>>(headers);

            var pagedResponse = PaginationHelper.CreatePagedResponse(
                result, pageFilter, totalRecord, _uriRepository, route ?? "");

            await _cacheService.SetObjectAsync(
                cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

            return pagedResponse;
        }



        public async Task<CustomerSpecialPriceDetailReadDto> CheckCustomerById(int cusid, int itemid)
        {
            var entity = await _context.CustomerSpecialPriceDetails
            .Include(d => d.CustomerSpecialPrice)
            .Include(x=>x.ItemStore.Item)
            .Where(d =>
                d.ItemStore.Item.Id == itemid &&
                d.CustomerSpecialPrice.CustomerId == cusid &&
                d.CustomerSpecialPrice.IsActive == true
            )
            .OrderByDescending(d => d.CustomerSpecialPrice.EffectiveStartDate) // or priority
            .FirstOrDefaultAsync();

           

            // 3. Map header    
            if (entity == null)
            {
                throw new NotFoundException($"No active special price found for Customer ID {cusid} and Item ID {itemid}.");
            }
                
            var result = _mapper.Map<CustomerSpecialPriceDetailReadDto>(entity);

            var ItemInfo = await _context.ItemMasters.AsNoTracking().FirstOrDefaultAsync(x => x.Id == itemid);

            if(ItemInfo == null)
            {
                throw new NotFoundException($"Item Id not found.");
            }
            result.ItemCode = ItemInfo.ItemCode;
            result.ItemDescription = ItemInfo.ItemDescriptionEn;


            return result;
        }



    }
}