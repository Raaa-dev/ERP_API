using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.UserPermission.Dto;
using CMG_Retail_ERP_Service.Repositories.UserRole.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.UserRole
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        public UserRoleRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
        }
        public async Task<UserRoleReadDetailDto> GetByIdAsync(int? userId, int? roleId)
        {
            try
            {
                // Query the user and include their related device tokens
                var userWithDevice = await _context.UserMasters
                    .Include(u => u.Roles)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (userWithDevice == null)
                {
                    throw new NotFoundException($"User with ID {userId} not found.");
                }

                // Check if exists
                var role = userWithDevice.Roles.FirstOrDefault(dt => dt.Id == roleId);

                if (role == null)
                {
                    throw new NotFoundException($"Role with ID {roleId} not found.");
                }

                var userDto = _mapper.Map<UserReadDto>(userWithDevice);
                var roleDto = _mapper.Map<RoleReadDto>(role);

                // Create an instance manually
                var userRoleDto = new UserRoleReadDetailDto
                {
                    User = userDto,
                    Role = roleDto
                };

                return userRoleDto;
            }
            catch (Exception ex)
            {
                // Log the exception details
                throw new Exception("An error occurred while retrieving the user device.", ex);
            }
        }


        public async Task<UserRoleReadDto> CreateAsync(UserRoleWriteDto dto)
        {


            // Check if exist
            var user = await _context.UserMasters.Include(u => u.Roles).FirstOrDefaultAsync(u => u.Id == dto.UserId);
            var role = await _context.Roles.Include(r => r.Users).FirstOrDefaultAsync(r => r.Id == dto.RoleId);

            if (user == null)
            {
                throw new NotFoundException($"User with ID {dto.UserId} not found.");
            }

            if (role == null)
            {
                throw new NotFoundException($"Role with ID {dto.RoleId} not found.");
            }

            user.Roles.Clear();

            // Create the entity
            user.Roles.Add(role);

            await _context.SaveChangesAsync();

            // Create an instance manually
            var userRoleDto = new UserRoleReadDto
            {
                UserId = dto.UserId,
                RoleId = dto.RoleId
            };

            return userRoleDto;
        }
    }
}
