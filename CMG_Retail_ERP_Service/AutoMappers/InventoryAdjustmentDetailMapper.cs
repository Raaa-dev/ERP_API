using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.InventoryAdjustment.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class InventoryAdjustmentDetailMapper : Profile
    {
        public InventoryAdjustmentDetailMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<InventoryAdjustmentDetail, InventoryAdjustmentDetailReadDto>().ReverseMap();


            CreateMap<InventoryAdjustmentDetail, InventoryAdjustmentDetailWriteDto>().ReverseMap();

            CreateMap<InventoryAdjustmentDetail, InventoryAdjustmentDetailUpdateDto>().ReverseMap();

        }
    }
}
