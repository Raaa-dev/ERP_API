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
    public class GoodReceivingMapper : Profile
    {
        public GoodReceivingMapper()
        {
            AllowNullDestinationValues = null;
         
            CreateMap<GoodReceivingHeader, GoodReceivingReadDto>().ReverseMap();


            CreateMap<GoodReceivingHeader, GoodReceivingWriteDto>().ReverseMap();

            CreateMap<GoodReceivingUpdateDto, GoodReceivingHeader>()
              .ForMember(x => x.GoodReceivingDetails, opt => opt.Ignore());



        }
    }
}
