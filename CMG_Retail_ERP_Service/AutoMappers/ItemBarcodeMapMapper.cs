using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ItemBarcodeMapMapper : Profile
    {
        public ItemBarcodeMapMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.ItemBarcodeMap, ItemBarcodeMapReadDto>().ReverseMap();

            CreateMap<Models.ItemBarcodeMap, ItemBarcodeMapWriteDto>().ReverseMap();
            CreateMap<Models.ItemBarcodeMap, ItemBarcodeMapUpdateDto>().ReverseMap();

        }
    }
}
