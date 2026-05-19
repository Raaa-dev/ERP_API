using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class GoodReturnCollectionMapper : Profile
    {
        public GoodReturnCollectionMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<GoodsReturnCollectionHeader, GoodReturnCollectionReadDto>().ReverseMap();

            CreateMap<GoodsReturnCollectionHeader, GoodReturnCollectionWriteDto>().ReverseMap();

            CreateMap<GoodReturnCollectionUpdateDto, GoodsReturnCollectionHeader>()
              .ForMember(x => x.GoodsReturnCollectionDetails, opt => opt.Ignore());



        }
    }
}
