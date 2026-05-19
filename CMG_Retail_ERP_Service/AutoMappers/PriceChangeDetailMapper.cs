using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.PriceChange.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
  
    public class PriceChangeDetailMapper : Profile
    {
        public PriceChangeDetailMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<PriceChangeDetail, PriceChangeDetailReadDto>().ReverseMap();


            CreateMap<PriceChangeDetail, PriceChangeDetailWriteDto>().ReverseMap();

        }
    }
}
