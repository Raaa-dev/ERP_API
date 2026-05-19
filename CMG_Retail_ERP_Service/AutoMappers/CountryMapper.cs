using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Brand.Dto;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.Country.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
   
    public class Country : Profile
    {
        public Country()
        {
            AllowNullDestinationValues = null;

            CreateMap<CountryReadDto, Models.CountryMaster>().ReverseMap();
            CreateMap<Models.CountryMaster, CountryReadDto>().ReverseMap();

            CreateMap<CountryWriteDto, Models.CountryMaster>().ReverseMap();
            CreateMap<Models.CountryMaster, CountryWriteDto>().ReverseMap();

            CreateMap<CountryUpdateDto, Models.CountryMaster>().ReverseMap();
            CreateMap<Models.CountryMaster, CountryUpdateDto>().ReverseMap();
        }
    }
}
