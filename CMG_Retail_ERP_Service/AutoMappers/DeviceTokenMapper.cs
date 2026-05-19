using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto;
using CMG_Retail_ERP_Service.Repositories.PermissionGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class DeviceTokenMapper : Profile
    {
        public DeviceTokenMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<Models.DeviceToken, DeviceTokenReadDto>().ReverseMap();
            CreateMap<DeviceTokenWriteDto, Models.DeviceToken>().ReverseMap();
            CreateMap<Models.DeviceToken, DeviceTokenUpdateDto>().ReverseMap();
        }
    }
}
