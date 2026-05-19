using AutoMapper;
using ClosedXML.Report.Utils;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Company.Dto;
using CMG_Retail_ERP_Service.Repositories.Customer.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleDebitNote.Dto;
using DocumentFormat.OpenXml.Spreadsheet;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class SaleDebitNoteMapper: Profile
    {
        public SaleDebitNoteMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<SoInvoiceDebitNoteHeader, SaleDebitNoteReadDto>()
                .ForMember(dest => dest.CreatedByUserName,
                    opt => opt.MapFrom(src => src.CreatedBy != null ? src.CreatedBy.Username : "N/A"))
                .ForMember(dest => dest.StoreName,
                    opt => opt.MapFrom(src => src.Store.StoreCode + "-" + src.Store.StoreNameEn))
                .ForMember(dest => dest.CustomerName,
                    opt => opt.MapFrom(src => src.Customer.CustomerCode + "-" + src.Customer.CustomerNameEn))
                .ForMember(dest => dest.Currency,
                    opt => opt.MapFrom(src => src.Customer.Currency.CurrencyCode))
                .ForMember(dest => dest.CreditTerm,
                    opt => opt.MapFrom(src => src.Customer.CreditTerm.CreditTermDescription));
                //.ForMember(dest => dest.TotalAmount,
                //    opt => opt.MapFrom(src => src.SoInvoiceCreditNote.OriginalInvoice.TotalAmount));
            CreateMap<SoInvoiceDebitNoteDetail, SaleDebitNoteDetailReadDto>()
                .ForMember(dest => dest.ItemName,
                 opt => opt.MapFrom(src => src.ItemStore!.SaleOrderDetails!.FirstOrDefault()!.ItemStore.Item.ItemDescriptionEn))
                .ForMember(dest => dest.ItemCode,
                 opt => opt.MapFrom(src => src.ItemStore!.SaleOrderDetails!.FirstOrDefault()!.ItemStore.Item.ItemCode))
                .ForMember(dest => dest.UomDescription,
                  opt => opt.MapFrom(src => src.ItemStore!.SaleOrderDetails!.FirstOrDefault()!.ItemStore.Item.Uom.UomDescription))
                .ForMember(dest => dest.RetailTaxCode,
                   opt => opt.MapFrom(src => src.ItemStore!.SaleOrderDetails!.FirstOrDefault()!.RetailTax.TaxCode))
                .ForMember(dest => dest.ExpiryDate,
                    opt => opt.MapFrom(src => src.ItemStore!.SaleOrderDetails!.FirstOrDefault()!.ExpiryDate))
                .ForMember(dest => dest.UnitCost,
                opt => opt.MapFrom(src => src.ItemStore!.SaleOrderDetails!.FirstOrDefault()!.UnitCost))
                .ForMember(dest => dest.UnitPriceExclTax,
                opt => opt.MapFrom(src => src.ItemStore!.SaleOrderDetails!.FirstOrDefault()!.ItemStore.Item.WholesalePrice!.PriceExcTax))
                .ForMember(dest => dest.UnitPriceIncTax,
                opt => opt.MapFrom(src => src.ItemStore!.SaleOrderDetails!.FirstOrDefault()!.UnitPriceIncTax))
                 .ForMember(dest => dest.Margin,
                opt => opt.MapFrom(src => src.ItemStore!.SaleOrderDetails!.FirstOrDefault()!.Margin))
                .ForMember(dest => dest.TaxAmount,
                opt => opt.MapFrom(src => src.ItemStore!.SaleOrderDetails!.FirstOrDefault()!.TaxAmount))
                .ForMember(dest => dest.TotalAmount,
                opt => opt.MapFrom(src => src.ItemStore!.SaleOrderDetails!.FirstOrDefault()!.TotalAmount))

            ;
            CreateMap<SaleDebitNoteCreateDto, SoInvoiceDebitNoteHeader>();
            CreateMap<CompanyMaster, CompanyReadDto>();
            CreateMap<CustomerMaster, CustomerReadDto>();
            CreateMap<SaleDebitNoteDetailCreateDto , SoInvoiceDebitNoteDetail>();
            CreateMap<SaleDebitNoteUpdateDto, SoInvoiceDebitNoteHeader>()
                .ForMember(dest => dest.SoInvoiceDebitNoteDetails, opt => opt.Ignore());
            CreateMap<SaleDebitNoteDetailUpdateDto, SoInvoiceDebitNoteDetail>();
        }
        
    }
}