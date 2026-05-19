using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class SupplierMasterMapper : Profile
    {
        public SupplierMasterMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.StateProvinceMaster, SupplierStateProvinceReadDto>().ReverseMap();

            CreateMap<Models.SupplierMaster, SupplierReadDto>().ReverseMap();
            CreateMap<Models.SupplierMaster, SupplierWriteDto>().ReverseMap();
            CreateMap<Models.SupplierMaster, SupplierUpdateDto>().ReverseMap();

        }
    }
}
