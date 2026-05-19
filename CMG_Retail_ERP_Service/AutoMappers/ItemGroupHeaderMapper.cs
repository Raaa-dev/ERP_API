using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto;
using CMG_Retail_ERP_Service.Repositories.PriceChange.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
  
    public class ItemGroupHeaderMapper : Profile
    {
        public ItemGroupHeaderMapper()
        {
            AllowNullDestinationValues = null;

          
            CreateMap<ItemGroupHeader, ItemGroupReadDto>().ReverseMap();

            CreateMap<ItemGroupWriteDto, ItemGroupHeader>()
              .ForMember(x => x.ItemGroupDetails, opt => opt.Ignore());

            CreateMap<ItemGroupUpdateDto, ItemGroupHeader>()
              .ForMember(x => x.ItemGroupDetails, opt => opt.Ignore());


        }
    }
}
