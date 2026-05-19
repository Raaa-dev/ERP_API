using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.UOM.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class UomMasterMapper : Profile
    {
        public UomMasterMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.UomMaster, UOMReadDto>();

            CreateMap<UOMWriteDto, Models.UomMaster>().ReverseMap();
            CreateMap<Models.UomMaster, UOMUpdateDto>().ReverseMap();
        }
    }
}
