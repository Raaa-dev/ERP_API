using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Security.Cryptography; // For cache key hashing
using System.Text;
using System.Text; // For cache key hashing
using System.Text.Json; // For serialization
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.PermissionGroup.Dto;
using CMG_Retail_ERP_Service.Services.Redis;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.PermissionGroup
{
    public class PermissionGroupRepository : IPermissionGroupRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        private readonly IRedisCacheService _cacheService;

        public PermissionGroupRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository, IRedisCacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
            _cacheService = cacheService;
        }

        private string CreateCacheKey(string search, PaginationFilter pageFilter, PermissionGroupFilterDto filter)
        {
            // Combine all parameters into a single string for hashing
            var input = $"permissiongroups:{pageFilter.PageNo}:{pageFilter.PageSize}|{search?.ToLower() ?? ""}|{JsonSerializer.Serialize(filter)}";

            // Hash the input string to create a short, consistent key
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return "permissiongroups:list:" + Convert.ToHexString(hashBytes);
            }
        }

        public async Task<PagedResponse<IEnumerable<PermissionGroupReadDto>>> GetAllAsync(
          string? search,
          PaginationFilter pageFilter,
          PermissionGroupFilterDto filter)
        {
            // 1. 🆕 Generate a unique cache key
            string cacheKey = CreateCacheKey(search, pageFilter, filter);

            try
            {
                // 2. 🆕 ATTEMPT CACHE READ: Retrieve the PagedResponse object from Redis
                var cachedResponse = await _cacheService.GetObjectAsync<PagedResponse<IEnumerable<PermissionGroupReadDto>>>(cacheKey);

                if (cachedResponse != null)
                {
                    // CACHE HIT: Return the result immediately
                    return cachedResponse;
                }

                // 3. CACHE MISS: Proceed with your original database logic
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.PermissionGroups.AsQueryable();

                // --- Filtering Logic (Stays the same) ---
                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x =>
                        x.NameEn.ToLower().Contains(val) ||
                        x.NameKh.ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }
                else
                {
                    // Default: only get active groups
                    queryable = queryable.Where(x => x.IsActive == true);
                }

                queryable = queryable.Where(pg => pg.Parent == null);

                // Include only active permissions
                queryable = queryable.Include(pg => pg.Permissions

                    .Where(p => p.IsActive == true))
                    .Include(p => p.InverseParent)
                        .ThenInclude(p => p.Permissions);
                    


                // --- 🎯 NEW ORDERING LOGIC APPLIED HERE 🎯 ---
                queryable = queryable
                    // Primary Order: Put main groups (parent_id == null) first
                    .OrderBy(pg => pg.ParentId == null) // In EF Core, bool is sorted (false, true). We want NULL/Main groups first, so ordering by 'Is Null' being FALSE puts non-nulls first. We invert this logic below.
                    .OrderByDescending(pg => pg.ParentId == null) // 💡 True (Is Main Group) comes before False (Is Child Group)

                    // Secondary Order: Order by the parent group's display order.
                    .ThenBy(pg => pg.ParentId)

                    // Tertiary Order: Order by the display_order column within the main group or the child group.
                    .ThenBy(pg => pg.DisplayOrder);

                // --- End of Ordering ---


                var totalRecord = await queryable.CountAsync();

                var resultList = await queryable
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize)
                    .AsSplitQuery()
                    .ToListAsync();

                // 🔥 FIX ORDERING HERE
                foreach (var pg in resultList)
                {
                    pg.Permissions = pg.Permissions
                        .OrderBy(p => p.DisplayOrder)
                        .ToList();

                    pg.InverseParent = pg.InverseParent
                        .OrderBy(c => c.DisplayOrder)
                        .Select(c =>
                        {
                            c.Permissions = c.Permissions
                                .OrderBy(p => p.DisplayOrder)
                                .ToList();
                            return c;
                        })
                        .ToList();
                }

                var result = _mapper.Map<IEnumerable<PermissionGroupReadDto>>(resultList);

                // 4. Build the final PagedResponse
                var pagedResponse = PaginationHelper.CreatePagedResponse(result, pageFilter, totalRecord, _uriRepository, route ?? "");

                // 5. 🆕 CACHE WRITE: Store the final, complete PagedResponse object in Redis
                await _cacheService.SetObjectAsync(cacheKey, pagedResponse, TimeSpan.FromSeconds(1));

                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public Task<PermissionGroupReadDto> GetByIdAsync(int id)
        {
            var result = _context.PermissionGroups.Include(c => c.Permissions).FirstOrDefault(c => c.Id == id);
            var permisstionGroup = _mapper.Map<PermissionGroupReadDto>(result);
            return Task.FromResult(permisstionGroup);
        }

        public async Task<PermissionGroupReadDto> CreateAsync(PermissionGroupWriteDto dto)
        {

            // Map DTO to entity
            var permisstionGroup = _mapper.Map<Models.PermissionGroup>(dto);

            // Add and save the new 
            await _context.PermissionGroups.AddAsync(permisstionGroup);
            await _context.SaveChangesAsync();

            // Return the created
            return await GetByIdAsync(permisstionGroup.Id);
        }

        public async Task<PermissionGroupReadDto> UpdateAsync(int id, PermissionGroupUpdateDto dto)
        {
            try
            {
                // Find the existing
                var permissionGroup = await _context.PermissionGroups.FirstOrDefaultAsync(x => x.Id == id)
                           ?? throw new NotFoundException($"Cannot find Permission Group with Id {id}!");

                _mapper.Map(dto, permissionGroup);

                // Save the changes to the database
                await _context.SaveChangesAsync();

                // Return the updated
                return await GetByIdAsync(permissionGroup.Id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    
    }
}
