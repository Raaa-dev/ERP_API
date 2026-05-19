using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.ItemDivision.Dto;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ItemImageMapper : Profile
    {
        public ItemImageMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.ItemImage, ItemImageReadDto>().ReverseMap();

            CreateMap<Models.ItemImage, ItemImageWriteDto>().ReverseMap();
        }
    }
}
