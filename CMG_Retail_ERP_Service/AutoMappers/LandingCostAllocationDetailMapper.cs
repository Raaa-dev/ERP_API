using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.LandingCostAllocation.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class LandingCostAllocationDetailMapper : Profile
    {
        public LandingCostAllocationDetailMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<LandingCostAllocationDetail, LandingCostAllocationDetailReadDto>().ReverseMap();


            CreateMap<LandingCostAllocationDetail, LandingCostAllocationDetailWriteDto>().ReverseMap();

            CreateMap<LandingCostAllocationDetail, LandingCostAllocationDetailUpdateDto>().ReverseMap();

        }
    }
}
