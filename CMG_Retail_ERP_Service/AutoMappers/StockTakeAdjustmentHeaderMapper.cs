using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class StockTakeAdjustmentHeaderMapper : Profile
    {
        public StockTakeAdjustmentHeaderMapper()
        {
            CreateMap<StockTakeAdjustmentDetail, StockTakeAdjustmentDetailReadDto>();


            CreateMap<StockTakeAdjustmentHeader, StockTakeAdjustmentReadDto>();

            CreateMap<StockTakeAdjustmentHeader, StockTakeAdjustmentWriteDto>().ReverseMap();

            CreateMap<StockTakeAdjustmentUpdateDto, StockTakeAdjustmentHeader>()
                .ForMember(x => x.StockTakeAdjustmentDetails, opt => opt.Ignore());
        }
    }
}
