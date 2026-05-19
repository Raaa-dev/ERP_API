using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Azure.Core;
using DocumentFormat.OpenXml.Office2010.Excel;
using CMG_Retail_ERP_Service.Exceptions;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CheckingDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CMG_Retail_ERP_Service.Repositories.DeviceToken
{
    public class DeviceTokenRepository : IDeviceTokenRepository
    {
        private readonly RetailErpContext _context;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUriRepository _uriRepository;
        public DeviceTokenRepository(RetailErpContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpContextAccessor, IUriRepository uriRepository)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
            _uriRepository = uriRepository;
        }

        public async Task<PagedResponse<IEnumerable<DeviceTokenReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, DeviceTokenFilterDto filter)
        {
            try
            {
                var route = _httpContextAccessor?.HttpContext?.Request?.Path.Value;
                var queryable = _context.DeviceTokens.AsQueryable();

                if (filter.IsActive != null)
                {
                    queryable = queryable.Where(x => x.IsActive == filter.IsActive);
                }

                //queryable = queryable

                var totalRecord = await queryable.CountAsync();
                var resultList = await queryable
                    .Skip((pageFilter.PageNo - 1) * pageFilter.PageSize)
                    .Take(pageFilter.PageSize).AsSplitQuery().ToListAsync();
                var result = _mapper.Map<IEnumerable<DeviceTokenReadDto>>(resultList);
                var pagedResponse = PaginationHelper.CreatePagedResponse<DeviceTokenReadDto>(result, pageFilter, totalRecord, _uriRepository, route ?? "");
                return pagedResponse;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Task<DeviceTokenReadDto> GetByIdAsync(int id)
        {
            var result = _context.DeviceTokens.FirstOrDefault(c => c.Id == id);

            var deviceToken = _mapper.Map<DeviceTokenReadDto>(result);
            return Task.FromResult(deviceToken);
        }

        public async Task<DeviceTokenReadDto> CreateAsync(DeviceTokenWriteDto dto, string createdBy)
        {
            // Map DTO to entity
            var deviceToken = _mapper.Map<Models.DeviceToken>(dto);
            //deviceToken.CreatedBy = createdBy;
            deviceToken.CreatedAt = DateTime.UtcNow.ToLocalTime();

            // Add and save the new
            await _context.DeviceTokens.AddAsync(deviceToken);
            await _context.SaveChangesAsync();

            // Return the created
            return await GetByIdAsync(deviceToken.Id);
        }

        public async Task<DeviceTokenReadDto> UpdateAsync(int id, DeviceTokenUpdateDto dto, string updatedBy)
        {
            try
            {
                // Find the existing
                var deviceToken = await _context.DeviceTokens.FirstOrDefaultAsync(x => x.Id == id)
                           ?? throw new NotFoundException($"Cannot find Device Token with Id {id}!");

                _mapper.Map(dto, deviceToken);
                //deviceToken.UpdatedBy = updatedBy;
                deviceToken.UpdatedAt = DateTime.UtcNow.ToLocalTime();

                // Save the changes to the database
                await _context.SaveChangesAsync();

                // Return the updated
                return await GetByIdAsync(deviceToken.Id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public async Task<BaseResponse<DeviceTokenReadDto>> CheckingDeviceAsync(RegisterDeviceRequestDto request)
        {
            // --- Step 1: Find the User ---
            var userId = await _context.UserMasters
                .Where(x => x.EmployeeId == request.EmployeeId)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (userId == null)
            {
                // If the employee/user doesn't exist, return Unauthorized.
                return BaseResponse<DeviceTokenReadDto>.Fail(404, $"User with id {request.EmployeeId} not found.");

            }

            // --- Step 2: Deactivate All Other Active Devices for this User ---
            // Find all device tokens that are currently active for this user.
            var otherActiveDevices = await _context.DeviceTokens
                .Where(dt => dt.UserId == userId && dt.IsActive == true && dt.DeviceId == request.DeviceId)
                .ToListAsync();

            var dt = DateTime.UtcNow.AddHours(7);
            var currentDate = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);

            // Loop through them and mark them as inactive.
            foreach (var device in otherActiveDevices)
            {
                device.IsActive = false;
                device.UpdatedAt = currentDate;
                _context.DeviceTokens.Update(device);
            }

            // --- Step 3: Find or Create the Record for the Current Device ---
            // Look for the FCM token in the database, regardless of the user,
            // as a token should uniquely identify a device.
            var deviceToken = await _context.DeviceTokens
                .FirstOrDefaultAsync(dt => dt.FcmToken == request.FcmToken && dt.DeviceId == request.DeviceId);

            if (deviceToken == null)
            {
                // This is a brand new device registration.
                // Create a new record for it and associate it with the current user.
                deviceToken = new Models.DeviceToken
                {
                    FcmToken = request.FcmToken,
                    IsActive = true,
                    CreatedAt = currentDate,
                    UpdatedAt = currentDate,
                    UserId = userId,
                    DeviceId = request.DeviceId

                    // You could map request.DeviceType to a column here if you add one
                };
                await _context.DeviceTokens.AddAsync(deviceToken);
            }
            else
            {
                // The device token already exists.
                // It might be inactive or was previously used by another user.
                // We now assign it to the current user and ensure it's active.
                deviceToken.UserId = userId; // Assign/Re-assign to the current user
                deviceToken.IsActive = true;
                deviceToken.UpdatedAt = currentDate;
                _context.DeviceTokens.Update(deviceToken);
            }

            // --- Step 4: Save All Changes ---
            // This single call will save the deactivation of old devices
            // and the creation/activation of the new one in an atomic transaction.
            await _context.SaveChangesAsync();

            var dto = _mapper.Map<DeviceTokenReadDto>(deviceToken);

            // Return the created
            return BaseResponse<DeviceTokenReadDto>.Success("Device Token ", dto);
        }

        public async Task<BaseResponse<string>> ClearDeviceTokenAsync(string deviceId)
        {
            // --- Step 1: Find matching device tokens ---
            var deviceTokens = await _context.DeviceTokens
                .Where(dt =>dt.DeviceId == deviceId)
                .ToListAsync();

            

            // --- Step 2: Remove all matching tokens ---
            _context.DeviceTokens.RemoveRange(deviceTokens);

            // --- Step 3: Save changes ---
            await _context.SaveChangesAsync();

            return BaseResponse<string>.Success("Device token(s) removed successfully.", null);
        }





    }
}
