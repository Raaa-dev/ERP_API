using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
 
    public class ItemSupplierMapMapper : Profile
    {
        public ItemSupplierMapMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.ItemSupplierMap, ItemSupplierPrimaryReadDto>().ReverseMap();

            CreateMap<Models.ItemSupplierMap, ItemSupplierMapReadDto>().ReverseMap();

            CreateMap<Models.ItemSupplierMap, ItemSupplierMapWriteDto>().ReverseMap();
            CreateMap<Models.ItemSupplierMap, ItemSupplierMapUpdateDto>().ReverseMap();

        }
    }
}
