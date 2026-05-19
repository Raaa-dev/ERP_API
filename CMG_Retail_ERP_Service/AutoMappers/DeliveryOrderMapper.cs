using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeliveryOrder.Dto;
using CMG_Retail_ERP_Service.Repositories.SaleOrder.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class DeliveryOrderMapper : Profile
    {
        public DeliveryOrderMapper()
        {
            // ── Create DTO → Entity ──────────────────────────────────────────────
            CreateMap<DeliveryOrderCreateDto, DeliveryOrderHeader>();
            CreateMap<DeliveryOrderDetailCreateDto, DeliveryOrderDetail>();
            // ── Update DTO → Entity ──────────────────────────────────────────────
            CreateMap<DeliveryOrderUpdateDto, DeliveryOrderHeader>()
            .ForMember(dest => dest.DeliveryOrderDetails, opt => opt.Ignore());;
            CreateMap<DeliveryOrderDetailUpdateDto, DeliveryOrderDetail>();
            // ── Entity → Read DTO ────────────────────────────────────────────────
            CreateMap<DeliveryOrderHeader, DeliveryOrderReadDto>();
            CreateMap<DeliveryOrderDetail, DeliveryOrderDetailReadDto>()
                .ForMember(
                    dest => dest.TaxCode,
                    opt => opt.MapFrom(src =>
                        src.SoDetail.RetailTax.TaxCode) // map directly from the navigation property
                );
            CreateMap<SaleOrderDetail, SaleOrderDetailReadDto>();
            CreateMap<SalesOrderHeader, SelectedSaleOrderReadDto>();
            //
            // CreateMap<List<DeliveryOrderHeader>,List<DeliveryOrderReadDto>>();
        }
    }
}
