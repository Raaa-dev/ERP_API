using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.LandingCosFactor.Dto;
using CMG_Retail_ERP_Service.Enums;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class LandingCostFactorMapper : Profile
    {
        public LandingCostFactorMapper()
        {
            // READ DTO: C_F → C&F
            CreateMap<Models.LandingCostFactor, LandingCostFactorReadDto>()
                .ForMember(dest => dest.DeliveryTerms,
                    opt => opt.MapFrom(src =>
                        EnumExtensions.GetDescription(
                            Enum.Parse<LCFDeliveryTermsEnum>(src.DeliveryTerms)
                        )
                    ))
                // Raw DB value (C_F)
                .ForMember(dest => dest.DeliveryTermsCode,
                    opt => opt.MapFrom(src => src.DeliveryTerms));

            // WRITE DTO: store value exactly as sent (C_F)
            CreateMap<LandingCostFactorWriteDto, Models.LandingCostFactor>()
                .ForMember(dest => dest.DeliveryTerms,
                    opt => opt.MapFrom(src => src.DeliveryTerms));

            // UPDATE DTO: same
            CreateMap<LandingCostFactorUpdateDto, Models.LandingCostFactor>()
                .ForMember(dest => dest.DeliveryTerms,
                    opt => opt.MapFrom(src => src.DeliveryTerms));

            // Entity → WriteDto / UpdateDto (for GET BY ID)
            CreateMap<Models.LandingCostFactor, LandingCostFactorWriteDto>();
            CreateMap<Models.LandingCostFactor, LandingCostFactorUpdateDto>();
        }
    }

}
