using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Handlers;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.UserDevice.Dto;
namespace CMG_Retail_ERP_Service.Repositories.UserDevice
{
    public interface IUserDeviceRepository
    {
        Task<UserDeviceDetailDto> GetByIdAsync(int? userId, int? deviceTokenId);
        Task<UserDeviceReadDto> CreateAsync(UserDeviceWriteDto dto);
    }
}
