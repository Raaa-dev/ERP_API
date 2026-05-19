using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.ExchangeRateMaster.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ExchangeRateMasterMapper : Profile
    {
        public ExchangeRateMasterMapper()
        {

            AllowNullDestinationValues = null;

            CreateMap<ExchangeRateMasterReadDto, Models.ExchangeRateMaster>().ReverseMap();
            CreateMap<Models.ExchangeRateMaster, ExchangeRateMasterReadDto>().ReverseMap();

            CreateMap<ExchangeRateMasterWriteDto, Models.ExchangeRateMaster>().ReverseMap();
            CreateMap<Models.ExchangeRateMaster, ExchangeRateMasterWriteDto>().ReverseMap();

            CreateMap<ExchangeRateMasterUpdateDto, Models.ExchangeRateMaster>().ReverseMap();
            CreateMap<Models.ExchangeRateMaster, ExchangeRateMasterUpdateDto>().ReverseMap();
        }
    }
}
