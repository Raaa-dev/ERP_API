using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ItemComponentMapMapper : Profile
    {
        public ItemComponentMapMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.ItemComponentMap, ItemComponentReadDto>().ReverseMap();

            CreateMap<Models.ItemComponentMap, ItemComponentWriteDto>().ReverseMap();


        }
    }
}
