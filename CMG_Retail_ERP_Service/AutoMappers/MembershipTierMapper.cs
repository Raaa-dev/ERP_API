using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.MembershipTier.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class MembershipTierMapper : Profile
    {
        public MembershipTierMapper()
        {
            CreateMap<MembershipTierWriteDto, MembershipTier>();
            CreateMap<MembershipTierUpdateDto, MembershipTier>();
            CreateMap<MembershipTier, MembershipTierReadDto>()
                .ForMember(dest => dest.MembershipTierItemMaps, opt => opt.MapFrom(src => src.MembershipTierItemMaps));
            CreateMap<MembershipTierItemMap, MembershipTierItemMapReadDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ItemId))
                .ForMember(dest => dest.ItemCode,
                    opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemCode : string.Empty))
                .ForMember(dest => dest.ItemDescriptionEn,
                    opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemDescriptionEn : string.Empty))
                .ForMember(dest => dest.ItemDescriptionKh,
                    opt => opt.MapFrom(src => src.Item != null ? src.Item.ItemDescriptionKh : string.Empty))
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.Item != null ? src.Item.Status : string.Empty));
        }
    }
}
