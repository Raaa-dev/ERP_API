using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ImplodeExplode.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ImplodeExplodeDetailMapper : Profile
    {
        public ImplodeExplodeDetailMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<ImplodeExplodeDetail, ImplodeExplodeDetailReadDto>().ReverseMap();

            CreateMap<ImplodeExplodeDetail, ImplodeExplodeDetailWriteDto>().ReverseMap();


        }
    }
}
