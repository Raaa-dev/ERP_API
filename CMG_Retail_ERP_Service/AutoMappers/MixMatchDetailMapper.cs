using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.MixMatchPromotion.Dto;
using CMG_Retail_ERP_Service.Repositories.PriceChange.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class MixMatchDetailMapper : Profile
    {
        public MixMatchDetailMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<MixMatchDetail, MixMatchDetailReadDto>().ReverseMap();


            CreateMap<MixMatchDetail, MixMatchDetailWriteDto>().ReverseMap();

        }
    }
}
