using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.MixMatchPromotion.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class MixMatchStoreMapMapper : Profile
    {
        public MixMatchStoreMapMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.MixMatchStoreMap, MixMatchStoreMapReadDto>().ReverseMap();

            CreateMap<Models.MixMatchStoreMap, MixMatchStoreMapWriteDto>().ReverseMap();


        }
    }
}
