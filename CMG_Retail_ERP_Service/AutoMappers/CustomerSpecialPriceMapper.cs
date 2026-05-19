using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class CustomerSpecialPriceProfile : Profile
    {
        public CustomerSpecialPriceProfile()
        {
            CreateMap<CustomerSpecialPriceHeader, CustomerSpecialPriceReadDto>()
                .ForMember(dest => dest.CustomerName,
                    opt => opt.MapFrom(src => src.Customer.CustomerNameEn))
                .ForMember(dest => dest.CreateByUserName,
                opt => opt.MapFrom(src => src.CreatedByUser.Username));

            CreateMap<CustomerSpecialPriceDetail, CustomerSpecialPriceDetailReadDto>();
            // Create mapping (WriteDto -> Entity)
            CreateMap<CustomerSpecialPriceWriteDto, CustomerSpecialPriceHeader>()
                .ForMember(dest => dest.CustomerSpecialPriceDetails, opt => opt.Ignore()); // handled manually
            CreateMap<CustomerSpecialPriceUpdateDto, CustomerSpecialPriceHeader>()
                .ForMember(dest => dest.CustomerSpecialPriceDetails, opt => opt.Ignore()); // handled
            //CreateMap<CustomerSpecialPriceDetail, CustomerSpecialPriceDetailUpdateDto>()
            //  .ForMember(dest => dest.ItemId,
            //      opt => opt.MapFrom(src => src.ItemStore.ItemId));


        }
    }

}