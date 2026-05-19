using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class Currency : Profile
    {
        public Currency()
        {
            AllowNullDestinationValues = null;

            CreateMap<CurrencyReadDto, Models.CurrencyMaster>().ReverseMap();
            CreateMap<Models.CurrencyMaster, CurrencyReadDto>().ReverseMap();

            CreateMap<CurrencyWriteDto, Models.CurrencyMaster>().ReverseMap();
            CreateMap<Models.CurrencyMaster, CurrencyWriteDto>().ReverseMap();
        }
    }
}
