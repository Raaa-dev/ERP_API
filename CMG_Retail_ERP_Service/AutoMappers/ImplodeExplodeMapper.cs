using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.ImplodeExplode.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ImplodeExplodeMapper : Profile
    {
        public ImplodeExplodeMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<ImplodeExplodeHeader, ImplodeExplodeReadDto>().ReverseMap();
            CreateMap<ImplodeExplodeHeader, ImplodeExplodeWriteDto>().ReverseMap();
            CreateMap<ImplodeExplodeUpdateDto, ImplodeExplodeHeader>()
            .ForMember(x => x.ImplodeExplodeDetails, opt => opt.Ignore());


        }
    }
}
