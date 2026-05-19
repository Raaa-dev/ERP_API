using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.PromotionGroup.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class PromotionGroupMapper : Profile
    {
        public PromotionGroupMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.PromotionGroup, PromotionGroupReadDto>().ReverseMap();

            CreateMap<PromotionGroup, PromotionGroupWriteDto>().ReverseMap();
            CreateMap<PromotionGroup, PromotionGroupUpdateDto>().ReverseMap();
        }
    }
}
