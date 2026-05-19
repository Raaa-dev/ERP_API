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

    public class LandingCostAllocationMapper : Profile
    {
        public LandingCostAllocationMapper()
        {
            AllowNullDestinationValues = null;

            
            CreateMap<LandingCostFactor, AllocationLandingCostFactorReadDto>().ReverseMap();

            CreateMap<LandingCostAllocationHeader, LandingCostAllocationReadDto>().ReverseMap();


            CreateMap<LandingCostAllocationHeader, LandingCostAllocationWriteDto>().ReverseMap();

            CreateMap<LandingCostAllocationUpdateDto, LandingCostAllocationHeader>()
              .ForMember(x => x.LandingCostAllocationDetails, opt => opt.Ignore());



        }
    }
}
