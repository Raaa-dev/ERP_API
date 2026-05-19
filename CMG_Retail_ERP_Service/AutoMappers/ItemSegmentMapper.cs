using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.ItemCategory.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSegment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSubCategory.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ItemSegmentMapper : Profile
    {
        public ItemSegmentMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.ItemSubCategory, ItemSubCategoryReadDto>().ReverseMap();

            CreateMap<Models.ItemSegment, ItemSegmentReadDto>()
                 .ForMember(dest => dest.ItemSubCategory, opt => opt.MapFrom(src => src.ItemSubCategory));

            CreateMap<ItemSegmentWriteDto, Models.ItemSegment>().ReverseMap();
            CreateMap<Models.ItemSegment, ItemSegmentUpdateDto>().ReverseMap();
        }
    }
}
