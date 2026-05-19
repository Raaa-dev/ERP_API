using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.ItemCategory.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ItemCategoryMapper : Profile
    {
        public ItemCategoryMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.ItemDepartment, ItemDepartmentReadDto>().ReverseMap();

            CreateMap<Models.ItemCategory, ItemCategoryReadDto>()
                 .ForMember(dest => dest.ItemDepartment, opt => opt.MapFrom(src => src.ItemDepartment));

            CreateMap<ItemCategoryWriteDto, Models.ItemCategory>().ReverseMap();
            CreateMap<Models.ItemCategory, ItemCategoryUpdateDto>().ReverseMap();
        }
    }
}
