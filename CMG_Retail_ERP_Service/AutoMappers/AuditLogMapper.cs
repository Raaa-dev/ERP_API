using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.AuditLog.Dto;
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class AuditLogMapper : Profile
    {
        public AuditLogMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.UserMaster, UserReadDto>().ReverseMap();

            CreateMap<Models.AuditLog, AuditLogReadDto>()
                 .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User));

        }
    }
}
