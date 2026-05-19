using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.StateProvince.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class StateProvinceMapper : Profile
    {
        public StateProvinceMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<StateProvinceReadDto, Models.StateProvinceMaster>().ReverseMap();
            CreateMap<Models.StateProvinceMaster, StateProvinceReadDto>().ReverseMap();

            CreateMap<StateProvinceWriteDto, Models.StateProvinceMaster>().ReverseMap();
            CreateMap<Models.StateProvinceMaster, StateProvinceWriteDto>().ReverseMap();
        }
    }
}
