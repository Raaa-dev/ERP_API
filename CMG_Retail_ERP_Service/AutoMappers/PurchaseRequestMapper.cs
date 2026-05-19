using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeliveryLocationMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
 
    public class PurchaseRequestMapper : Profile
    {
        public PurchaseRequestMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<CompanyMaster, PurchaseRequestCompanyReadDto>().ReverseMap();
            CreateMap<StoreMaster, PurchaseRequestStoreReadDto>().ReverseMap();
            CreateMap<DeliveryLocationMaster, DeliveryLocationReadDto>().ReverseMap();

            CreateMap<PurchaseRequestHeader, PurchaseRequestReadDto>().ReverseMap();


            CreateMap<PurchaseRequestHeader, PurchaseRequestWriteDto>().ReverseMap();

            CreateMap<PurchaseRequestUpdateDto, PurchaseRequestHeader>()
              .ForMember(x => x.PurchaseRequestDetails, opt => opt.Ignore());



        }
    }
}
