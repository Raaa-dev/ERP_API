using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.StockTakePlan.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using DocumentFormat.OpenXml.ExtendedProperties;
using TL;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class StockTakePlanHeaderMapper : Profile
    {
        public StockTakePlanHeaderMapper()
        {
            CreateMap<StockTakePlanDivisionMap, StockTakePlanDivisionMapReadDto>();


            CreateMap<StockTakePlanHeader, StockTakePlanReadDto>();

            CreateMap<StockTakePlanHeader, StockTakePlanWriteDto>().ReverseMap();

            CreateMap<StockTakePlanUpdateDto, StockTakePlanHeader>()
                .ForMember(x => x.StockTakePlanDivisionMaps, opt => opt.Ignore());
        }
    }
}
