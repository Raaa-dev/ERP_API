using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.UserDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.UserPermission.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.UserPermission
{
    public class UserPermissionRepository : IUserPermissionRepository
    {

        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        public UserPermissionRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
        }
        public async Task<UserPermissionReadDetailDto> GetByIdAsync(int? userId, int? permissionId)
        {
            try
            {
                // Query the user and include their related device tokens
                var userWithDevice = await _context.UserMasters
                    .Include(u => u.Permissions)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (userWithDevice == null)
                {
                    throw new NotFoundException($"User with ID {userId} not found.");
                }

                // Check if the device token exists for the user
                var permission = userWithDevice.Permissions.FirstOrDefault(dt => dt.Id == permissionId);

                if (permission == null)
                {
                    throw new NotFoundException($"Permission with ID {permissionId} not found.");
                }

                var userDto = _mapper.Map<UserReadDto>(userWithDevice);
                var userPermissionDto = _mapper.Map<PermissionReadDto>(permission);

                // Create an instance of UserDeviceReadDto manually
                var userDeviceDto = new UserPermissionReadDetailDto
                {
                    User = userDto,
                    UserPermission = userPermissionDto
                };

                return userDeviceDto;
            }
            catch (Exception ex)
            {
                // Log the exception details
                throw ex;
            }
        }


        public async Task<UserPermissionReadDto> CreateAsync(UserPermissionWriteDto dto)
        {
            // Check if the user and device token exist
            var user = await _context.UserMasters.Include(u => u.Permissions).FirstOrDefaultAsync(u => u.Id == dto.UserId);
            var permission = await _context.Permissions.Include(dt => dt.Users).FirstOrDefaultAsync(dt => dt.Id == dto.PermissionId);

            if (user == null)
            {
                throw new NotFoundException($"User with ID {dto.UserId} not found.");
            }

            if (permission == null)
            {
                throw new NotFoundException($"DeviceToken with ID {dto.PermissionId} not found.");
            }

            user.Permissions.Clear();

            // Create the UserDevice entity

            user.Permissions.Add(permission);
            
            await _context.SaveChangesAsync();

            // Create an instance of UserPermissionReadDto manually
            var userDeviceDto = new UserPermissionReadDto
            {
                UserId = dto.UserId,
                PermissionId = dto.PermissionId
            };

            return userDeviceDto;
        }
    }
}
