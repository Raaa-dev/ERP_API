using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Translate.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class TranslateMapper : Profile
    {
        public TranslateMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<Models.Translate, TranslateReadDto>().ReverseMap();
            CreateMap<TranslateWriteDto, Models.Translate>().ReverseMap();

        }
    }
}
