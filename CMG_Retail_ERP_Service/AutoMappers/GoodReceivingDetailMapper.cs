using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.GoodReceiving.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class GoodReceivingDetailMapper : Profile
    {
        public GoodReceivingDetailMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<GoodReceivingDetail, GoodReceivingDetailReadDto>().ReverseMap();


            CreateMap<GoodReceivingDetail, GoodReceivingDetailWriteDto>().ReverseMap();


        }
    }
}
