using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Tax.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class TaxMasterMapper : Profile
    {
        public TaxMasterMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.TaxMaster, TaxReadDto>();

            CreateMap<TaxWriteDto, Models.TaxMaster>().ReverseMap();
            CreateMap<Models.TaxMaster, TaxUpdateDto>().ReverseMap();
        }
    }
}
