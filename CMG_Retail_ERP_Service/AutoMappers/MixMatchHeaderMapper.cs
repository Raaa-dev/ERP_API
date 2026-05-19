using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.MixMatchPromotion.Dto;
using CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class MixMatchHeaderMapper : Profile
    {
        public MixMatchHeaderMapper()
        {
            AllowNullDestinationValues = true;

            CreateMap<MixMatchHeader, MixMatchHeaderReadDto>();

            CreateMap<MixMatchHeaderWriteDto, MixMatchHeader>()
                .ForMember(x => x.MixMatchDetails, opt => opt.Ignore())
                .ForMember(x => x.MixMatchStoreMaps, opt => opt.Ignore());

            CreateMap<MixMatchHeaderUpdateDto, MixMatchHeader>()
                .ForMember(x => x.MixMatchDetails, opt => opt.Ignore())
                .ForMember(x => x.MixMatchStoreMaps, opt => opt.Ignore());
        }
    }
}
