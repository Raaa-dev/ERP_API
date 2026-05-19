using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StoreTransferVariance.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class TransferVarianceMapper : Profile
    {
        public TransferVarianceMapper()
        {
            AllowNullDestinationValues = null;
            // 1. Map Header
            CreateMap<TransferVarianceHeader, StoreTransferVarianceReadDto>()
                .ForMember(dest => dest.WorkflowStatusHistories, opt => opt.Ignore()); // Usually handled manually in Repository

            // 2. Map Details (Crucial for UI display)
            CreateMap<TransferVarianceDetail, StoreTransferVarianceDetailReadDto>();

            // 3. Map Update DTO to Entity (For Create/Update)
            CreateMap<StoreTransferVarianceUpdateDto, TransferVarianceHeader>()
                .ForMember(x => x.TransferVarianceDetails, opt => opt.Ignore());
            CreateMap<StoreTransferVarianceUpdateDetailDto, TransferVarianceDetail>();
        }
    }
}