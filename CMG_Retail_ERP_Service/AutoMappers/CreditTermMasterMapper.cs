using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.CreditTerm.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class CreditTermMasterMapper : Profile
    {
        public CreditTermMasterMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.CreditTermMaster, CreditTermReadDto>();

            CreateMap<CreditTermWriteDto, Models.CreditTermMaster>().ReverseMap();
            CreateMap<Models.CreditTermMaster, CreditTermUpdateDto>().ReverseMap();

        }
    }
}
