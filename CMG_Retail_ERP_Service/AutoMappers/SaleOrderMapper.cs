using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleDebitNote.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class SaleOrderMapper : Profile
    {
        public SaleOrderMapper()
        {
            AllowNullDestinationValues = null;
            
            CreateMap<SalesOrderHeader, SalesOrderReadDto>()
                .ForMember(dest => dest.CreatedByUserName,
                    opt => opt.MapFrom(src => src.CreatedByUser.Username))
                .ForMember(dest => dest.UpdatedByUserName,
                    opt => opt.MapFrom(src => src.UpdatedByUser.Username))
                .ForMember(dest => dest.StoreName,
                    opt => opt.MapFrom(src => src.Store.StoreCode +"-"+src.Store.StoreAddressEn));
            CreateMap<CompanyMaster, CompanyReadDto>();
            CreateMap<Currency, CurrencyReadDto>().ReverseMap();
            // Create mapping (WriteDto -> Entity);
            CreateMap<SalesOrderUpdateDto, SalesOrderHeader>()
                .ForMember(dest => dest.SaleOrderDetails, opt => opt.Ignore());
            CreateMap<SalesOrderCreateDto, SalesOrderHeader>();
            CreateMap<SaleOrderDetail, SaleOrderDetailReadDto>()
                .ForMember(dest => dest.ItemId,
                    opt => opt.MapFrom(src => src.ItemStore.Item.Id))
                .ForMember(dest => dest.ItemName,
                    opt => opt.MapFrom(src => src.ItemStore.Item.ItemDescriptionEn))
                .ForMember(dest => dest.ItemName2,
                    opt => opt.MapFrom(src => src.ItemStore.Item.ItemDescriptionKh))
                .ForMember(dest => dest.ItemCode,
                    opt => opt.MapFrom(src => src.ItemStore.Item.ItemCode))
                .ForMember(dest => dest.UomDescription,
                    opt => opt.MapFrom(src => src.ItemStore.Item.Uom.UomDescription))                 
                .ForMember(dest => dest.RetailTaxCode,
                    opt => opt.MapFrom(src => src.RetailTax.TaxCode));
            CreateMap<SaleOrderDetailCreateDto, SaleOrderDetail>();
            CreateMap<SaleOrderDetailUpdateDto, SaleOrderDetail>();

            CreateMap<SaleOrderInvoiceHeader, SaleOrderInvoiceReadDto>()
                .ForMember(dest => dest.DeliveryOrderNumber,
                    opt => opt.MapFrom(src => src.DeliveryOrder.DeliveryOrderNumber))
                .ForMember(dest => dest.StoreName,
                    opt => opt.MapFrom(src =>   src.DeliveryOrder.Store.StoreCode+"-"+src.DeliveryOrder.Store.StoreNameEn))
                .ForMember(dest => dest.CompanyName,
                    opt => opt.MapFrom(src => src.DeliveryOrder.Company.CompanyNameEn))
                .ForMember(dest => dest.SalePerson,
                    opt => opt.MapFrom(src => src.DeliveryOrder.SalePersonUser.Username));
            CreateMap<DeliveryOrderHeader, DeliveryOrderReadDto>();
            CreateMap<DeliveryOrderDetail, DeliveryOrderDetailReadDto>();
            CreateMap<SaleOrderInvoiceDetail, SaleOrderInvoiceDetailReadDto>();
        }
    }
}
