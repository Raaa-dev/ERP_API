using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Store.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class StoreMapper : Profile
    {
        public StoreMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<StoreReadDto, Models.StoreMaster>().ReverseMap();
            CreateMap<Models.StoreMaster, StoreReadDto>().ReverseMap();

            CreateMap<StoreWriteDto, Models.StoreMaster>().ReverseMap();
            CreateMap<Models.StoreMaster, StoreWriteDto>().ReverseMap();

            CreateMap<StoreUpdateDto, Models.StoreMaster>().ReverseMap();
            CreateMap<Models.StoreMaster, StoreUpdateDto>().ReverseMap();
        }
    }
}
