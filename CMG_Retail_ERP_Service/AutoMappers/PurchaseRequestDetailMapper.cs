using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class PurchaseRequestDetailMapper : Profile
    {
        public PurchaseRequestDetailMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<PurchaseRequestDetail, PurchaseRequestDetailReadDto>().ReverseMap();


            CreateMap<PurchaseRequestDetail, PurchaseRequestDetailWriteDto>().ReverseMap();

            CreateMap<PurchaseRequestDetail, PurchaseRequestDetailUpdateDto>().ReverseMap();

        }
    }
}
