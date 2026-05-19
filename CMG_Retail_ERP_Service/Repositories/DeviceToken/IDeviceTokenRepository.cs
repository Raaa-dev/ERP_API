using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.CheckingDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;

namespace CMG_Retail_ERP_Service.Repositories.DeviceToken
{
    public interface IDeviceTokenRepository
    {
        Task<PagedResponse<IEnumerable<DeviceTokenReadDto>>> GetAllAsync(string? search, PaginationFilter pageFilter, DeviceTokenFilterDto filter);
        Task<DeviceTokenReadDto> GetByIdAsync(int id);
        Task<DeviceTokenReadDto> CreateAsync(DeviceTokenWriteDto dto, string createdBy);
        Task<DeviceTokenReadDto> UpdateAsync(int id, DeviceTokenUpdateDto dto, string updatedBy);

        Task<BaseResponse<DeviceTokenReadDto>> CheckingDeviceAsync(RegisterDeviceRequestDto request);
        Task<BaseResponse<string>> ClearDeviceTokenAsync( string deviceId);

    }
}
