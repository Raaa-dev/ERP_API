using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class RoleMapper : Profile
    {
        public RoleMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<Models.Role, RoleReadDto>().ReverseMap();
            CreateMap<RoleWriteDto, Models.Role>().ReverseMap();
            CreateMap<Models.Role, RoleUpdateDto>().ReverseMap();
        }
    }
}
