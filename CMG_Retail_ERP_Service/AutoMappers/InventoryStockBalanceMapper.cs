using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StockAvailability.Dto;
using CMG_Retail_ERP_Service.Repositories.StockTakePlan.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class InventoryStockBalanceMapper : Profile
    {
        public InventoryStockBalanceMapper()
        {

            CreateMap<InventoryStockBalance, InventoryStockBalanceReadDto>()

                .ForMember(dest => dest.Store, opt => opt.MapFrom(src => src.Store))
                .ForMember(dest => dest.Item, opt => opt.MapFrom(src => src.Item))
    .ForMember(dest => dest.Batch, opt => opt.Ignore());
        }
    }
}
