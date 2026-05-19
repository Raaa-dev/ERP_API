using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
   
    public class CompanyMapper : Profile
    {
        public CompanyMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<Models.CurrencyMaster, CompanyCurrencyReadDto>().ReverseMap();
            CreateMap<Models.StateProvinceMaster, CompanyStateProvinceReadDto>().ReverseMap();


            CreateMap<CompanyReadDto, Models.CompanyMaster>().ReverseMap();
            CreateMap<Models.CompanyMaster, CompanyReadDto>().ReverseMap();

            CreateMap<CompanyWriteDto, Models.CompanyMaster>().ReverseMap();
            CreateMap<Models.CompanyMaster, CompanyWriteDto>().ReverseMap();

            CreateMap<CompanyUpdateDto, Models.CompanyMaster>().ReverseMap();
            CreateMap<Models.CompanyMaster, CompanyUpdateDto>().ReverseMap();
        }
    }
}
