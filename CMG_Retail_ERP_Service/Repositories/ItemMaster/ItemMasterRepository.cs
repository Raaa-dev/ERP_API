
using System;
using System.Security.Cryptography; // 👈 Needed for SHA256 and cryptographic hashing
using System.Text;
using System.Text.Json; // 👈 Needed for JsonSerializer
using AutoMapper;
using Azure.Core;
using CMG_Retail_ERP_Service.Enums;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Helpers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto;
using CMG_Retail_ERP_Service.Repositories.DeviceToken;
using CMG_Retail_ERP_Service.Repositories.FileLocation.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSegment.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Tax;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;
using CMG_Retail_ERP_Service.Services.POS;
using CMG_Retail_ERP_Service.Services.POS.Dto;
using CMG_Retail_ERP_Service.Services.POS.Utilities;
using CMG_Retail_ERP_Service.Services.Redis;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Vml.Office;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;


namespace CMG_Retail_ERP_Service.Repositories.ItemMaster
{
    public class ItemMasterRepository : BaseRepository, IItemMasterRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IFileLocationRepository _fileLocationRepository;
        private readonly IPOSService _pos;

        protected override Microsoft.EntityFrameworkCore.DbContext Context => _context;

        public ItemMasterRepository(RetailErpContext context, IMapper mapper, IConfiguration config,
            IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository,
            IRedisCacheService cacheService, IWebHostEnvironment webHostEnvironment,
            IFileLocationRepository fileLocationRepository,
            IPOSService pos)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
            _webHostEnvironment = webHostEnvironment;
            _fileLocationRepository = fileLocationRepository;
            _pos = pos;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, ItemMasterFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"item_master:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "item_master:list:" + Convert.ToHexString(hashBytes);
            }
        }

        private string CreateItemImageCacheKey(string search, PaginationFilter pageFilter, ItemImageFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"item_image_master:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "item_image_master:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<ItemMasterReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, ItemMasterFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<ItemMasterReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.ItemMasters
                    .Include(x => x.ItemStoreMaps)
                    .Include(x => x.ItemDivision)
                    .Include(x => x.ItemDepartment)
                    .Include(x => x.ItemCategory)
                    .Include(x => x.ItemSubCategory)
                    .Include(x => x.ItemSegment)
                    .Include(x => x.Brand)
                    .Include(x => x.Uom)
                    //.Include(x => x.ItemImagePrimary)
                    //    .ThenInclude( x => x.FileLocation)
                    .Include(x => x.ItemBarcodePrimary)
                    .Include(x => x.ItemSupplierPrimary)
                        .ThenInclude(x => x.Supplier)
                    .Include(x => x.ItemSupplierPrimary)
                        .ThenInclude(x => x.SupplierContract)
                            .ThenInclude(x => x.PurchaseTaxRate)
                    .Include(x => x.OutletPrice)
                        .ThenInclude(x => x.TaxRate)
                    .Include(x => x.ItemStoreMaps)
                        .ThenInclude(x => x.ItemSupplierPrimary)
                    .Include(x => x.ItemStoreMaps)
                        .ThenInclude(x => x.ItemSellingPricePrimary)
                    .Include(x => x.ItemStoreMaps)
                        .ThenInclude(x => x.ItemSellingWholesalePrimary)
                    .Include(x => x.ItemStoreMaps)
                        .ThenInclude(x => x.ItemSellingDeliveryMartPrimary)
                    .Include(x => x.ItemComponentMapItems)
                        .ThenInclude(x => x.ComponentItem)
                            .ThenInclude(x => x.Uom)

                    .AsQueryable();

               

                // --- Original Filtering Logic ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.Trim().ToLower();
                    queryable = queryable.Where(x => (x.ItemCode).ToLower().Contains(val) ||
                    (x.ItemDescriptionEn).ToLower().Contains(val) ||
                    (x.ItemDescriptionKh).ToLower().Contains(val)
                    );
                }

                if (filter.ItemCode != null)
                {
                    queryable = queryable.Where(x => (x.ItemCode).ToLower().Contains(filter.ItemCode));
                }

                if (filter.ItemDescription != null)
                {
                    queryable = queryable.Where(x =>
                    (x.ItemDescriptionEn).ToLower().Contains(filter.ItemDescription.Trim().ToLower()) ||
                    (x.ItemDescriptionKh).ToLower().Contains(filter.ItemDescription.Trim().ToLower()));
                }


                if (filter.Status != null)
                {
                    queryable = queryable.Where(x => x.Status == filter.Status);
                }

                if (filter.DivisionId != null)
                {
                    queryable = queryable.Where(x => x.ItemDivisionId == filter.DivisionId);
                }

                if (filter.DepartmentId != null)
                {
                    queryable = queryable.Where(x => x.ItemDepartmentId == filter.DepartmentId);
                }

                if (filter.SubCategoryId != null)
                {
                    queryable = queryable.Where(x => x.ItemSubCategoryId == filter.SubCategoryId);
                }

                if (filter.SegmentId != null)
                {
                    queryable = queryable.Where(x => x.ItemSegmentId == filter.SegmentId);
                }

                if (filter.BrandId != null)
                {
                    queryable = queryable.Where(x => x.BrandId == filter.BrandId);
                }

                if (filter.UomId != null)
                {
                    queryable = queryable.Where(x => x.UomId == filter.UomId);
                }

                if (filter.IsPosControlBatch != null)
                {
                    queryable = queryable.Where(x => x.IsPosControlBatch == filter.IsPosControlBatch);
                }

                if (filter.IsReturnable != null)
                {
                    queryable = queryable.Where(x => x.IsReturnable == filter.IsReturnable);
                }

                if (filter.InventoryType != null)
                {
                    queryable = queryable.Where(x => x.InventoryType == filter.InventoryType);
                }

                if (filter.MerchandiseType != null)
                {
                    queryable = queryable.Where(x => x.MerchandiseType == filter.MerchandiseType);
                }

                if (filter.ItemType != null)
                {
                    queryable = queryable.Where(x => x.ItemType == filter.ItemType);
                }

                if (filter.BatchControlItem != null)
                {
                    queryable = queryable.Where(x => x.BatchControlItem == filter.BatchControlItem);
                }

                if (filter.IsOnline != null)
                {
                    queryable = queryable.Where(x => x.IsOnline == filter.IsOnline);
                }

                if (filter.IsDeliveryMart != null)
                {
                    queryable = queryable.Where(x => x.IsDeliveryMart == filter.IsDeliveryMart);
                }

                if (filter.IsOrdering != null)
                {
                    queryable = queryable.Where(x => x.IsOrdering == filter.IsOrdering);
                }

                if (filter.IsSelling != null)
                {
                    queryable = queryable.Where(x => x.IsSelling == filter.IsSelling);
                }

                if (filter.StoreId != null)
                {
                    queryable = queryable
                        .Include(x => x.ItemStoreMaps
                            .Where(m => m.StoreId == filter.StoreId))
                        .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == filter.StoreId));
                }

                if (filter.StoreCode != null)
                {
                    var findStoreByCode = await _context.StoreMasters.FirstOrDefaultAsync(x => x.StoreCode == filter.StoreCode);

                    var storeId = 0;
                    if (findStoreByCode != null)
                    {
                        storeId = findStoreByCode.Id;
                    }

                    queryable = queryable
                        .Include(x => x.ItemStoreMaps
                            .Where(m => m.StoreId == storeId))
                        .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == storeId));
                }

                if (filter.MultiStoreId != null && filter.MultiStoreId.Any())
                {
                    queryable = queryable
                        .Include(x => x.ItemStoreMaps
                            .Where(m => filter.MultiStoreId.Contains(m.StoreId)))
                        .Where(x => x.ItemStoreMaps
                            .Any(m => filter.MultiStoreId.Contains(m.StoreId)));
                }

                if (filter.ItemBarcode != null)
                {
                    queryable = queryable
                       .Include(x => x.ItemBarcodePrimary)
                       .Where(x =>
                            x.ItemBarcodePrimary != null &&
                            EF.Functions.ILike(x.ItemBarcodePrimary.Barcode, $"%{filter.ItemBarcode}%")
                        );

                }

                if (filter.SupplierId != null)
                {
                    queryable = queryable
                       .Include(x => x.ItemSupplierPrimary)
                       .Where(x => x.ItemSupplierPrimary.SupplierId == filter.SupplierId);
                }

                if (filter.SupplierContractId != null)
                {
                    queryable = queryable
                       .Include(x => x.ItemSupplierPrimary)
                       .Where(x => x.ItemSupplierPrimary.SupplierContractId == filter.SupplierContractId);
                }


                if (filter.IsNotSyncPos != null)
                {
                    if (filter.IsNotSyncPos == true)
                    {
                        queryable = queryable.Where(x => x.Status == "ACTIVE");

                        var ffindStoreByCode = await _context.StoreMasters.FirstOrDefaultAsync(x => x.StoreCode == filter.StoreCode);

                        var sstoreId = 0;
                        if (ffindStoreByCode != null)
                        {
                            sstoreId = ffindStoreByCode.Id;
                        }

                        queryable = queryable
                        
                        .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == sstoreId && m.IsSyncPos == false));

                    }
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

                if (filter.CreatedDate.HasValue)
                {
                    var start = filter.CreatedDate?
                        .ToDateTime(TimeOnly.MinValue);

                    var end = filter.CreatedDate?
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
                var result = _mapper.Map<IEnumerable<ItemMasterReadDto>>(resultList);

                if (filter.StoreId != null)
                {
                    var itemIds = resultList.Select(x => x.Id).ToList();

                    var stockDict = await InventoryHelper.GetRemainingStockQtyAsync(
                        _context,
                        itemIds,
                        filter.StoreId ?? 0 // make sure storeId is provided
                    );

                    foreach (var item in result)
                    {
                        item.QtyOnHand = stockDict.TryGetValue(item.Id, out var qty)
                            ? qty
                            : 0;
                    }
                }



                if (filter.StoreId == null && string.IsNullOrWhiteSpace(filter.StoreCode))
                {


                    return PaginationHelper.CreatePagedResponse<ItemMasterReadDto>(
                        Enumerable.Empty<ItemMasterReadDto>(),
                        pageFilter,
                        0,
                        _uriRepository,
                        route ?? ""
                    );
                }



                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<ItemMasterReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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

        public async Task<PagedResponse<IEnumerable<ItemMasterReadDto>>> GetAllItemAsync(string? search, PaginationFilter pageFilter, ItemMasterFilterDto filter)
        {
            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;


            var queryable = _context.ItemMasters
                .Include(x => x.ItemStoreMaps)
                .Include(x => x.ItemDivision)
                .Include(x => x.ItemDepartment)
                .Include(x => x.ItemCategory)
                .Include(x => x.ItemSubCategory)
                .Include(x => x.ItemSegment)
                .Include(x => x.Brand)
                .Include(x => x.Uom)
                //.Include(x => x.ItemImagePrimary)
                //    .ThenInclude( x => x.FileLocation)
                .Include(x => x.ItemBarcodePrimary)
                .Include(x => x.ItemSupplierPrimary)
                    .ThenInclude(x => x.Supplier)
                .Include(x => x.ItemSupplierPrimary)
                    .ThenInclude(x => x.SupplierContract)
                        .ThenInclude(x => x.PurchaseTaxRate)
                .Include(x => x.OutletPrice)
                    .ThenInclude(x => x.TaxRate)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSupplierPrimary)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSellingPricePrimary)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSellingWholesalePrimary)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSellingDeliveryMartPrimary)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                var val = search.Trim().ToLower();

                queryable = queryable.Where(x =>
                    x.ItemCode.ToLower().Contains(val) ||
                    x.ItemDescriptionEn.ToLower().Contains(val) ||
                    x.ItemDescriptionKh.ToLower().Contains(val)
                );
            }

            if (filter.ItemCode != null)
            {
                queryable = queryable.Where(x => x.ItemCode.ToLower().Contains(filter.ItemCode));
            }

            if (filter.ItemDescription != null)
            {
                queryable = queryable.Where(x =>
                    x.ItemDescriptionEn.ToLower().Contains(filter.ItemDescription.Trim().ToLower()) ||
                    x.ItemDescriptionKh.ToLower().Contains(filter.ItemDescription.Trim().ToLower()));
            }

            if (filter.Status != null)
            {
                queryable = queryable.Where(x => x.Status == filter.Status);
            }

            if (filter.DivisionId != null)
            {
                queryable = queryable.Where(x => x.ItemDivisionId == filter.DivisionId);
            }

            if (filter.DepartmentId != null)
            {
                queryable = queryable.Where(x => x.ItemDepartmentId == filter.DepartmentId);
            }

            if (filter.SubCategoryId != null)
            {
                queryable = queryable.Where(x => x.ItemSubCategoryId == filter.SubCategoryId);
            }

            if (filter.SegmentId != null)
            {
                queryable = queryable.Where(x => x.ItemSegmentId == filter.SegmentId);
            }

            if (filter.BrandId != null)
            {
                queryable = queryable.Where(x => x.BrandId == filter.BrandId);
            }

            if (filter.UomId != null)
            {
                queryable = queryable.Where(x => x.UomId == filter.UomId);
            }

            if (filter.IsPosControlBatch != null)
            {
                queryable = queryable.Where(x => x.IsPosControlBatch == filter.IsPosControlBatch);
            }

            if (filter.IsReturnable != null)
            {
                queryable = queryable.Where(x => x.IsReturnable == filter.IsReturnable);
            }

            if (filter.InventoryType != null)
            {
                queryable = queryable.Where(x => x.InventoryType == filter.InventoryType);
            }

            if (filter.MerchandiseType != null)
            {
                queryable = queryable.Where(x => x.MerchandiseType == filter.MerchandiseType);
            }

            if (filter.ItemType != null)
            {
                queryable = queryable.Where(x => x.ItemType == filter.ItemType);
            }

            if (filter.BatchControlItem != null)
            {
                queryable = queryable.Where(x => x.BatchControlItem == filter.BatchControlItem);
            }

            if (filter.IsOnline != null)
            {
                queryable = queryable.Where(x => x.IsOnline == filter.IsOnline);
            }

            if (filter.IsDeliveryMart != null)
            {
                queryable = queryable.Where(x => x.IsDeliveryMart == filter.IsDeliveryMart);
            }

            if (filter.IsOrdering != null)
            {
                queryable = queryable.Where(x => x.IsOrdering == filter.IsOrdering);
            }

            if (filter.IsSelling != null)
            {
                queryable = queryable.Where(x => x.IsSelling == filter.IsSelling);
            }

            if (filter.StoreId != null)
            {
                queryable = queryable
                    .Include(x => x.ItemStoreMaps.Where(m => m.StoreId == filter.StoreId))
                    .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == filter.StoreId));
            }

            if (filter.StoreCode != null)
            {
                var findStoreByCode = await _context.StoreMasters.FirstOrDefaultAsync(x => x.StoreCode == filter.StoreCode);

                var storeId = 0;
                if (findStoreByCode != null)
                {
                    storeId = findStoreByCode.Id;
                }

                queryable = queryable
                    .Include(x => x.ItemStoreMaps.Where(m => m.StoreId == storeId))
                    .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == storeId));
            }

            if (filter.MultiStoreId != null && filter.MultiStoreId.Any())
            {
                queryable = queryable
                    .Include(x => x.ItemStoreMaps.Where(m => filter.MultiStoreId.Contains(m.StoreId)))
                    .Where(x => x.ItemStoreMaps.Any(m => filter.MultiStoreId.Contains(m.StoreId)));
            }

            if (filter.ItemBarcode != null)
            {
                queryable = queryable
                   .Include(x => x.ItemBarcodePrimary)
                   .Where(x =>
                        x.ItemBarcodePrimary != null &&
                        EF.Functions.ILike(x.ItemBarcodePrimary.Barcode, $"%{filter.ItemBarcode}%")
                    );
            }

         

            if (filter.IsNotSyncPos != null)
            {
                if (filter.IsNotSyncPos == true)
                {
                    queryable = queryable.Where(x => x.Status == "ACTIVE");

                    var ffindStoreByCode = await _context.StoreMasters.FirstOrDefaultAsync(x => x.StoreCode == filter.StoreCode);

                    var sstoreId = 0;
                    if (ffindStoreByCode != null)
                    {
                        sstoreId = ffindStoreByCode.Id;
                    }

                    queryable = queryable
                        .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == sstoreId && m.IsSyncPos == false));
                }
            }

            if (filter.CreatedDateStart.HasValue || filter.CreatedDateEnd.HasValue)
            {
                var start = filter.CreatedDateStart?.ToDateTime(TimeOnly.MinValue);
                var end = filter.CreatedDateEnd?.ToDateTime(TimeOnly.MaxValue);

                queryable = queryable.Where(x =>
                    (!start.HasValue || x.CreatedAt >= start) &&
                    (!end.HasValue || x.CreatedAt <= end)
                );
            }

            if (filter.CreatedDate.HasValue)
            {
                var start = filter.CreatedDate?.ToDateTime(TimeOnly.MinValue);
                var end = filter.CreatedDate?.ToDateTime(TimeOnly.MaxValue);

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
                .AsSplitQuery()
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<ItemMasterReadDto>>(resultList);

            if (filter.StoreId != null)
            {
                var itemIds = resultList.Select(x => x.Id).ToList();

                var stockDict = await InventoryHelper.GetRemainingStockQtyAsync(
                    _context,
                    itemIds,
                    filter.StoreId ?? 0
                );

                foreach (var item in result)
                {
                    item.QtyOnHand = stockDict.TryGetValue(item.Id, out var qty)
                        ? qty
                        : 0;
                }
            }

           

            return PaginationHelper.CreatePagedResponse<ItemMasterReadDto>(
                result,
                pageFilter,
                totalRecord,
                _uriRepository,
                route ?? ""
            );
        }


        public async Task<PagedResponse<IEnumerable<ItemMasterReadDto>>> GetAllBySupplierAsync(string? search, PaginationFilter pageFilter, ItemMasterFilterDto filter)
        {
            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

            if ( filter.SupplierContractId == null)
            {
                return PaginationHelper.CreatePagedResponse<ItemMasterReadDto>(
                    Enumerable.Empty<ItemMasterReadDto>(),
                    pageFilter,
                    0,
                    _uriRepository,
                    route ?? ""
                );
            }

            var queryable = _context.ItemMasters
                .Include(x => x.ItemStoreMaps)
                .Include(x => x.ItemDivision)
                .Include(x => x.ItemDepartment)
                .Include(x => x.ItemCategory)
                .Include(x => x.ItemSubCategory)
                .Include(x => x.ItemSegment)
                .Include(x => x.Brand)
                .Include(x => x.Uom)
                //.Include(x => x.ItemImagePrimary)
                //    .ThenInclude( x => x.FileLocation)
                .Include(x => x.ItemBarcodePrimary)
                .Include(x => x.ItemSupplierPrimary)
                    .ThenInclude(x => x.Supplier)
                .Include(x => x.ItemSupplierPrimary)
                    .ThenInclude(x => x.SupplierContract)
                        .ThenInclude(x => x.PurchaseTaxRate)
                .Include(x => x.OutletPrice)
                    .ThenInclude(x => x.TaxRate)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSupplierPrimary)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSellingPricePrimary)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSellingWholesalePrimary)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSellingDeliveryMartPrimary)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                var val = search.Trim().ToLower();

                queryable = queryable.Where(x =>
                    x.ItemCode.ToLower().Contains(val) ||
                    x.ItemDescriptionEn.ToLower().Contains(val) ||
                    x.ItemDescriptionKh.ToLower().Contains(val)
                );
            }

            if (filter.ItemCode != null)
            {
                queryable = queryable.Where(x => x.ItemCode.ToLower().Contains(filter.ItemCode));
            }

            if (filter.ItemDescription != null)
            {
                queryable = queryable.Where(x =>
                    x.ItemDescriptionEn.ToLower().Contains(filter.ItemDescription.Trim().ToLower()) ||
                    x.ItemDescriptionKh.ToLower().Contains(filter.ItemDescription.Trim().ToLower()));
            }

            if (filter.Status != null)
            {
                queryable = queryable.Where(x => x.Status == filter.Status);
            }

            if (filter.DivisionId != null)
            {
                queryable = queryable.Where(x => x.ItemDivisionId == filter.DivisionId);
            }

            if (filter.DepartmentId != null)
            {
                queryable = queryable.Where(x => x.ItemDepartmentId == filter.DepartmentId);
            }

            if (filter.SubCategoryId != null)
            {
                queryable = queryable.Where(x => x.ItemSubCategoryId == filter.SubCategoryId);
            }

            if (filter.SegmentId != null)
            {
                queryable = queryable.Where(x => x.ItemSegmentId == filter.SegmentId);
            }

            if (filter.BrandId != null)
            {
                queryable = queryable.Where(x => x.BrandId == filter.BrandId);
            }

            if (filter.UomId != null)
            {
                queryable = queryable.Where(x => x.UomId == filter.UomId);
            }

            if (filter.IsPosControlBatch != null)
            {
                queryable = queryable.Where(x => x.IsPosControlBatch == filter.IsPosControlBatch);
            }

            if (filter.IsReturnable != null)
            {
                queryable = queryable.Where(x => x.IsReturnable == filter.IsReturnable);
            }

            if (filter.InventoryType != null)
            {
                queryable = queryable.Where(x => x.InventoryType == filter.InventoryType);
            }

            if (filter.MerchandiseType != null)
            {
                queryable = queryable.Where(x => x.MerchandiseType == filter.MerchandiseType);
            }

            if (filter.ItemType != null)
            {
                queryable = queryable.Where(x => x.ItemType == filter.ItemType);
            }

            if (filter.BatchControlItem != null)
            {
                queryable = queryable.Where(x => x.BatchControlItem == filter.BatchControlItem);
            }

            if (filter.IsOnline != null)
            {
                queryable = queryable.Where(x => x.IsOnline == filter.IsOnline);
            }

            if (filter.IsDeliveryMart != null)
            {
                queryable = queryable.Where(x => x.IsDeliveryMart == filter.IsDeliveryMart);
            }

            if (filter.IsOrdering != null)
            {
                queryable = queryable.Where(x => x.IsOrdering == filter.IsOrdering);
            }

            if (filter.IsSelling != null)
            {
                queryable = queryable.Where(x => x.IsSelling == filter.IsSelling);
            }

            if (filter.StoreId != null)
            {
                queryable = queryable
                    .Include(x => x.ItemStoreMaps.Where(m => m.StoreId == filter.StoreId))
                    .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == filter.StoreId));
            }

            if (filter.StoreCode != null)
            {
                var findStoreByCode = await _context.StoreMasters.FirstOrDefaultAsync(x => x.StoreCode == filter.StoreCode);

                var storeId = 0;
                if (findStoreByCode != null)
                {
                    storeId = findStoreByCode.Id;
                }

                queryable = queryable
                    .Include(x => x.ItemStoreMaps.Where(m => m.StoreId == storeId))
                    .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == storeId));
            }

            if (filter.MultiStoreId != null && filter.MultiStoreId.Any())
            {
                queryable = queryable
                    .Include(x => x.ItemStoreMaps.Where(m => filter.MultiStoreId.Contains(m.StoreId)))
                    .Where(x => x.ItemStoreMaps.Any(m => filter.MultiStoreId.Contains(m.StoreId)));
            }

            if (filter.ItemBarcode != null)
            {
                queryable = queryable
                   .Include(x => x.ItemBarcodePrimary)
                   .Where(x =>
                        x.ItemBarcodePrimary != null &&
                        EF.Functions.ILike(x.ItemBarcodePrimary.Barcode, $"%{filter.ItemBarcode}%")
                    );
            }

            queryable = queryable
                .Where(x =>
                    x.ItemSupplierPrimary != null &&
                    x.ItemSupplierPrimary.SupplierContractId == filter.SupplierContractId
                );

            if (filter.IsNotSyncPos != null)
            {
                if (filter.IsNotSyncPos == true)
                {
                    queryable = queryable.Where(x => x.Status == "ACTIVE");

                    var ffindStoreByCode = await _context.StoreMasters.FirstOrDefaultAsync(x => x.StoreCode == filter.StoreCode);

                    var sstoreId = 0;
                    if (ffindStoreByCode != null)
                    {
                        sstoreId = ffindStoreByCode.Id;
                    }

                    queryable = queryable
                        .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == sstoreId && m.IsSyncPos == false));
                }
            }

            if (filter.CreatedDateStart.HasValue || filter.CreatedDateEnd.HasValue)
            {
                var start = filter.CreatedDateStart?.ToDateTime(TimeOnly.MinValue);
                var end = filter.CreatedDateEnd?.ToDateTime(TimeOnly.MaxValue);

                queryable = queryable.Where(x =>
                    (!start.HasValue || x.CreatedAt >= start) &&
                    (!end.HasValue || x.CreatedAt <= end)
                );
            }

            if (filter.CreatedDate.HasValue)
            {
                var start = filter.CreatedDate?.ToDateTime(TimeOnly.MinValue);
                var end = filter.CreatedDate?.ToDateTime(TimeOnly.MaxValue);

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
                .AsSplitQuery()
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<ItemMasterReadDto>>(resultList);

            if (filter.StoreId != null)
            {
                var itemIds = resultList.Select(x => x.Id).ToList();

                var stockDict = await InventoryHelper.GetRemainingStockQtyAsync(
                    _context,
                    itemIds,
                    filter.StoreId ?? 0
                );

                foreach (var item in result)
                {
                    item.QtyOnHand = stockDict.TryGetValue(item.Id, out var qty)
                        ? qty
                        : 0;
                }
            }

            if (filter.StoreId == null && string.IsNullOrWhiteSpace(filter.StoreCode))
            {
                return PaginationHelper.CreatePagedResponse<ItemMasterReadDto>(
                    Enumerable.Empty<ItemMasterReadDto>(),
                    pageFilter,
                    0,
                    _uriRepository,
                    route ?? ""
                );
            }

            return PaginationHelper.CreatePagedResponse<ItemMasterReadDto>(
                result,
                pageFilter,
                totalRecord,
                _uriRepository,
                route ?? ""
            );
        }

        public async Task<PagedResponse<IEnumerable<ItemMasterReadDto>>> GetAllByDivisionAsync(string? search, PaginationFilter pageFilter, ItemMasterFilterDto filter)
        {
            var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;

            if (filter.IsExcludeSupplier == true)
            {
                if (filter.DivisionId == null)
                {
                    return PaginationHelper.CreatePagedResponse<ItemMasterReadDto>(
                        Enumerable.Empty<ItemMasterReadDto>(),
                        pageFilter,
                        0,
                        _uriRepository,
                        route ?? ""
                    );
                }
            }
            

            if (filter.IsExcludeSupplier == false)
            {
                if (filter.SupplierContractId == null || filter.DivisionId == null)
                {
                    return PaginationHelper.CreatePagedResponse<ItemMasterReadDto>(
                        Enumerable.Empty<ItemMasterReadDto>(),
                        pageFilter,
                        0,
                        _uriRepository,
                        route ?? ""
                    );
                }
            }
            

            var queryable = _context.ItemMasters
                .Include(x => x.ItemStoreMaps)
                .Include(x => x.ItemDivision)
                .Include(x => x.ItemDepartment)
                .Include(x => x.ItemCategory)
                .Include(x => x.ItemSubCategory)
                .Include(x => x.ItemSegment)
                .Include(x => x.Brand)
                .Include(x => x.Uom)
                //.Include(x => x.ItemImagePrimary)
                //    .ThenInclude( x => x.FileLocation)
                .Include(x => x.ItemBarcodePrimary)
                .Include(x => x.ItemSupplierPrimary)
                    .ThenInclude(x => x.Supplier)
                .Include(x => x.ItemSupplierPrimary)
                    .ThenInclude(x => x.SupplierContract)
                        .ThenInclude(x => x.PurchaseTaxRate)
                .Include(x => x.OutletPrice)
                    .ThenInclude(x => x.TaxRate)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSupplierPrimary)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSellingPricePrimary)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSellingWholesalePrimary)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.ItemSellingDeliveryMartPrimary)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                var val = search.Trim().ToLower();

                queryable = queryable.Where(x =>
                    x.ItemCode.ToLower().Contains(val) ||
                    x.ItemDescriptionEn.ToLower().Contains(val) ||
                    x.ItemDescriptionKh.ToLower().Contains(val)
                );
            }

            if (filter.ItemCode != null)
            {
                queryable = queryable.Where(x => x.ItemCode.ToLower().Contains(filter.ItemCode));
            }

            if (filter.ItemDescription != null)
            {
                queryable = queryable.Where(x =>
                    x.ItemDescriptionEn.ToLower().Contains(filter.ItemDescription.Trim().ToLower()) ||
                    x.ItemDescriptionKh.ToLower().Contains(filter.ItemDescription.Trim().ToLower()));
            }

            if (filter.Status != null)
            {
                queryable = queryable.Where(x => x.Status == filter.Status);
            }

            if (filter.DivisionId != null)
            {
                queryable = queryable.Where(x => x.ItemDivisionId == filter.DivisionId);
            }

            if (filter.DepartmentId != null)
            {
                queryable = queryable.Where(x => x.ItemDepartmentId == filter.DepartmentId);
            }

            if (filter.SubCategoryId != null)
            {
                queryable = queryable.Where(x => x.ItemSubCategoryId == filter.SubCategoryId);
            }

            if (filter.SegmentId != null)
            {
                queryable = queryable.Where(x => x.ItemSegmentId == filter.SegmentId);
            }

            if (filter.BrandId != null)
            {
                queryable = queryable.Where(x => x.BrandId == filter.BrandId);
            }

            if (filter.UomId != null)
            {
                queryable = queryable.Where(x => x.UomId == filter.UomId);
            }

            if (filter.IsPosControlBatch != null)
            {
                queryable = queryable.Where(x => x.IsPosControlBatch == filter.IsPosControlBatch);
            }

            if (filter.IsReturnable != null)
            {
                queryable = queryable.Where(x => x.IsReturnable == filter.IsReturnable);
            }

            if (filter.InventoryType != null)
            {
                queryable = queryable.Where(x => x.InventoryType == filter.InventoryType);
            }

            if (filter.MerchandiseType != null)
            {
                queryable = queryable.Where(x => x.MerchandiseType == filter.MerchandiseType);
            }

            if (filter.ItemType != null)
            {
                queryable = queryable.Where(x => x.ItemType == filter.ItemType);
            }

            if (filter.BatchControlItem != null)
            {
                queryable = queryable.Where(x => x.BatchControlItem == filter.BatchControlItem);
            }

            if (filter.IsOnline != null)
            {
                queryable = queryable.Where(x => x.IsOnline == filter.IsOnline);
            }

            if (filter.IsDeliveryMart != null)
            {
                queryable = queryable.Where(x => x.IsDeliveryMart == filter.IsDeliveryMart);
            }

            if (filter.IsOrdering != null)
            {
                queryable = queryable.Where(x => x.IsOrdering == filter.IsOrdering);
            }

            if (filter.IsSelling != null)
            {
                queryable = queryable.Where(x => x.IsSelling == filter.IsSelling);
            }

            if (filter.StoreId != null)
            {
                queryable = queryable
                    .Include(x => x.ItemStoreMaps.Where(m => m.StoreId == filter.StoreId))
                    .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == filter.StoreId));
            }

            if (filter.StoreCode != null)
            {
                var findStoreByCode = await _context.StoreMasters.FirstOrDefaultAsync(x => x.StoreCode == filter.StoreCode);

                var storeId = 0;
                if (findStoreByCode != null)
                {
                    storeId = findStoreByCode.Id;
                }

                queryable = queryable
                    .Include(x => x.ItemStoreMaps.Where(m => m.StoreId == storeId))
                    .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == storeId));
            }

            if (filter.MultiStoreId != null && filter.MultiStoreId.Any())
            {
                queryable = queryable
                    .Include(x => x.ItemStoreMaps.Where(m => filter.MultiStoreId.Contains(m.StoreId)))
                    .Where(x => x.ItemStoreMaps.Any(m => filter.MultiStoreId.Contains(m.StoreId)));
            }

            if (filter.ItemBarcode != null)
            {
                queryable = queryable
                   .Include(x => x.ItemBarcodePrimary)
                   .Where(x =>
                        x.ItemBarcodePrimary != null &&
                        EF.Functions.ILike(x.ItemBarcodePrimary.Barcode, $"%{filter.ItemBarcode}%")
                    );
            }

            if (filter.IsExcludeSupplier == false)
            {
                queryable = queryable
                   .Where(x =>
                       x.ItemSupplierPrimary != null &&
                       x.ItemSupplierPrimary.SupplierContractId == filter.SupplierContractId
                   );
            }
               

            if (filter.IsNotSyncPos != null)
            {
                if (filter.IsNotSyncPos == true)
                {
                    queryable = queryable.Where(x => x.Status == "ACTIVE");

                    var ffindStoreByCode = await _context.StoreMasters.FirstOrDefaultAsync(x => x.StoreCode == filter.StoreCode);

                    var sstoreId = 0;
                    if (ffindStoreByCode != null)
                    {
                        sstoreId = ffindStoreByCode.Id;
                    }

                    queryable = queryable
                        .Where(x => x.ItemStoreMaps.Any(m => m.StoreId == sstoreId && m.IsSyncPos == false));
                }
            }

            if (filter.CreatedDateStart.HasValue || filter.CreatedDateEnd.HasValue)
            {
                var start = filter.CreatedDateStart?.ToDateTime(TimeOnly.MinValue);
                var end = filter.CreatedDateEnd?.ToDateTime(TimeOnly.MaxValue);

                queryable = queryable.Where(x =>
                    (!start.HasValue || x.CreatedAt >= start) &&
                    (!end.HasValue || x.CreatedAt <= end)
                );
            }

            if (filter.CreatedDate.HasValue)
            {
                var start = filter.CreatedDate?.ToDateTime(TimeOnly.MinValue);
                var end = filter.CreatedDate?.ToDateTime(TimeOnly.MaxValue);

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
                .AsSplitQuery()
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<ItemMasterReadDto>>(resultList);

            if (filter.StoreId != null)
            {
                var itemIds = resultList.Select(x => x.Id).ToList();

                var stockDict = await InventoryHelper.GetRemainingStockQtyAsync(
                    _context,
                    itemIds,
                    filter.StoreId ?? 0
                );

                foreach (var item in result)
                {
                    item.QtyOnHand = stockDict.TryGetValue(item.Id, out var qty)
                        ? qty
                        : 0;
                }
            }

            if (filter.StoreId == null && string.IsNullOrWhiteSpace(filter.StoreCode))
            {
                return PaginationHelper.CreatePagedResponse<ItemMasterReadDto>(
                    Enumerable.Empty<ItemMasterReadDto>(),
                    pageFilter,
                    0,
                    _uriRepository,
                    route ?? ""
                );
            }

            return PaginationHelper.CreatePagedResponse<ItemMasterReadDto>(
                result,
                pageFilter,
                totalRecord,
                _uriRepository,
                route ?? ""
            );
        }

        public async Task<ItemMasterReadDto> GetByIdAsync(int id)
        {
            var entity = await _context.ItemMasters
                .AsNoTracking()
                .AsSplitQuery()
                .Include(x => x.ItemSubCategory)
                .Include(x => x.ItemSegment)
                .Include(x => x.ItemCategory)
                .Include(x => x.ItemDepartment)
                .Include(x => x.ItemDivision)
                .Include(x => x.Brand)
                .Include(x => x.Uom)
                .Include(x => x.PromotionGroup)
                .Include(x => x.ItemImagePrimary)
                    .ThenInclude(x => x.FileLocation)
                .Include(x => x.ItemBarcodePrimary)
                .Include(x => x.ItemBarcodeMaps)
                .Include(x => x.ItemSupplierMaps)
                    .ThenInclude(x => x.Store)
                .Include(x => x.ItemSupplierPrimary)
                .Include(x => x.OutletPrice)
                    .ThenInclude(x => x.TaxRate)
                .Include(x => x.WholesalePrice)
                .Include(x => x.DeliveryMartPrice)
                .Include(x => x.ItemComponentMapItems)
                    .ThenInclude(x => x.ComponentItem)
                        .ThenInclude(x => x.ItemSupplierPrimary)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.Store)
                .Include(x => x.ItemStoreMaps)
                    .ThenInclude(x => x.StoreGroup)
                .Include(x => x.InventoryBatches)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
                throw new NotFoundException($"Item with ID {id} not found.");

            var readDto = _mapper.Map<ItemMasterReadDto>(entity);

           //  ✅ STORE GROUP
            readDto.StoreGroupMaps = entity.ItemStoreMaps
                .Where(x => x.StoreGroupId != null)
                .DistinctBy(x => x.StoreGroupId)
                .Select(x => _mapper.Map<ItemMasterStoreMapReadDto>(x))
                .ToList();

            // ✅ Get stores mapped with this master item
            var storeIds = entity.ItemStoreMaps
                .Where(x => x.StoreId != null)
                .Select(x => x.StoreId)
                .Distinct()
                .ToList();

            // ✅ Get master item + inner/component item ids
            var itemIds = new List<int> { entity.Id };

            var componentItemIds = entity.ItemComponentMapItems
                .Where(x => x.ComponentItemId != null)
                .Select(x => x.ComponentItemId)
                .Distinct()
                .ToList();

            itemIds.AddRange(componentItemIds);
            itemIds = itemIds.Distinct().ToList();

            if (storeIds.Any() && itemIds.Any())
            {
                var stockDict = new Dictionary<int, decimal>();

                foreach (var storeId in storeIds)
                {
                    var storeStockDict = await InventoryHelper.GetRemainingStockQtyAsync(
                        _context,
                        itemIds,
                        storeId
                    );

                    foreach (var stock in storeStockDict)
                    {
                        if (stockDict.ContainsKey(stock.Key))
                            stockDict[stock.Key] += stock.Value;
                        else
                            stockDict[stock.Key] = stock.Value;
                    }
                }

                // ✅ Master item stock on hand
                readDto.QtyOnHand = stockDict.TryGetValue(entity.Id, out var masterQty)
                    ? masterQty
                    : 0;

                // ✅ Inner/component item stock on hand
                if (readDto.ItemComponentMapItems != null)
                {
                    foreach (var component in readDto.ItemComponentMapItems)
                    {
                        if (component.ComponentItem != null)
                        {
                            component.ComponentItem.QtyOnHand =
                                stockDict.TryGetValue(component.ComponentItem.Id, out var innerQty)
                                    ? innerQty
                                    : 0;
                        }
                    }
                }
            }
            else
            {
                readDto.QtyOnHand = 0;
            }



            return readDto;
        }


        public async Task<PagedResponse<IEnumerable<InventoryBatchReadDto>>> GetAllInventoryBatchAsync(
            string? search,
            PaginationFilter pageFilter,
            InventoryBatchFilterDto filter)
        {
            try
            {
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.InventoryBatches.AsQueryable();

                // --- Filtering ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => x.BatchNo.ToLower().Contains(val));
                }

                if (filter.StoreId != null)
                {
                    queryable = queryable.Where(x => x.StoreId == filter.StoreId);
                }

                if (filter.ItemId != null)
                {
                    queryable = queryable.Where(x => x.ItemId == filter.ItemId);
                }

                // --- Count ---
                var totalRecord = await queryable.CountAsync();

                // --- Paging ---
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery()
                    .ToListAsync();

                var result = _mapper.Map<IEnumerable<InventoryBatchReadDto>>(resultList);

                // --- Response ---
                return PaginationHelper.CreatePagedResponse<InventoryBatchReadDto>(
                    result,
                    pageFilter,
                    totalRecord,
                    _uriRepository,
                    route ?? ""
                );
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        // Private Validation Method Example (inside the service)
        private async Task ValidateCreateDto(ItemMasterWriteDto dto)
        {
            // ==========================
            // BASIC MASTER VALIDATION
            // ==========================
            //if (!await _context.ItemSubCategories.AnyAsync(x => x.Id == dto.ItemSubCategoryId))
            //    throw new NotFoundException($"Sub Category with ID {dto.ItemSubCategoryId} not found.");

            if (!await _context.ItemSegments.AnyAsync(x => x.Id == dto.ItemSegmentId))
                throw new NotFoundException($"Segment with ID {dto.ItemSegmentId} not found.");

            if (dto.BrandId != null)
            {
                if (!await _context.BrandMasters.AnyAsync(x => x.Id == dto.BrandId))
                    throw new NotFoundException($"Brand with ID {dto.BrandId} not found.");

            }

            if (!await _context.UomMasters.AnyAsync(x => x.Id == dto.UomId))
                throw new NotFoundException($"UOM with ID {dto.UomId} not found.");



            bool isOrdering = dto.IsOrdering ?? false;
            bool isSelling = dto.IsSelling ?? false;

            if (!isOrdering && !isSelling)
                throw new ValidationException("The Item must be marked for either Ordering or Selling.");

            // ==========================
            // BARCODE VALIDATION
            // ==========================
            if (dto.ItemBarcodes != null && dto.ItemBarcodes.Any())
            {
                foreach (var barcode in dto.ItemBarcodes)
                {
                    if (string.IsNullOrWhiteSpace(barcode.ItemBarcode))
                        throw new ValidationException("The Item Barcode is required.");

                    if (barcode.ItemBarcode.Length > 13)
                        throw new ValidationException("Item Barcode must be 13 characters or less.");

                    if (string.IsNullOrWhiteSpace(barcode.BarcodeType))
                        throw new ValidationException("The Barcode Type is required.");

                    if (barcode.BarcodeType != "IN_HOUSE_BARCODE" &&
                        barcode.BarcodeType != "SUPPLIER_BARCODE")
                    {
                        throw new ValidationException("The Barcode Type must be IN_HOUSE_BARCODE or SUPPLIER_BARCODE.");
                    }
                }
            }

            // ===============================
            // Validate Barcode IsPrimary Rules
            // ===============================
            if (dto.ItemBarcodes != null && dto.ItemBarcodes.Any())
            {
                var primaryCount = dto.ItemBarcodes.Count(x => x.IsPrimaryBarcode == true);

                if (primaryCount == 0)
                    throw new ValidationException("At least one barcode must be marked as primary.");

                if (primaryCount > 1)
                    throw new ValidationException("Only one barcode can be marked as primary.");
            }


            // ==========================
            // SUPPLIER + CONTRACT VALIDATION
            // ==========================
            if (dto.ItemSuppliers != null && dto.ItemSuppliers.Any())
            {
                // preload all contract IDs to minimize DB calls
                var validContractIds = await _context.SupplierContractMasters
                    .Select(x => x.Id)
                    .ToListAsync();

                var validSupplierIds = await _context.SupplierMasters
                    .Select(x => x.Id)
                    .ToListAsync();



                foreach (var supplier in dto.ItemSuppliers)
                {
                    // Supplier exists?
                    if (!validSupplierIds.Contains(supplier.SupplierId))
                        throw new NotFoundException($"Supplier with ID {supplier.SupplierId} not found.");

                    // Supplier contract exists?
                    if (!validContractIds.Contains(supplier.SupplierContractId))
                        throw new NotFoundException($"Supplier Contract with ID {supplier.SupplierContractId} not found.");

                    // Optional (BEST PRACTICE):
                    // Ensure contract belongs to that supplier
                    var belongs = await _context.SupplierContractMasters
                        .AnyAsync(x => x.Id == supplier.SupplierContractId &&
                                       x.SupplierId == supplier.SupplierId);

                    if (!belongs)
                    {
                        throw new ValidationException(
                            $"Supplier Contract ID {supplier.SupplierContractId} does not belong to Supplier ID {supplier.SupplierId}."
                        );
                    }
                }
            }

            // ===============================
            // Validate Supplier IsPrimary Rules
            // ===============================
            if (dto.ItemSuppliers != null && dto.ItemSuppliers.Any())
            {
                var primaryCount = dto.ItemSuppliers.Count(x => x.IsPrimary == true);

                if (primaryCount == 0)
                    throw new ValidationException("At least one supplier must be marked as primary.");

                if (primaryCount > 1)
                    throw new ValidationException("Only one supplier can be marked as primary.");
            }

            // ==========================
            // SELLING PRICE VALIDATION
            // ==========================


            if (dto.ItemSellingPrices != null && dto.ItemSellingPrices.Any())
            {
                // Required price types
                var requiredTypes = new List<string>
                {
                    "OUTLET_PRICE",
                    "WHOLESALE_PRICE",
                    "DELIVERY_MART_PRICE"
                };

                // Extract what user submitted
                var submittedTypes = dto.ItemSellingPrices
                    .Select(x => x.SellingPriceType)
                    .Distinct()
                    .ToList();

                // Check if all required exist
                var missingTypes = requiredTypes.Except(submittedTypes).ToList();

                if (missingTypes.Any())
                {
                    throw new ValidationException(
                        $"Missing required selling price types: {string.Join(", ", missingTypes)}"
                    );
                }

                // 2️⃣ Must have exactly 3 records
                if (dto.ItemSellingPrices.Count != 3)
                {
                    throw new ValidationException("Exactly 3 selling price records are required.");
                }


                // Load all required tax IDs found in request
                var requestedTaxIds = dto.ItemSellingPrices
                    .Select(x => x.TaxRateId)
                    .Distinct()
                    .ToList();

                // Load all tax masters matching those IDs
                var taxMasters = await _context.TaxMasters
                    .Where(x => requestedTaxIds.Contains(x.Id))
                    .ToListAsync();

                foreach (var spm in dto.ItemSellingPrices)
                {
                    var tax = taxMasters.FirstOrDefault(x => x.Id == spm.TaxRateId);

                    if (tax == null)
                        throw new NotFoundException($"Tax Rate with ID {spm.TaxRateId} not found.");

                    if (tax.TaxType != "OUTPUT_TAX")
                        throw new ValidationException(
                            $"Tax Rate '{tax.Id}' must be of type OUTPUT_TAX, but found {tax.TaxType}."
                        );
                }
            }


            // ==========================
            // ITEM STORE MAP VALIDATION
            // ==========================
            if (dto.ItemStores != null && dto.ItemStores.Any())
            {
                // Load stores with names
                var storeMasters = await _context.StoreMasters
                    .Select(x => new { x.Id, x.StoreGroupId, x.StoreNameEn })
                    .ToListAsync();

                // Load store groups with names
                var storeGroups = await _context.StoreGroups
                    .Select(x => new { x.Id, x.StoreGroupName })
                    .ToListAsync();

                var validStoreGroupIds = storeGroups.Select(x => x.Id).ToHashSet();

                var dtoStoreIds = dto.ItemStores.Select(x => x.StoreId).ToHashSet();
                var dtoStoreGroupIds = dto.ItemStores.Select(x => x.StoreGroupId).ToHashSet();

                foreach (var s in dto.ItemStores)
                {
                    var store = storeMasters.FirstOrDefault(x => x.Id == s.StoreId);
                    if (store == null)
                        throw new NotFoundException($"Store with ID {s.StoreId} not found.");

                    // Find group names
                    var dtoGroup = storeGroups.FirstOrDefault(g => g.Id == s.StoreGroupId);
                    var actualGroup = storeGroups.FirstOrDefault(g => g.Id == store.StoreGroupId);

                    // 2️⃣ Store Group exists?
                    if (dtoGroup == null)
                        throw new NotFoundException($"Store Group with ID {s.StoreGroupId} not found.");

                    // 3️⃣ Store's actual group must appear in DTO
                    if (!dtoStoreGroupIds.Contains(store.StoreGroupId))
                    {
                        throw new ValidationException(
                            $"Store \"{store.StoreNameEn}\" belongs to Store Group \"{actualGroup?.StoreGroupName}\", " +
                            $"but this Store Group is missing in ItemStores."
                        );
                    }

                    // 5️⃣ NEW RULE: Cannot assign store to the wrong group
                    //if (s.StoreGroupId != store.StoreGroupId)
                    //{
                    //    throw new ValidationException(
                    //        $"Store \"{store.StoreNameEn}\" cannot be assigned to Store Group \"{dtoGroup.StoreGroupName}\" " +
                    //        $"because it belongs to Store Group \"{actualGroup?.StoreGroupName}\"."
                    //    );
                    //}
                }

                // 4️⃣ Each StoreGroup must have at least 1 store
                foreach (var groupId in dtoStoreGroupIds)
                {
                    var groupInfo = storeGroups.FirstOrDefault(g => g.Id == groupId);

                    bool hasStoreInGroup = dto.ItemStores.Any(x =>
                        storeMasters.Any(sm => sm.Id == x.StoreId && sm.StoreGroupId == groupId));

                    if (!hasStoreInGroup)
                    {
                        throw new ValidationException(
                            $"Store Group \"{groupInfo?.StoreGroupName}\" is included but does not contain any Store in ItemStores."
                        );
                    }
                }
            }




            // ==========================
            // ITEM COMPONENT VALIDATION
            // ==========================

            // Ensure ItemComponents are required for certain ItemTypes
            if (dto.ItemType == "BOM" || dto.ItemType == "BUNDLE" || dto.ItemType == "POSTPACK")
            {
                if (dto.ItemComponents == null || !dto.ItemComponents.Any())
                {
                    throw new ValidationException($"Item Components are required when Item Type is {dto.ItemType}.");
                }
            }


            if (dto.ItemComponents != null && dto.ItemComponents.Any())
            {


                // Count POSTPACK components
                var postpackCount = dto.ItemComponents
                .Count(x => x.ComponentType == "POSTPACK");

                if (postpackCount > 1)
                {
                    throw new ValidationException("Component Type 'POSTPACK' is allowed only once.");
                }


                var validItems = await _context.ItemMasters
                  .Select(x => new { x.Id, x.ItemType, x.ItemDescriptionEn })
                  .ToListAsync();

                foreach (var ic in dto.ItemComponents)
                {
                    // Find item by ID
                    var item = validItems.FirstOrDefault(v => v.Id == ic.ComponentItemId);

                    if (item == null)
                        throw new NotFoundException($"Item Component with ID {ic.ComponentItemId} not found.");

                    // Check allowed item type
                    if (item.ItemType != "GENERAL")
                        throw new ValidationException($"Item Component {item.ItemDescriptionEn} is not allowed. Only GENERAL Item Type is permitted.");


                }

                // Ensure all component types are the same as the parent item type
                var distinctComponentTypes = dto.ItemComponents
                    .Select(x => x.ComponentType)
                    .Distinct()
                    .ToList();

                if (distinctComponentTypes.Count > 1)
                    throw new ValidationException("All Item Components must have the same Component Type.");

                if (distinctComponentTypes.First() != dto.ItemType)
                    throw new ValidationException($"Item Type must match Component Type: {distinctComponentTypes.First()}");


                // Check duplicates by ID
                var duplicateIds = dto.ItemComponents
                    .GroupBy(x => x.ComponentItemId)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .ToList();

                if (duplicateIds.Any())
                {
                    // Convert duplicate IDs → item descriptions
                    var duplicateNames = validItems
                        .Where(v => duplicateIds.Contains(v.Id))
                        .Select(v => v.ItemDescriptionEn)
                        .ToList();

                    throw new ValidationException(
                        $"Duplicate component items found: {string.Join(", ", duplicateNames)}"
                    );
                }





            }




            if (dto.PromotionGroupId != null)
            {
                if (!await _context.PromotionGroups.AnyAsync(x => x.Id == dto.PromotionGroupId))
                    throw new NotFoundException($"Promotion Groups with ID {dto.PromotionGroupId} not found.");
            }
        }



        public async Task<ItemMasterReadDto> CreateAsync(ItemMasterWriteDto dto)
        {
            await ValidateCreateDto(dto);

            // Map DTO → entity
            var payload = _mapper.Map<Models.ItemMaster>(dto);

            payload.Status = "ACTIVE";


            await ExecuteInTransactionAsync(async () =>
            {
                //
                // ============================================
                // 1. SAVE ITEMMASTER (Get ItemId)
                // ============================================
                //
                var itemMasterEntry = await _context.ItemMasters.AddAsync(payload);
                await _context.SaveChangesAsync(); // generate ItemId

                var newItemId = itemMasterEntry.Entity.Id;


                //
                // ============================================
                // 2. CREATE MAPS ITEM BARCODES START
                // ============================================
                //

                var barcodesMapToInsert = new List<ItemBarcodeMap>();

                if (dto.ItemBarcodes != null && dto.ItemBarcodes.Any())
                {
                    foreach (var bc in dto.ItemBarcodes)
                    {

                        var newBarcodeMap = new ItemBarcodeMap
                        {
                            ItemId = newItemId,
                            Barcode = bc.ItemBarcode,
                            BarcodeType = bc.BarcodeType,
                            IsPrimaryBarcode = bc.IsPrimaryBarcode,
                            IsActive = true
                        };

                        barcodesMapToInsert.Add(newBarcodeMap);
                    }

                }

                _context.ItemBarcodeMaps.AddRange(barcodesMapToInsert);
                await _context.SaveChangesAsync();

                //
                // ============================================
                // 2. UPDATE MASTER PRIMARY BARCODE
                // ============================================
                //
                // Find primary among updated + inserted
                var primaryBarcodeRecord = barcodesMapToInsert
                    .FirstOrDefault(x => x.IsPrimaryBarcode);

                int? primaryBarcodeMapId = primaryBarcodeRecord?.Id;

                if (primaryBarcodeMapId.HasValue)
                {
                    itemMasterEntry.Entity.ItemBarcodePrimaryId = primaryBarcodeMapId;
                }


                //
                // ============================================
                // 2. CREATE MAPS ITEM BARCODES END
                // ============================================
                //


                //
                // ============================================
                // 5. CREATE MAPS ITEM STORE MAP START
                // ============================================
                //
                var storeMapToInsert = new List<ItemStoreMap>();

                if (dto.ItemStores != null && dto.ItemStores.Any())
                {
                    foreach (var s in dto.ItemStores)
                    {
                        var newStoreMap = new ItemStoreMap
                        {
                            ItemId = newItemId,
                            StoreId = s.StoreId,
                            StoreGroupId = s.StoreGroupId,
                            IsActive = true,
                            IsSyncPos = false,
                        };

                        storeMapToInsert.Add(newStoreMap);
                    }


                    _context.ItemStoreMaps.AddRange(storeMapToInsert);

                    itemMasterEntry.Entity.Status = "ACTIVE";


                    await _context.SaveChangesAsync();

                }



                //
                // ============================================
                // 3. CREATE MAPS ITEM SUPPLIERS START
                // ============================================
                //
                var suppliersMapToInsert = new List<ItemSupplierMap>();
                var supplierContractMaster = await _context.SupplierContractMasters.Include(x => x.PurchaseTaxRate).ToListAsync();

                if (dto.ItemSuppliers != null && dto.ItemSuppliers.Any())
                {
                    foreach (var itemStore in dto.ItemStores)
                    {
                        
                        foreach (var sm in dto.ItemSuppliers)
                        {
                            var supplierContract = supplierContractMaster.FirstOrDefault(x => x.Id == sm.SupplierContractId);
                            var newSupplierMap = new ItemSupplierMap
                            {
                                ItemId = newItemId,
                                SupplierId = sm.SupplierId,
                                SupplierContractId = sm.SupplierContractId,
                                UnitCostExclTax = sm.UnitCostExclTax,
                                IsPrimary = sm.IsPrimary,
                                PurchaseTaxRatePercentage = supplierContract?.PurchaseTaxRate?.TaxRatePercentage ?? 0,
                                PurchaseTaxId = supplierContract?.PurchaseTaxRateId ?? 0,
                                IsActive = true,
                                StoreId = itemStore.StoreId
                            };

                            suppliersMapToInsert.Add(newSupplierMap);
                        }

                    }
                      

                }

                _context.ItemSupplierMaps.AddRange(suppliersMapToInsert);
                await _context.SaveChangesAsync();

                //
                // ============================================
                // 3. UPDATE MASTER PRIMARY SUPPlIER
                // ============================================
                //
                // Find primary among updated + inserted
                var primarySupplierRecord = suppliersMapToInsert
                    .FirstOrDefault(x => x.IsPrimary);

                int? primarySupplierMapId = primarySupplierRecord?.Id;

                if (primarySupplierMapId.HasValue)
                {
                    itemMasterEntry.Entity.ItemSupplierPrimaryId = primarySupplierMapId;
                }

                await _context.SaveChangesAsync();

                //
                // ============================================
                // 3. CREATE MAPS ITEM SUPPLIERS END
                // ============================================
                //


                //
                // ============================================
                // 4. CREATE MAPS ITEM SELLING PRICE START
                // ============================================
                //


                var sellingPriceMapToInsert = new List<ItemSellingPriceMap>();
                var taxMaster = await _context.TaxMasters.ToListAsync();

                if (dto.ItemSellingPrices != null && dto.ItemSellingPrices.Any())
                {
                    foreach (var itemStore in dto.ItemStores)
                    {
                        
                        foreach (var isp in dto.ItemSellingPrices)
                        {
                            var sellingTax = taxMaster.FirstOrDefault(x => x.Id == isp.TaxRateId);

                            var newSellingPriceMap = new ItemSellingPriceMap
                            {
                                ItemId = newItemId,
                                TaxRateId = isp.TaxRateId,
                                TaxRatePercentage = sellingTax?.TaxRatePercentage ?? 0,
                                PriceIncTax = isp.PriceIncTax,
                                SellPrice = isp.SellPrice,
                                SellingPriceType = isp.SellingPriceType,
                                UnitCostExclTax = primarySupplierRecord?.UnitCostExclTax ?? 0,
                                UnitCostExclTaxId = primarySupplierRecord?.PurchaseTaxId ?? 0,
                                StoreId = itemStore.StoreId,
                                IsPrimary = true
                            };

                            sellingPriceMapToInsert.Add(newSellingPriceMap);
                        }

                    }
                      


                    _context.ItemSellingPriceMaps.AddRange(sellingPriceMapToInsert);
                    await _context.SaveChangesAsync();
                }


                //
                // ============================================
                // 4. UPDATE ITEM MASTER SELLING PRICE
                // ============================================
                //
                var outletPriceRecord = sellingPriceMapToInsert
                   .FirstOrDefault(x => x.SellingPriceType == "OUTLET_PRICE");
                var wholesalePriceRecord = sellingPriceMapToInsert
                    .FirstOrDefault(x => x.SellingPriceType == "WHOLESALE_PRICE");
                var deliveryMartPriceRecord = sellingPriceMapToInsert
                    .FirstOrDefault(x => x.SellingPriceType == "DELIVERY_MART_PRICE");

                int? outletPriceRecordId = outletPriceRecord?.Id;
                int? wholesalePricRecordId = wholesalePriceRecord?.Id;
                int? deliveryMartPriceRecordId = deliveryMartPriceRecord?.Id;

                if (outletPriceRecordId.HasValue)
                {
                    itemMasterEntry.Entity.OutletPriceId = outletPriceRecordId;
                }
                if (wholesalePricRecordId.HasValue)
                {
                    itemMasterEntry.Entity.WholesalePriceId = wholesalePricRecordId;
                }
                if (deliveryMartPriceRecordId.HasValue)
                {
                    itemMasterEntry.Entity.DeliveryMartPriceId = deliveryMartPriceRecordId;
                }

                await _context.SaveChangesAsync();

                //
                // ============================================
                // 4. CREATE MAPS ITEM SELLING PRICE END
                // ============================================
                //


             




                //
                // ============================================
                // 5. CREATE MAPS ITEM SUPPLIERS END
                // ============================================

                //
                // ============================================
                // 6. CREATE MAPS ITEM COMPONENT MAP START
                // ============================================
                //
                var componentsMapToInsert = new List<ItemComponentMap>();

                if (dto.ItemComponents != null && dto.ItemComponents.Any())
                {
                    foreach (var ic in dto.ItemComponents)
                    {
                        var newComponentMap = new ItemComponentMap
                        {
                            ItemId = newItemId,
                            ComponentItemId = ic.ComponentItemId,
                            ComponentType = ic.ComponentType,
                            RequiredQty = ic.RequiredQty,
                            IsActive = true
                        };

                        componentsMapToInsert.Add(newComponentMap);
                    }

                    _context.ItemComponentMaps.AddRange(componentsMapToInsert);



                    await _context.SaveChangesAsync();

                }





                //
                // ============================================
                // 6. CREATE MAPS ITEM COMPONENT END
                // ============================================


                //
                // ============================================
                // 7. REDIS INVALIDATION
                // ============================================
                //
                await _cacheService.DeleteByPrefixAsync("item_master:list:*");
                await _cacheService.DeleteByPrefixAsync("item_image_master:list:*");

                //
                // (OPTIONAL) CACHE THE NEW ITEM
                //
                await _cacheService.SetObjectAsync(
                    $"item_master:{newItemId}",
                    _mapper.Map<ItemMasterReadDto>(itemMasterEntry.Entity),
                    TimeSpan.FromSeconds(1)
                );
            });

            //
            // ============================================
            // 8. RETURN CREATED ITEM DETAIL
            // ============================================
            //

            var item = await GetByIdAsync(payload.Id);


            // #region POS Sync Block using POS Service
            // get store codes and put it as params in sync method to tell sync what are the stores where this item gonna sync with
            // if stores aren't provided to sync process, it will sync to all available stores which set in settings config
            // currently just code using store id instead of code as temporary as a sample, need to update how to correctly get store codes because store model doesn't exposed store code yet
            //   string[] stores = item.ItemStoreMaps?.Select(s => s.Store.Id.ToString()).ToArray() ?? [];

            // map from erp item dto to pos item sync request dto
            //    POSItemSyncDto data = new POSItemSyncRequestMapper().Map(item)!;

            //process the sync
            //    _pos.Sync(POSSyncActions.Test, data, stores);
            //    #endregion


            return item;
        }




        private async Task ValidateUpdateDto(int id, ItemMasterUpdateDto dto)
        {

            //if (!await _context.ItemSubCategories.AnyAsync(x => x.Id == dto.ItemSubCategoryId))
            //    throw new NotFoundException($"Sub Category with ID {dto.ItemSubCategoryId} not found.");

            if (!await _context.ItemSegments.AnyAsync(x => x.Id == dto.ItemSegmentId))
                throw new NotFoundException($"Segment with ID {dto.ItemSegmentId} not found.");

            if (dto.BrandId != null)
            {
                if (!await _context.BrandMasters.AnyAsync(x => x.Id == dto.BrandId))
                    throw new NotFoundException($"Brand with ID {dto.BrandId} not found.");
            }
           

            if (!await _context.UomMasters.AnyAsync(x => x.Id == dto.UomId))
                throw new NotFoundException($"UOM with ID {dto.UomId} not found.");

            bool isOrdering = dto.IsOrdering ?? false;
            bool isSelling = dto.IsSelling ?? false;

            if (!isOrdering && !isSelling)
                throw new ValidationException("The Item must be marked for either Ordering or Selling.");



            // ===============================
            // Validate Barcode IsPrimary Rules
            // ===============================
            if (dto.ItemBarcodes != null && dto.ItemBarcodes.Any())
            {
                var primaryCount = dto.ItemBarcodes.Count(x => x.IsPrimaryBarcode == true);

                if (primaryCount == 0)
                    throw new ValidationException("At least one barcode must be marked as primary.");

                if (primaryCount > 1)
                    throw new ValidationException("Only one barcode can be marked as primary.");
            }

            // ==========================
            // BARCODE VALIDATION
            // ==========================

            if (dto.ItemBarcodes != null && dto.ItemBarcodes.Any())
            {
                foreach (var barcode in dto.ItemBarcodes)
                {
                    if (string.IsNullOrWhiteSpace(barcode.ItemBarcode))
                        throw new ValidationException("The Item Barcode is required.");

                    if (barcode.ItemBarcode.Length > 13)
                        throw new ValidationException("Item Barcode must be 13 characters or less.");

                    if (string.IsNullOrWhiteSpace(barcode.BarcodeType))
                        throw new ValidationException("The Barcode Type is required.");

                    if (barcode.BarcodeType != "IN_HOUSE_BARCODE" &&
                        barcode.BarcodeType != "SUPPLIER_BARCODE")
                    {
                        throw new ValidationException("The Barcode Type must be IN_HOUSE_BARCODE or SUPPLIER_BARCODE.");
                    }
                }
            }


            // ==========================
            // SUPPLIER + CONTRACT VALIDATION
            // ==========================
            if (dto.ItemSuppliers != null && dto.ItemSuppliers.Any())
            {
                // preload all contract IDs to minimize DB calls
                var validContractIds = await _context.SupplierContractMasters
                    .Select(x => x.Id)
                    .ToListAsync();

                var validSupplierIds = await _context.SupplierMasters
                    .Select(x => x.Id)
                    .ToListAsync();

                foreach (var supplier in dto.ItemSuppliers)
                {
                    // Supplier exists?
                    if (!validSupplierIds.Contains(supplier.SupplierId))
                        throw new NotFoundException($"Supplier with ID {supplier.SupplierId} not found.");

                    // Supplier contract exists?
                    if (!validContractIds.Contains(supplier.SupplierContractId))
                        throw new NotFoundException($"Supplier Contract with ID {supplier.SupplierContractId} not found.");

                    // Optional (BEST PRACTICE):
                    // Ensure contract belongs to that supplier
                    var belongs = await _context.SupplierContractMasters
                        .AnyAsync(x => x.Id == supplier.SupplierContractId &&
                                       x.SupplierId == supplier.SupplierId);

                    if (!belongs)
                    {
                        throw new ValidationException(
                            $"Supplier Contract ID {supplier.SupplierContractId} does not belong to Supplier ID {supplier.SupplierId}."
                        );
                    }
                }
            }

            // ===============================
            // Validate Supplier IsPrimary Rules
            // ===============================
            if (dto.ItemSuppliers != null && dto.ItemSuppliers.Any())
            {
                var primaryCount = dto.ItemSuppliers.Count(x => x.IsPrimary == true);

                if (primaryCount == 0)
                    throw new ValidationException("At least one supplier must be marked as primary.");

                //if (primaryCount > 1)
                //    throw new ValidationException("Only one supplier can be marked as primary.");
            }


            // ==========================
            // SELLING PRICE VALIDATION
            // ==========================


            if (dto.ItemSellingPrices != null && dto.ItemSellingPrices.Any())
            {
                // Required price types
                var requiredTypes = new List<string>
                {
                    "OUTLET_PRICE",
                    "WHOLESALE_PRICE",
                    "DELIVERY_MART_PRICE"
                };

                // Extract what user submitted
                var submittedTypes = dto.ItemSellingPrices
                    .Select(x => x.SellingPriceType)
                    .Distinct()
                    .ToList();

                // Check if all required exist
                var missingTypes = requiredTypes.Except(submittedTypes).ToList();

                if (missingTypes.Any())
                {
                    throw new ValidationException(
                        $"Missing required selling price types: {string.Join(", ", missingTypes)}"
                    );
                }

                // 2️⃣ Must have exactly 3 records
                if (dto.ItemSellingPrices.Count != 3)
                {
                    throw new ValidationException("Exactly 3 selling price records are required.");
                }


                // Load all required tax IDs found in request
                var requestedTaxIds = dto.ItemSellingPrices
                    .Select(x => x.TaxRateId)
                    .Distinct()
                    .ToList();

                // Load all tax masters matching those IDs
                var taxMasters = await _context.TaxMasters
                    .Where(x => requestedTaxIds.Contains(x.Id))
                    .ToListAsync();

                foreach (var spm in dto.ItemSellingPrices)
                {
                    var tax = taxMasters.FirstOrDefault(x => x.Id == spm.TaxRateId);

                    if (tax == null)
                        throw new NotFoundException($"Tax Rate with ID {spm.TaxRateId} not found.");

                    if (tax.TaxType != "OUTPUT_TAX")
                        throw new ValidationException(
                            $"Tax Rate '{tax.Id}' must be of type OUTPUT_TAX, but found {tax.TaxType}."
                        );
                }
            }


            // ==========================
            // ITEM STORE MAP VALIDATION
            // ==========================
            if (dto.ItemStores != null && dto.ItemStores.Any())
            {
                // Load stores with names
                var storeMasters = await _context.StoreMasters
                    .Select(x => new { x.Id, x.StoreGroupId, x.StoreNameEn })
                    .ToListAsync();

                // Load store groups with names
                var storeGroups = await _context.StoreGroups
                    .Select(x => new { x.Id, x.StoreGroupName })
                    .ToListAsync();

                var validStoreGroupIds = storeGroups.Select(x => x.Id).ToHashSet();

                var dtoStoreIds = dto.ItemStores.Select(x => x.StoreId).ToHashSet();
                var dtoStoreGroupIds = dto.ItemStores.Select(x => x.StoreGroupId).ToHashSet();

                foreach (var s in dto.ItemStores)
                {
                    var store = storeMasters.FirstOrDefault(x => x.Id == s.StoreId);
                    if (store == null)
                        throw new NotFoundException($"Store with ID {s.StoreId} not found.");

                    // Find group names
                    var dtoGroup = storeGroups.FirstOrDefault(g => g.Id == s.StoreGroupId);
                    var actualGroup = storeGroups.FirstOrDefault(g => g.Id == store.StoreGroupId);

                    // 2️⃣ Store Group exists?
                    if (dtoGroup == null)
                        throw new NotFoundException($"Store Group with ID {s.StoreGroupId} not found.");

                    // 3️⃣ Store's actual group must appear in DTO
                    if (!dtoStoreGroupIds.Contains(store.StoreGroupId))
                    {
                        throw new ValidationException(
                            $"Store \"{store.StoreNameEn}\" belongs to Store Group \"{actualGroup?.StoreGroupName}\", " +
                            $"but this Store Group is missing in ItemStores."
                        );
                    }

                    // 5️⃣ NEW RULE: Cannot assign store to the wrong group
                    //if (s.StoreGroupId != store.StoreGroupId)
                    //{
                    //    throw new ValidationException(
                    //        $"Store \"{store.StoreNameEn}\" cannot be assigned to Store Group \"{dtoGroup.StoreGroupName}\" " +
                    //        $"because it belongs to Store Group \"{actualGroup?.StoreGroupName}\"."
                    //    );
                    //}
                }

                // 4️⃣ Each StoreGroup must have at least 1 store
                foreach (var groupId in dtoStoreGroupIds)
                {
                    var groupInfo = storeGroups.FirstOrDefault(g => g.Id == groupId);

                    bool hasStoreInGroup = dto.ItemStores.Any(x =>
                        storeMasters.Any(sm => sm.Id == x.StoreId && sm.StoreGroupId == groupId));

                    if (!hasStoreInGroup)
                    {
                        throw new ValidationException(
                            $"Store Group \"{groupInfo?.StoreGroupName}\" is included but does not contain any Store in ItemStores."
                        );
                    }
                }
            }


            if (dto.PromotionGroupId != null)
            {
                if (!await _context.PromotionGroups.AnyAsync(x => x.Id == dto.PromotionGroupId))
                    throw new NotFoundException($"Promotion Groups with ID {dto.PromotionGroupId} not found.");
            }


        }

        public async Task<ItemMasterReadDto> UpdateAsync(int id, ItemMasterUpdateDto dto)
        {


            await ValidateUpdateDto(id, dto);



            // --- Update Logic and Transaction ---
            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    // 1. Load existing item
                    var payload = await _context.ItemMasters
                        .Include(x => x.ItemStoreMaps)
                        .FirstOrDefaultAsync(x => x.Id == id);

                    

                    if (payload == null)
                        throw new KeyNotFoundException($"Item with ID {id} not found");

                    // 1. Update scalar fields
                    _mapper.Map(dto, payload);

                    await _context.SaveChangesAsync();

                    //
                    // ============================================
                    // 2. CREATE MAPS ITEM BARCODE START
                    // ============================================
                    //

                    var existingBarcodeMaps = await _context.ItemBarcodeMaps
                        .Where(x => x.ItemId == id)
                        .ToListAsync();

                    var barcodeMapsToInsert = new List<ItemBarcodeMap>();

                    if (dto.ItemBarcodes != null && dto.ItemBarcodes.Any())
                    {
                        foreach (var bc in dto.ItemBarcodes)
                        {
                            var existing = existingBarcodeMaps.FirstOrDefault(x =>
                                x.ItemId == id &&
                                x.Barcode == bc.ItemBarcode
                            );

                            if (existing != null)
                            {
                                // -------------------------
                                // UPDATE EXISTING RECORD
                                // -------------------------
                                existing.BarcodeType = bc.BarcodeType;
                                existing.IsPrimaryBarcode = bc.IsPrimaryBarcode;
                                existing.IsActive = bc.IsActive;

                            }
                            else
                            {
                                // -------------------------
                                // INSERT NEW RECORD
                                // -------------------------
                                var newBarcodeMap = new ItemBarcodeMap
                                {
                                    ItemId = id,
                                    Barcode = bc.ItemBarcode,
                                    BarcodeType = bc.BarcodeType,
                                    IsPrimaryBarcode = bc.IsPrimaryBarcode,
                                    IsActive = true
                                };

                                barcodeMapsToInsert.Add(newBarcodeMap);
                            }
                        }
                    }

                    if (barcodeMapsToInsert.Any())
                        await _context.ItemBarcodeMaps.AddRangeAsync(barcodeMapsToInsert);

                    await _context.SaveChangesAsync();

                    // Find primary among updated + inserted
                    var primaryBarcodeRecord = existingBarcodeMaps
                        .Concat(barcodeMapsToInsert)
                        .FirstOrDefault(x => x.IsPrimaryBarcode);

                    int? primaryBarcodeMapId = primaryBarcodeRecord?.Id;

                    //
                    // ============================================
                    // 2. CREATE MAPS ITEM BARCODE END
                    // ============================================
                    //


                    //
                    // ============================================
                    // 3. CREATE MAPS ITEM SUPPLIERS START
                    // ============================================
                    //
                    //var existingSupplierMaps = await _context.ItemSupplierMaps
                    //    .Where(x => x.ItemId == id)
                    //    .ToListAsync();

                    //var suppliersMapToInsert = new List<ItemSupplierMap>();
                    //if (dto.ItemSuppliers != null && dto.ItemSuppliers.Any())
                    //{
                    //    foreach (var sm in dto.ItemSuppliers)
                    //    {
                    //        var existing = existingSupplierMaps.FirstOrDefault(x =>
                    //            x.ItemId == id &&
                    //            x.SupplierId == sm.SupplierId &&
                    //            x.SupplierContractId == sm.SupplierContractId
                    //        );

                    //        if (existing != null)
                    //        {
                    //            // -------------------------
                    //            // UPDATE EXISTING RECORD
                    //            // -------------------------
                    //            existing.UnitCostExclTax = sm.UnitCostExclTax;
                    //            existing.IsPrimary = sm.IsPrimary;
                    //            existing.IsActive = sm.IsActive;
                    //        }
                    //        else
                    //        {
                    //            // -------------------------
                    //            // INSERT NEW RECORD
                    //            // -------------------------
                    //            var newSupplierMap = new ItemSupplierMap
                    //            {
                    //                ItemId = id,
                    //                SupplierId = sm.SupplierId,
                    //                SupplierContractId = sm.SupplierContractId,
                    //                UnitCostExclTax = sm.UnitCostExclTax,
                    //                IsPrimary = sm.IsPrimary,
                    //                IsActive = true
                    //            };

                    //            suppliersMapToInsert.Add(newSupplierMap);
                    //        }
                    //    }
                    //}

                    //if (suppliersMapToInsert.Any())
                    //    await _context.ItemSupplierMaps.AddRangeAsync(suppliersMapToInsert);

                    //await _context.SaveChangesAsync();

                    //// Find primary among updated + inserted
                    //var primarySupplierRecord = existingSupplierMaps
                    //    .Concat(suppliersMapToInsert)
                    //    .FirstOrDefault(x => x.IsPrimary);

                    //int? primarySupplierMapId = primarySupplierRecord?.Id;

                    //
                    // ============================================
                    // 3. CREATE MAPS ITEM SUPPLIERS END
                    // ============================================
                    //


                    //
                    // ============================================
                    // 4. CREATE MAPS ITEM SELLING PRICE START
                    // ============================================
                    //
                    //var existingSellingPriceMaps = await _context.ItemSellingPriceMaps
                    //    .Where(x => x.ItemId == id)
                    //    .ToListAsync();

                    //var sellingPriceMapToInsert = new List<ItemSellingPriceMap>();
                    //var taxMaster = await _context.TaxMasters.ToListAsync();

                    //if (dto.ItemSellingPrices != null && dto.ItemSellingPrices.Any())
                    //{
                    //    foreach (var isp in dto.ItemSellingPrices)
                    //    {
                    //        var existing = existingSellingPriceMaps.FirstOrDefault(x =>
                    //              x.ItemId == id &&
                    //              x.SellingPriceType == isp.SellingPriceType
                    //          );

                    //        var sellingTax = taxMaster.FirstOrDefault(x => x.Id == isp.TaxRateId);

                    //        if (existing != null)
                    //        {
                    //            existing.TaxRateId = isp.TaxRateId;
                    //            existing.TaxRatePercentage = sellingTax?.TaxRatePercentage ?? 0;
                    //            existing.PriceIncTax = isp.PriceIncTax;
                    //            existing.SellPrice = isp.SellPrice;
                    //            //existing.SellingPriceType = isp.SellingPriceType;
                    //            existing.UnitCostExclTax = primarySupplierRecord?.UnitCostExclTax ?? 0;
                    //            existing.UnitCostExclTaxId = primarySupplierRecord?.PurchaseTaxId ?? null;
                    //        }
                    //        else
                    //        {
                    //            var newSellingPriceMap = new ItemSellingPriceMap
                    //            {
                    //                ItemId = id,
                    //                TaxRateId = isp.TaxRateId,
                    //                TaxRatePercentage = sellingTax?.TaxRatePercentage ?? 0,
                    //                PriceIncTax = isp.PriceIncTax,
                    //                SellPrice = isp.SellPrice,
                    //                SellingPriceType = isp.SellingPriceType,
                    //                UnitCostExclTax = primarySupplierRecord?.UnitCostExclTax ?? 0,
                    //                UnitCostExclTaxId = primarySupplierRecord?.PurchaseTaxId ?? null,

                    //            };

                    //            sellingPriceMapToInsert.Add(newSellingPriceMap);

                    //        }


                    //    }

                    //}



                    //if (sellingPriceMapToInsert.Any())
                    //    await _context.ItemSellingPriceMaps.AddRangeAsync(sellingPriceMapToInsert);

                    //await _context.SaveChangesAsync();

                    //
                    // ============================================
                    // 4. UPDATE ITEM MASTER SELLING PRICE
                    // ============================================
                    //
                    //var outletPriceRecord = sellingPriceMapToInsert
                    //   .FirstOrDefault(x => x.SellingPriceType == "OUTLET_PRICE");
                    //var wholesalePriceRecord = sellingPriceMapToInsert
                    //    .FirstOrDefault(x => x.SellingPriceType == "WHOLESALE_PRICE");
                    //var deliveryMartPriceRecord = sellingPriceMapToInsert
                    //    .FirstOrDefault(x => x.SellingPriceType == "DELIVERY_MART_PRICE");

                    //int? outletPriceRecordId = outletPriceRecord?.Id;
                    //int? wholesalePricRecordId = wholesalePriceRecord?.Id;
                    //int? deliveryMartPriceRecordId = deliveryMartPriceRecord?.Id;

                    //if (outletPriceRecordId.HasValue)
                    //{
                    //    payload.OutletPriceId = outletPriceRecordId;
                    //}
                    //if (wholesalePricRecordId.HasValue)
                    //{
                    //    payload.WholesalePriceId = wholesalePricRecordId;
                    //}
                    //if (deliveryMartPriceRecordId.HasValue)
                    //{
                    //    payload.DeliveryMartPriceId = deliveryMartPriceRecordId;
                    //}

                    //await _context.SaveChangesAsync();

                    //
                    // ============================================
                    // 4. CREATE MAPS ITEM SELLING PRICE END
                    // ============================================
                    //


                    //
                    // ============================================
                    // 5. CREATE MAPS ITEM STORE START
                    // ============================================
                    //
                    // DTO is the source of truth
                    var dtoStoreIds = dto.ItemStores
                        .Select(x => x.StoreId)
                        .ToHashSet();

                    // Get tracked children from payload
                    var toRemove = payload.ItemStoreMaps
                        .Where(x => !dtoStoreIds.Contains(x.StoreId))
                        .ToList();

                    // 🔥 DELETE via DbSet (NOT navigation)
                    _context.ItemStoreMaps.RemoveRange(toRemove);

                    var existingStoreMaps = await _context.ItemStoreMaps
                        .Where(x => x.ItemId == id)
                        .ToListAsync();

                    var storesMapToInsert = new List<ItemStoreMap>();


                    var itemActiveStoreIds = existingStoreMaps.Select(x => x.StoreId).ToList();

                    var itemStoreToinActive = await _context.ItemStoreMaps
                        .Where(x => x.ItemId == id)
                        .Where(x => !itemActiveStoreIds.Contains(x.StoreId))
                        .ToListAsync();

                    if (dto.ItemStores != null && dto.ItemStores.Any())
                    {
                        foreach (var s in dto.ItemStores)
                        {
                            var existing = existingStoreMaps.FirstOrDefault(x =>
                                x.ItemId == id &&
                                x.StoreId == s.StoreId
                            );

                            if (existing != null)
                            {
                                // -------------------------
                                // UPDATE EXISTING RECORD
                                // -------------------------

                                existing.IsActive = true;
                                existing.IsSyncPos = false;
                            }
                            else
                            {
                                // -------------------------
                                // INSERT NEW RECORD
                                // -------------------------
                                var newStoreMap = new ItemStoreMap
                                {
                                    ItemId = id,
                                    StoreId = s.StoreId,
                                    StoreGroupId = s.StoreGroupId,
                                    IsActive = true,
                                    IsSyncPos = false
                                };

                                storesMapToInsert.Add(newStoreMap);
                            }
                        }
                    }

                    if (storesMapToInsert.Any())
                        await _context.ItemStoreMaps.AddRangeAsync(storesMapToInsert);

                    if(itemStoreToinActive.Count() > 0)
                    {
                        foreach (var itemStoreI in itemStoreToinActive)
                        {
                            itemStoreI.IsActive = false;
                        }
                    }


                    await _context.SaveChangesAsync();


                    //
                    // ============================================
                    // 5. CREATE MAPS ITEM STORE END
                    // ============================================
                    //




                    // 6. Update ItemMaster Primary Barcode
                    if (primaryBarcodeMapId.HasValue)
                    {
                        await _context.ItemMasters
                            .Where(x => x.Id == id)
                            .ExecuteUpdateAsync(setter =>
                                setter.SetProperty(p => p.ItemBarcodePrimaryId, primaryBarcodeMapId.Value)

                                );
                    }

                    //if (primarySupplierMapId.HasValue)
                    //{
                    //    await _context.ItemMasters
                    //        .Where(x => x.Id == id)
                    //        .ExecuteUpdateAsync(setter =>
                    //            setter.SetProperty(p => p.ItemSupplierPrimaryId, primarySupplierMapId.Value)

                    //            );
                    //}





                    // 4. Clear redis Cache
                    await _cacheService.DeleteByPrefixAsync("item_master:list:*");
                });
            }
            // --- Specialized Error Handling (Mapping to Custom Exceptions) ---
            catch (KeyNotFoundException ex)
            {
                // Throws NotFoundException which your global handler converts to 404
                throw new NotFoundException(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                // Check for the Npgsql exception type
                if (ex.InnerException is Npgsql.PostgresException postgresEx)
                {
                    // 1. Handle Unique Violation (Code 23505)
                    if (postgresEx.SqlState == "23505")
                    {
                        throw new ValidationException($"A unique record already exists in the system.");

                    }


                    // 2. Handle Check Violation (Code 23514)
                    else if (postgresEx.SqlState == "23514")
                    {
                        // The constraint name is available in postgresEx.ConstraintName
                        // The violation details are in postgresEx.Detail




                        throw new ValidationException("Data entered violates a required rule.");


                    }
                    else
                    {
                        // Add the SQL State and Constraint Name to the message for easier debugging/logging
                        var debugMessage = $"Unhandled PostgreSQL error. SQLState: {postgresEx.SqlState}, Constraint: {postgresEx.ConstraintName}, Detail: {postgresEx.Detail}";

                        // Throw a generic Internal Server Error to the user
                        throw new InternalServerException("An unexpected database integrity error occurred. Please contact support.", new Exception(debugMessage));
                    }


                }

                // Default catch for any other DbUpdateException (e.g., connection issues, other integrity errors)
                throw new InternalServerException("An unexpected database error occurred, and the transaction was rolled back.");
            }
            catch (Exception)
            {
                throw new InternalServerException("An unexpected internal error occurred during creation, and the transaction was rolled back.");


            }

            // --- Success Response ---
            // Return the updated Item Division
            return await GetByIdAsync(id);
        }

        public async Task<ItemImageReadDto> CreateItemImageAsync(ItemImageWriteDto dto)
        {

            if (!await _context.ItemMasters.AnyAsync(x => x.Id == dto.ItemId))
                throw new NotFoundException($"Item with ID {dto.ItemId} not found.");

            // Map DTO to entity
            var payload = _mapper.Map<Models.ItemImage>(dto);


            try
            {
                await ExecuteInTransactionAsync(async () =>
                {
                    var fileDto = new FileLocationWriteDto
                    {
                        File = dto.Image,
                        FilePath = "ItemImage",
                        RefId = dto.ItemId
                    };
                    var file = await _fileLocationRepository.CreateAsync(fileDto);

                    if (file == null)
                    {
                        throw new NotFoundException("Failed to update item!");

                    }

                    payload.FileLocationId = file.Data[0].Id;

                    // 1. STAGE: Add the new entity
                    if (payload.IsPrimary)
                    {
                        await _context.ItemImages
                            .Where(x => x.ItemId == payload.ItemId && x.IsPrimary)
                            .ExecuteUpdateAsync(x => x.SetProperty(p => p.IsPrimary, false));

                    }


                    // 1. STAGE: Add the new entity
                    var itemImage = await _context.ItemImages.AddAsync(payload);
                    await _context.SaveChangesAsync();

                    var newImageId = itemImage.Entity.Id;

                    if (payload.IsPrimary)
                    {
                        await _context.ItemMasters
                           .Where(x => x.Id == payload.ItemId)
                           .ExecuteUpdateAsync(x => x
                               .SetProperty(p => p.ItemImagePrimaryId, newImageId));
                    }

                    // Clear redis cache
                    await _cacheService.DeleteByPrefixAsync("item_master:list:*");


                    const string ListItemImageCachePrefix = "item_image_master:list:*";
                    await _cacheService.DeleteByPrefixAsync(ListItemImageCachePrefix);

                });


            }
            catch (KeyNotFoundException ex)
            {
                // Handles the error thrown inside the transaction for missing Permission IDs

                throw new NotFoundException(ex.Message);

            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("item_primary_barcode_unique") == true)
            {
                throw new ConflictException("Primary image already exists for this item.");
            }
            catch (Exception)
            {
                throw new InternalServerException("An unexpected internal error occurred during creation, and the transaction was rolled back.");


            }

            // 4. Return the created user
            if (payload == null)
            {
                throw new InternalServerException("Internal error: object was not created after commit.");

            }




            // Return the created
            return await ItemImageGetByIdAsync(payload.Id);
        }


        public async Task<ItemImageReadDto> ItemImageGetByIdAsync(int id)
        {

            var entity = await _context.ItemImages
                .FirstOrDefaultAsync(c => c.Id == id);

            // Check for Not Found
            if (entity == null)
            {
                throw new NotFoundException($"Item Image with ID {id} not found.");
            }

            // 2. Map the Entity to the DTO
            var readDto = _mapper.Map<ItemImageReadDto>(entity);



            // 4. Return the DTO directly (success path, returns 200 OK from controller)
            return readDto;
        }

        public async Task<PagedResponse<IEnumerable<ItemImageReadDto>>> GetAllItemImageAsync(string? search, PaginationFilter pageFilter, ItemImageFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key based on all request parameters
            string cacheKey = CreateItemImageCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the final PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<ItemImageReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with the original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.ItemImages
                    .Include(x => x.FileLocation)
                    .AsQueryable();



                if (filter.ItemId != null)
                {
                    queryable = queryable.Where(x => x.ItemId == filter.ItemId);
                }

                if (filter.IsIncludePrimary == false)
                {
                    queryable = queryable.Where(x => x.IsPrimary == false);
                }



                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .OrderByDescending(x => x.Id)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<ItemImageReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse<ItemImageReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");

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


        public async Task<BaseResponse<string>> DeleteItemImageAsync(List<int> itemImageId)
        {
            try
            {

                await ExecuteInTransactionAsync(async () =>
                {
                    // Fetch all matching records
                    var itemImages = await _context.ItemImages
                    .Where(x => itemImageId.Contains(x.Id))
                    .ToListAsync();

                    if (!itemImages.Any())
                    {
                        throw new NotFoundException("No files found to delete.");

                    }

                    // Remove all records from the database
                    //_context.ItemImages.RemoveRange(itemImages);
                    //await _context.SaveChangesAsync();

                    // Optional: delete physical files if needed
                    foreach (var img in itemImages)
                    {
                        if (img.IsPrimary == true)
                        {
                            var itemMaster = _context.ItemMasters.FirstOrDefault(x => x.Id == img.ItemId);
                            if (itemMaster != null)
                                itemMaster.ItemImagePrimaryId = null;
                        }
                        await _fileLocationRepository.DeleteAsync(img.FileLocationId);
                    }




                });


                return BaseResponse<string>.Success("Item Images deleted successfully.", null);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while deleting files: {ex.Message}");
                throw new InternalServerException("An error occurred while deleting the files.");
            }
        }


        public async Task<BaseResponse<string>> UpdateStatusAsync(ItemStatusUpdateDto dto)
        {
            List<Models.ItemMaster> existingItems = [];
            await ExecuteInTransactionAsync(async () =>
            {

                // Load all item masters that match the provided IDs
                existingItems = await _context.ItemMasters.Include(itm => itm.ItemStoreMaps)
                    .Where(x => dto.ItemId.Contains(x.Id))
                    .ToListAsync();

                // If no items exist, return or throw error
                if (!existingItems.Any())
                    throw new NotFoundException("No items found for the given ItemId list.");

                // Update each item
                foreach (var item in existingItems)
                {
                    item.Status = dto.Status;

                    if (dto.Status == "HOLD_ORDER")
                    {
                        // -----------------------------
                        // VALIDATION: both dates required
                        // -----------------------------
                        if (dto.HoldOrderFromDate == null || dto.HoldOrderToDate == null)
                            throw new ValidationException("HoldOrderFromDate and HoldOrderToDate are required when status is HOLD_ORDER.");

                        // Update dates
                        item.HoldOrderFromDate = dto.HoldOrderFromDate;
                        item.HoldOrderToDate = dto.HoldOrderToDate;


                    }
                    else
                    {
                        // Optional: Clear hold dates if status is NOT HOLD_ORDER
                        item.HoldOrderFromDate = null;
                        item.HoldOrderToDate = null;
                    }
                    foreach (var store in item.ItemStoreMaps) store.IsSyncPos = false;
                }

                // Save changes (EF is already tracking `existingItems`)
                await _context.SaveChangesAsync();


                //try
                //{
                //    var groups = existingItems.SelectMany(itm => itm.ItemStoreMaps.Select(m => new { store = m, itm })).GroupBy(itm => itm.store.Store.StoreCode).ToArray();
                //    foreach (var group in groups)
                //    {
                //        await _pos.Sync(POSSyncActions.UpdateItemsStatus, group.Select(g => (g.itm.ItemCode, g.itm.Status!)).ToArray(), [group.Key]);
                //    }
                //}
                //catch (Exception) { }


                // 4. Clear redis Cache
                await _cacheService.DeleteByPrefixAsync("item_master:list:*");
            });

            #region POS Sync
            //if (existingItems.Count > 0 && !string.IsNullOrEmpty(dto.Status))
            //{
            //    try
            //    {
            //        (string sku, string status)[] input = [.. existingItems.Select(d => (d.ItemCode, dto.Status))];
            //        //await _pos.UpdateItemsStatus(input, _posGroup.Url, _posGroup.Tenants.First());
            //        await _pos.Sync(POSSyncActions.UpdateItemsStatus, input, );
            //    }
            //    catch (Exception e)
            //    {
            //        await _pos.WriteError(e);
            //    }
            //}
            #endregion

            // --- Success Response ---
            return BaseResponse<string>.Success("Item status update successfully.", null);

        }

        public async Task<bool> PosSyncStatusAsync(string storeCode, string[] itemCodes, CancellationToken token = default)
        {
            var stores = await _context.ItemStoreMaps.Include(s => s.Item).Include(s => s.Store).Where(s => s.Store.StoreCode == storeCode && itemCodes.Contains(s.Item.ItemCode)).ToArrayAsync(token);
            if (stores.Length < 1) return true;
            foreach (var s in stores) s.IsSyncPos = true;
            await _context.SaveChangesAsync(token);
            return true;
        }

        public async Task<InventoryStockBalanceReadDto> GetInventoryStockBalance(int ItemId, string BatchNumber)
        {

            var readDto = new InventoryStockBalanceReadDto();

            var entity = await _context.InventoryStockBalances.Include(x=>x.Batch)
                .FirstOrDefaultAsync(s => s.ItemId == ItemId && s.Batch != null && s.Batch.BatchNo == BatchNumber);

            readDto = _mapper.Map<InventoryStockBalanceReadDto>(entity);


            return readDto;


        }
    }
}

