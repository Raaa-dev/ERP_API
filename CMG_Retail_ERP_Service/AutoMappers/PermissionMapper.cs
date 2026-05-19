using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.PermissionGroup.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class PermissionMapper : Profile
    {
        public PermissionMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<Models.Permission, PermissionReadDto>().ReverseMap();
            CreateMap<PermissionWriteDto, Models.Permission>().ReverseMap();
            CreateMap<Models.Permission, PermissionUpdateDto>().ReverseMap();
        }
    }
}
