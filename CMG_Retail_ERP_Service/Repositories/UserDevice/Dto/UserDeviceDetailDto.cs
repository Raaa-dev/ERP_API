using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.UserDevice.Dto
{
    public class UserDeviceDetailDto
    {
        public UserReadDto? User { get; set; }
        public DeviceTokenReadDto? DeviceToken { get; set; }
    }
}
