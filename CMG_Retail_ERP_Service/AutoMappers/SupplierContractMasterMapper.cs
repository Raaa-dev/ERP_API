using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Supplier.Dto;
using CMG_Retail_ERP_Service.Repositories.SupplierContract.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class SupplierContractMasterMapper : Profile
    {
        public SupplierContractMasterMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<Models.SupplierContractMaster, PrimaryContractReadDto>().ReverseMap();

            CreateMap<Models.SupplierMaster, ContractSupplierReadDto>().ReverseMap();

            CreateMap<Models.SupplierContractMaster, SupplierContractReadDto>().ReverseMap();
            CreateMap<Models.SupplierContractMaster, SupplierContractWriteDto>().ReverseMap();

            CreateMap<Models.SupplierContractMaster, SupplierContractUpdateDto>().ReverseMap();

        }
    }
}
