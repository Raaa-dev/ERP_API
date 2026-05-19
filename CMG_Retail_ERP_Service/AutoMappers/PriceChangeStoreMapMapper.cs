using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.PriceChange.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class PriceChangeStoreMapMapper : Profile
    {
        public PriceChangeStoreMapMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.PriceChangeStoreMap, PriceChangeStoreMapReadDto>().ReverseMap();

            CreateMap<Models.PriceChangeStoreMap, PriceChangeStoreMapWriteDto>().ReverseMap();


        }
    }
}
