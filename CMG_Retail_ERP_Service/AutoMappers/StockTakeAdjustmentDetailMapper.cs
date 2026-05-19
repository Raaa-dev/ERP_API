using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
  
    public class StockTakeAdjustmentDetailMapper : Profile
    {
        public StockTakeAdjustmentDetailMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.StockTakeAdjustmentDetail, StockTakeAdjustmentDetailReadDto>().ReverseMap();

            CreateMap<Models.StockTakeAdjustmentDetail, StockTakeAdjustmentDetailWriteDto>().ReverseMap();

        }
    }
}
