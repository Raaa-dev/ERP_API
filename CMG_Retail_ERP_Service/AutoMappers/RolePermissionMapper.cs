using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.RolePermission.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class RolePermissionMapper : Profile
    {
        public RolePermissionMapper()
        {
            AllowNullDestinationValues = null;
            //CreateMap<RolePermission, RolePermissionReadDto>.ReverseMap();
            //CreateMap<RolePermissionWriteDto, RolePermission>.ReverseMap();

        }
    }
}
