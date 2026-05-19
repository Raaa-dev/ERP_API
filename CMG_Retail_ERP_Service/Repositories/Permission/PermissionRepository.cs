using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.UserPermission.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.Permission
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        public PermissionRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
        }
        public async Task<PagedResponse<IEnumerable<PermissionReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, PermissionFilter filter)
        {
            try
            {
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.Permissions.AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    var val = search.ToLower();
                    queryable = queryable.Where(x => (x.NameEn).ToLower().Contains(val) || (x.NameKh).ToLower().Contains(val));
                }

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }

                queryable = queryable.Include(c => c.Roles).Include(c => c.Users);
                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    //.Include(c => c.Roles)
                    //.Include(c => c.Users)
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<PermissionReadDto>>(resultList);
                var pagedResponse = PaginationHelper.CreatePagedResponse<PermissionReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");
                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Task<PermissionReadDto> GetByIdAsync(int id)
        {
            var result = _context.Permissions.Include(c => c.Users).Include(c => c.Roles).FirstOrDefault(c => c.Id == id);

            var permission = _mapper.Map<PermissionReadDto>(result);
            return Task.FromResult(permission);
        }

        public async Task<PermissionReadDto> CreateAsync(PermissionWriteDto dto)
        {

            // Map DTO to entity
            var permission = _mapper.Map<Models.Permission>(dto);
            permission.PermissionGroupId = dto.PermissionGroupId ?? 1;

            // Add and save the new 
            await _context.Permissions.AddAsync(permission);
            await _context.SaveChangesAsync();

            // Return the created 
            return await GetByIdAsync(permission.Id);
        }

        public async Task<PermissionReadDto> UpdateAsync(int id, PermissionUpdateDto dto)
        {
            try
            {
                // Find the existing 
                var permission = await _context.Permissions.FirstOrDefaultAsync(x => x.Id == id)
                           ?? throw new NotFoundException($"Cannot find Permission with Id {id}!");

                _mapper.Map(dto, permission);
                permission.PermissionGroupId = dto.PermissionGroupId ?? 1;

                // Save the changes to the database
                await _context.SaveChangesAsync();

                // Return the updated
                return await GetByIdAsync(permission.Id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<UserPermissionReadDto>> ListUserPermissionsAsync(int userId)
        {
            try
            {
                var user = await _context.UserMasters
                    .Include(u => u.Permissions)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                    throw new Exception("User not found.");

                return user.Permissions
                    .Select(p => new UserPermissionReadDto
                    {
                        UserId = user.Id,
                        PermissionId = p.Id,
                    }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error listing user permissions: {ex.Message}", ex);
            }
        }

        public async Task<bool> AssignUserMultiPermissionAsync(UserPermissionWriteMultiDto writeDto)
        {
            try
            {
                // Fetch the user
                var user = await _context.UserMasters
                    .Include(u => u.Permissions)
                    .FirstOrDefaultAsync(u => u.Id == writeDto.UserId);

                if (user == null)
                    throw new Exception("User not found.");

                // Clear all existing permissions if requested
                if (writeDto.ClearExisting)
                {
                    user.Permissions.Clear();
                }

                // Fetch all permissions based on provided IDs
                var permissions = await _context.Permissions
                    .Where(p => writeDto.PermissionIdList.Contains(p.Id))
                    .ToListAsync();

                foreach (var permission in permissions)
                {
                    if (!user.Permissions.Contains(permission))
                    {
                        user.Permissions.Add(permission);
                    }
                }

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error assigning or clearing permissions: {ex.Message}", ex);
            }
        }

      
    }
}
