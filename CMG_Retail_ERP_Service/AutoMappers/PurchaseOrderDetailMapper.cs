using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.PurchaseOrder.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class PurchaseOrderDetailMapper : Profile
    {
        public PurchaseOrderDetailMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<PurchaseOrderDetail, PurchaseOrderDetailReadDto>().ReverseMap();


            CreateMap<PurchaseOrderDetail, PurchaseOrderDetailUpdateDto>().ReverseMap();


        }
    }
}
