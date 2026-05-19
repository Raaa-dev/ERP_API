using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.Currency.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleCreditNote.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class SaleCreditNoteMapper : Profile
    {
        public SaleCreditNoteMapper()
        {
            AllowNullDestinationValues = null;
            
            CreateMap<SoInvoiceCreditNoteHeader, SaleCreditNoteReadDto>()
            .ForMember(dest => dest.DeliveryOrderId,
                    opt => opt.MapFrom(src => src.OriginalInvoice.DeliveryOrder.Id))
            .ForMember(dest => dest.CreatedByUserName,
                opt => opt.MapFrom(src => src.CreatedByUser.Username))
            .ForMember(dest => dest.StoreName,
                opt => opt.MapFrom(src => src.Store.StoreCode+"-"+src.Store.StoreNameEn))
            .ForMember(dest => dest.CustomerName,
                opt => opt.MapFrom(src => src.Customer.CustomerCode+"-"+src.Customer.CustomerNameEn))
            .ForMember(dest => dest.Currency,
                opt => opt.MapFrom(src => src.Customer.Currency.CurrencyCode))
            .ForMember(dest => dest.CreditTerm,
                opt => opt.MapFrom(src => src.Customer.CreditTerm.CreditTermDescription)) 
            .ForMember(dest => dest.TotalAmount,
                opt => opt.MapFrom(src => src.OriginalInvoice.TotalAmount)) ;
                CreateMap<SoInvoiceCreditNoteDetail, SaleCreditNoteDetailReadDto>()
                    .ForMember(dest => dest.ItemId,
                        opt => opt.MapFrom(src => src.ItemStore.Item.Id))
                    .ForMember(dest => dest.ItemName,
                        opt => opt.MapFrom(src => src.ItemStore.Item.ItemDescriptionEn))
                    .ForMember(dest => dest.ItemCode,
                        opt => opt.MapFrom(src => src.ItemStore.Item.ItemCode))
                    .ForMember(dest => dest.UomDescription,
                        opt => opt.MapFrom(src => src.ItemStore.Item.Uom.UomDescription))
                     .ForMember(dest => dest.RetailTaxCode,
                        opt => opt.MapFrom(src => src.ItemStore.Item.WholesalePrice.TaxRate.TaxCode))
                      .ForMember(dest => dest.UnitCost,
                        opt => opt.MapFrom(src => src.ItemStore.Item.WholesalePrice.UnitCostExclTax2dp))
                       .ForMember(dest => dest.UnitPriceExclTax,
                        opt => opt.MapFrom(src => src.ItemStore.Item.WholesalePrice.UnitCostExclTax))
                       .ForMember(dest => dest.UnitPriceIncTax,
                        opt => opt.MapFrom(src => src.ItemStore.Item.WholesalePrice.SellPrice))

                       .ForMember(dest => dest.Margin,
                        opt => opt.MapFrom(src => src.ItemStore.Item.WholesalePrice.NetMargin))

                       .ForMember(dest => dest.RetailTaxRatePercentage,
                        opt => opt.MapFrom(src => src.ItemStore.Item.WholesalePrice.TaxRate.TaxRatePercentage))
                    ;
            CreateMap<SaleCreditNoteUpdateDto, SoInvoiceCreditNoteHeader>()
            .ForMember(dest => dest.SoInvoiceCreditNoteDetails, opt => opt.Ignore());
            CreateMap<SaleCreditNoteCreateDto , SoInvoiceCreditNoteHeader>();
            CreateMap<SaleCreditNoteDetailCreateDto , SoInvoiceCreditNoteDetail>();
            CreateMap<SaleOrderInvoiceHeader , SelectedInvoiceReadDto>();
            CreateMap<CompanyMaster, CompanyReadDto>().ReverseMap();
            CreateMap<Currency, CurrencyReadDto>().ReverseMap();
          
        }
    }
}
