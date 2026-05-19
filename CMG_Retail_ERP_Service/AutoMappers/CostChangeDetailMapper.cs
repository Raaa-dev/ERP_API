using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class CostChangeDetailMapper : Profile
    {
        public CostChangeDetailMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<CostChangeDetail, CostChangeDetailReadDto>().ReverseMap();


            CreateMap<CostChangeDetail, CostChangeDetailWriteDto>().ReverseMap();

            CreateMap<CostChangeDetail, CostChangeDetailUpdateDto>().ReverseMap();

        }
    }
}
