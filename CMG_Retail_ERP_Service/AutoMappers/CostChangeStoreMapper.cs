using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class CostChangeStoreMapper : Profile
    {
        public CostChangeStoreMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.CostChangeStoreMap, CostChangeStoreMapReadDto>().ReverseMap();

            CreateMap<Models.CostChangeStoreMap, CostChangeStoreMapWriteDto>().ReverseMap();

            CreateMap<Models.CostChangeStoreMap, CostChangeStoreMapUpdateDto>().ReverseMap();

        }
    }
}
