using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.ItemCategory.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSubCategory.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class SubItemCategoryMapper : Profile
    {
        public SubItemCategoryMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.ItemCategory, ItemCategoryReadDto>().ReverseMap();

            CreateMap<Models.ItemSubCategory, ItemSubCategoryReadDto>()
                 .ForMember(dest => dest.ItemCategory, opt => opt.MapFrom(src => src.ItemCategory));

            CreateMap<ItemSubCategoryWriteDto, Models.ItemSubCategory>().ReverseMap();
            CreateMap<Models.ItemSubCategory, ItemSubCategoryUpdateDto>().ReverseMap();
        }
    }
}
