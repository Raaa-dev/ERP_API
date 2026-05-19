using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.UserDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.UserPermission.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class UserPermissionMapper : Profile
    {
        public UserPermissionMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<UserPermission, UserPermissionReadDto>().ReverseMap();
            CreateMap<UserPermissionWriteDto, UserPermission>().ReverseMap();
        }
    }
}
