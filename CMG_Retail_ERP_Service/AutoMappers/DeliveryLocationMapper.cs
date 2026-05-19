using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeliveryLocationMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSegment.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemSubCategory.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
  
    public class DeliveryLocationMapper : Profile
    {
        public DeliveryLocationMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.DeliveryLocationMaster, DeliveryLocationReadDto>().ReverseMap();

            CreateMap<DeliveryLocationMaster, DeliveryLocationWriteDto>().ReverseMap();
            CreateMap<DeliveryLocationMaster, DeliveryLocationUpdateDto>().ReverseMap();
        }
    }
}
