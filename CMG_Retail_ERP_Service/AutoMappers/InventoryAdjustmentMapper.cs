using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.InventoryAdjustment.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class InventoryAdjustmentMapper : Profile
    {
        public InventoryAdjustmentMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<InventoryAdjustmentHeader, InventoryAdjustmentReadDto>().ReverseMap();


            CreateMap<InventoryAdjustmentHeader, InventoryAdjustmentWriteDto>().ReverseMap();

            CreateMap<InventoryAdjustmentUpdateDto, InventoryAdjustmentHeader>()
              .ForMember(x => x.InventoryAdjustmentDetails, opt => opt.Ignore());



        }
    }
}
