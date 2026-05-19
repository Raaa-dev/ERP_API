using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemGroup.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ItemGroupDetailMapper : Profile
    {
        public ItemGroupDetailMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<ItemGroupDetail, ItemGroupDetailReadDto>().ReverseMap();


            CreateMap<ItemGroupDetail, ItemGroupDetailWriteDto>().ReverseMap();


        }
    }
}
