using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.PermissionGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class PermissionGroupMapper : Profile
    {
        public PermissionGroupMapper()
        {
            AllowNullDestinationValues = null;
            // 🎯 CRITICAL FIX: MAP THE NESTED PERMISSION OBJECTS 🎯
            CreateMap<Models.Permission, PermissionReadDto>().ReverseMap();

            // Existing Permission Group mapping
            CreateMap<Models.PermissionGroup, PermissionGroupReadDto>()
                .ForMember(dest => dest.Permissions, opt => opt.MapFrom(src => src.Permissions))


                .ReverseMap();


            CreateMap<PermissionGroupWriteDto, Models.PermissionGroup>().ReverseMap();
            CreateMap<Models.PermissionGroup, PermissionGroupUpdateDto>().ReverseMap();
        }
    }
}
