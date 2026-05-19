using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
using CMG_Retail_ERP_Service.Repositories.UserDevice.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class UserDeviceMapper : Profile
    {
        public UserDeviceMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<UserDevice, UserDeviceReadDto>().ReverseMap();
            CreateMap<UserDeviceWriteDto, UserDevice>().ReverseMap();

        }
    }
}
