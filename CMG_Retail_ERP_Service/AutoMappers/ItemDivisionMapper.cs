using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ItemDivisionMapper : Profile
    {
        public ItemDivisionMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.CompanyMaster, ItemDivisionCompanyReadDto>().ReverseMap();

            CreateMap<Models.ItemDivision, ItemDivisionReadDto>()
                 .ForMember(dest => dest.Company, opt => opt.MapFrom(src => src.Company));

            CreateMap<ItemDivisionWriteDto, Models.ItemDivision>().ReverseMap();
            CreateMap<Models.ItemDivision, ItemDivisionUpdateDto>().ReverseMap();
        }
    }
}
