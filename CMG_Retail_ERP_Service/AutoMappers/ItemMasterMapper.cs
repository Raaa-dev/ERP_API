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
    public class ItemMasterMapper : Profile
    {
        public ItemMasterMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<Models.ItemMaster, ItemInnerReadDto>().ReverseMap();


            CreateMap<ItemStoreMap, ItemMasterStoreMapReadDto>().ReverseMap();
            CreateMap<ItemDivision, DivisionShortReadDto>().ReverseMap();
            CreateMap<ItemDepartment, DepartmentShortReadDto>().ReverseMap();
            CreateMap<ItemCategory, CategoryShortReadDto>().ReverseMap();
            CreateMap<ItemSubCategory, SubCategoryShortReadDto>().ReverseMap();
            CreateMap<ItemSegment, SegmentShortReadDto>().ReverseMap();

            CreateMap<ItemMaster, ItemMasterReadDto>()
                .ForMember(dest => dest.ItemSupplierMaps,
                           opt => opt.MapFrom(src => src.ItemSupplierMaps))
                .ForMember(dest => dest.ItemBarcodeMaps,
                           opt => opt.MapFrom(src => src.ItemBarcodeMaps))
                .ForMember(dest => dest.InventoryBatches, opt => opt.Ignore());


            //CreateMap<Models.ItemMaster, ItemMasterReadDto>().ReverseMap();

            //CreateMap<Models.ItemMaster, ItemMasterReadDto>()
            //.ForMember(dest => dest.Company, opt => opt.MapFrom(src => src.Company));

            CreateMap<Models.ItemMaster, ItemMasterWriteDto>().ReverseMap();
            CreateMap<Models.InventoryBatch, InventoryBatchReadDto>();
            CreateMap<InventoryStockBalance, InventoryStockBalanceReadDto>();

            CreateMap<ItemMasterUpdateDto, Models.ItemMaster>()
              .ForMember(x => x.ItemStoreMaps, opt => opt.Ignore());

        }
    }
}
