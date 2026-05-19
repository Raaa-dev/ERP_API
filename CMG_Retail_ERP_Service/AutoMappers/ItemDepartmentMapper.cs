using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ItemDepartmentMapper : Profile
    {
        public ItemDepartmentMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.ItemDivision, ItemDivisionReadDto>().ReverseMap();

            CreateMap<Models.ItemDepartment, ItemDepartmentReadDto>()
                 .ForMember(dest => dest.ItemDivision, opt => opt.MapFrom(src => src.ItemDivision));

            CreateMap<ItemDepartmentWriteDto, Models.ItemDepartment>().ReverseMap();
            CreateMap<Models.ItemDepartment, ItemDepartmentUpdateDto>().ReverseMap();
        }
    }

}
