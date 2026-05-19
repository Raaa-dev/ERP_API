using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.UserDevice.Dto;
using CMG_Retail_ERP_Service.Repositories.UserRole.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class UserRoleMapper : Profile
    {
        public UserRoleMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<UserRole, UserRoleReadDto>().ReverseMap();
            CreateMap<UserRoleWriteDto, UserRole>().ReverseMap();
        }
    }
}
