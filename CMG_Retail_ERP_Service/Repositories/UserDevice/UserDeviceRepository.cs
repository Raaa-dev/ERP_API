using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.UserDevice.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CMG_Retail_ERP_Service.Repositories.UserDevice
{
    public class UserDeviceRepository : IUserDeviceRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        public UserDeviceRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
        }

        public async Task<UserDeviceDetailDto> GetByIdAsync(int? userId, int? deviceTokenId)
        {
            try
            {
                // Query the user and include their related device tokens
                var userWithDevice = await _context.UserMasters
                    .Include(u => u.DeviceTokens)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (userWithDevice == null)
                {
                    throw new NotFoundException($"User with ID {userId} not found.");
                }

                // Check if the device token exists for the user
                var deviceToken = userWithDevice.DeviceTokens.FirstOrDefault(dt => dt.Id == deviceTokenId);

                if (deviceToken == null)
                {
                    throw new NotFoundException($"DeviceToken with ID {deviceTokenId} not found for User ID {userId}.");
                }

                var userDto = _mapper.Map<UserReadDto>(userWithDevice);
                var deviceTokenDto = _mapper.Map<DeviceTokenReadDto>(deviceToken);

                // Create an instance of UserDeviceReadDto manually
                var userDeviceDto = new UserDeviceDetailDto
                {
                    User = userDto,
                    DeviceToken = deviceTokenDto
                };

                return userDeviceDto;
            }
            catch (Exception ex)
            {
                // Log the exception details
                throw new Exception("An error occurred while retrieving the user device.", ex);
            }
        }


        public async Task<UserDeviceReadDto> CreateAsync(UserDeviceWriteDto dto)
        {
            // Check if the user and device token exist
            var user = await _context.UserMasters.Include(u => u.DeviceTokens).FirstOrDefaultAsync(u => u.Id == dto.UserId);
            var deviceToken = await _context.DeviceTokens.FirstOrDefaultAsync(dt => dt.Id == dto.DeviceTokenId);

            if (user == null)
            {
                throw new NotFoundException($"User with ID {dto.UserId} not found.");
            }

            if (deviceToken == null)
            {
                throw new NotFoundException($"DeviceToken with ID {dto.DeviceTokenId} not found.");
            }

            // Create the UserDevice entity
            if (!user.DeviceTokens.Contains(deviceToken))
            {
                user.DeviceTokens.Add(deviceToken);
            }

            await _context.SaveChangesAsync();

            // Create an instance of UserDeviceReadDto manually
            var userDeviceDto = new UserDeviceReadDto
            {
                UserId = dto.UserId,
                DeviceTokenId = dto.DeviceTokenId
            };

            return userDeviceDto;
        }
    }
}
