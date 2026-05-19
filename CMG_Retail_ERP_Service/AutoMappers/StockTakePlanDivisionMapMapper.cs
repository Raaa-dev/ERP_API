using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
 using CMG_Retail_ERP_Service.Repositories.StockTakePlan.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class StockTakePlanDivisionMapMapper : Profile
    {
        public StockTakePlanDivisionMapMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.StockTakePlanDivisionMap, StockTakePlanDivisionMapReadDto>().ReverseMap();

            CreateMap<Models.StockTakePlanDivisionMap, StockTakePlanDivisionMapWriteDto>().ReverseMap();

        }
    }
}
