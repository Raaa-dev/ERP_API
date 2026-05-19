using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;
using CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class GoodReturnCollectionDetailMapper : Profile
    {
        public GoodReturnCollectionDetailMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<GoodsReturnCollectionDetail, GoodReturnCollectionDetailReadDto>().ReverseMap();


            CreateMap<GoodsReturnCollectionDetail, GoodReturnCollectionDetailWriteDto>().ReverseMap();

            CreateMap<GoodsReturnCollectionDetail, GoodReturnCollectionDetailUpdateDto>().ReverseMap();

        }
    }
}
