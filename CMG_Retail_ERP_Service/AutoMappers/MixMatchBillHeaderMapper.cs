using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.MixMatchTotalBill.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class MixMatchBillHeaderMapper : Profile
    {
        public MixMatchBillHeaderMapper()
        {
            AllowNullDestinationValues = true;

            CreateMap<MixMatchBillHeader, MixMatchBillHeaderReadDto>();

            CreateMap<MixMatchBillHeaderWriteDto, MixMatchBillHeader>()
                .ForMember(x => x.MixMatchBillDetails, opt => opt.Ignore())
                .ForMember(x => x.MixMatchBillStoreMaps, opt => opt.Ignore());

            CreateMap<MixMatchBillHeaderUpdateDto, MixMatchBillHeader>()
                .ForMember(x => x.MixMatchBillDetails, opt => opt.Ignore())
                .ForMember(x => x.MixMatchBillStoreMaps, opt => opt.Ignore());
        }
    }
}
