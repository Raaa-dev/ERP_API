using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;
using CMG_Retail_ERP_Service.Repositories.StoreGroup.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class StoreGroupMapper : Profile
    {
        public StoreGroupMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<StoreGroupReadDto, Models.StoreGroup>().ReverseMap();
            CreateMap<Models.StoreGroup, StoreGroupReadDto>().ReverseMap();

            CreateMap<StoreGroupWriteDto, Models.StoreGroup>().ReverseMap();
            CreateMap<Models.StoreGroup, StoreGroupWriteDto>().ReverseMap();

            CreateMap<StoreWriteDto, Models.StoreGroup>().ReverseMap();
            CreateMap<Models.StoreGroup, StoreWriteDto>().ReverseMap();
        }
    }
}
