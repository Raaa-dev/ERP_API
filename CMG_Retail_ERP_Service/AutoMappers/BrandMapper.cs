using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSegment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSubCategory.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class BrandMasterMapper : Profile
    {
        public BrandMasterMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.CountryMaster, BrandCountryReadDto>().ReverseMap();

            CreateMap<Models.BrandMaster, BrandReadDto>()
                 .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Country));

            CreateMap<BrandWriteDto, Models.BrandMaster>().ReverseMap();
            CreateMap<Models.BrandMaster, BrandUpdateDto>().ReverseMap();
        }
    }
}
