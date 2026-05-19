using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class GoodReturnDetailMapper : Profile
    {
        public GoodReturnDetailMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<GoodsReturnDetail, GoodReturnDetailReadDto>().ReverseMap();


            CreateMap<GoodsReturnDetail, GoodReturnDetailWriteDto>().ReverseMap();

            CreateMap<GoodsReturnDetail, GoodReturnDetailUpdateDto>().ReverseMap();

        }
    }
}
