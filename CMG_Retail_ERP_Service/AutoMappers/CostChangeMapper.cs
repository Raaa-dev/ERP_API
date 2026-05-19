using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using DocumentFormat.OpenXml.ExtendedProperties;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class CostChangeMapper : Profile
    {
        public CostChangeMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.CompanyMaster, CostChangeCompanyReadDto>().ReverseMap();
            CreateMap<Models.SupplierMaster, CostChangeSupplierReadDto>().ReverseMap();
            CreateMap<Models.SupplierContractMaster , CostChangeSupplierContractReadDto>().ReverseMap();

            CreateMap<CostChangeHeader, CostChangeReadDto>().ReverseMap();


            CreateMap<CostChangeHeader, CostChangeWriteDto>().ReverseMap();

            CreateMap<CostChangeUpdateDto, CostChangeHeader>()
              .ForMember(x => x.CostChangeDetails, opt => opt.Ignore())
              .ForMember(x => x.CostChangeStoreMaps, opt => opt.Ignore());



        }
    }
}
