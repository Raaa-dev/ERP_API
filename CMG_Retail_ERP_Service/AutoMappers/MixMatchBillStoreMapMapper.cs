
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class MixMatchBillStoreMapMapper : Profile
    {
        public MixMatchBillStoreMapMapper()
        {
            AllowNullDestinationValues = true;


            CreateMap<Models.MixMatchBillStoreMap, MixMatchBillStoreMapReadDto>().ReverseMap();

            CreateMap<Models.MixMatchBillStoreMap, MixMatchBillStoreMapWriteDto>().ReverseMap();


        }
    }
}
