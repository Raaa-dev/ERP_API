using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Customer.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class CustomerMapper : Profile
    {
        public CustomerMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<CustomerReadDto, Models.CustomerMaster>().ReverseMap();
            CreateMap<Models.CustomerMaster, CustomerReadDto>().ReverseMap();

            CreateMap<CustomerWriteDto, Models.CustomerMaster>().ReverseMap();
            CreateMap<Models.CustomerMaster, CustomerWriteDto>().ReverseMap();

            CreateMap<CustomerUpdateDto, Models.CustomerMaster>().ReverseMap();
            CreateMap<Models.CustomerMaster, CustomerUpdateDto>().ReverseMap();
        }
    }
}
