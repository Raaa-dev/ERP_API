using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class ItemSellingPriceMapMapper : Profile
    {
        public ItemSellingPriceMapMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.ItemSellingPriceMap, ItemSellingPricePrimaryReadDto>().ReverseMap();


            CreateMap<Models.ItemSellingPriceMap, ItemSellingPriceMapReadDto>().ReverseMap();

            CreateMap<Models.ItemSellingPriceMap, ItemSellingPriceMapWriteDto>().ReverseMap();

        }
    }
}
