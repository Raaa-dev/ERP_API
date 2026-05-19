using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.PriceChange.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class PriceChangeHeaderMapper : Profile
    {
        public PriceChangeHeaderMapper()
        {
            AllowNullDestinationValues = true;

            CreateMap<PriceChangeHeader, PriceChangeHeaderReadDto>();

            CreateMap<PriceChangeHeaderWriteDto, PriceChangeHeader>()
                .ForMember(x => x.PriceChangeDetails, opt => opt.Ignore())
                .ForMember(x => x.PriceChangeStoreMaps, opt => opt.Ignore());

            CreateMap<PriceChangeHeaderUpdateDto, PriceChangeHeader>()
                .ForMember(x => x.PriceChangeDetails, opt => opt.Ignore())
                .ForMember(x => x.PriceChangeStoreMaps, opt => opt.Ignore());
        }
    }
}
