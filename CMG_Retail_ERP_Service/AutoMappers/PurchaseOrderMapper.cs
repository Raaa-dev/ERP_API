using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeliveryLocationMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class PurchaseOrderMapper : Profile
    {
        public PurchaseOrderMapper()
        {
            AllowNullDestinationValues = null;
       

            
            CreateMap<PurchaseOrderHeader, PurchaseOrderReadDto>().ReverseMap();


            CreateMap<PurchaseOrderUpdateDto, PurchaseOrderHeader>()
              .ForMember(x => x.Id, opt => opt.Ignore())
              .ForMember(x => x.PurchaseOrderNo, opt => opt.Ignore())
              .ForMember(x => x.PurchaseOrderDetails, opt => opt.Ignore());




        }
    }
}
