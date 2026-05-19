using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StoreTransferVerifyIn.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class TransferVerifyInMapper : Profile
    {
        public TransferVerifyInMapper()
        {
            AllowNullDestinationValues = null;
            // 1. Map Header
            CreateMap<TransferVerifyInHeader, StoreTransferVerifyInReadDto>()
                .ForMember(dest => dest.WorkflowStatusHistories, opt => opt.Ignore()); // Usually handled manually in Repository

            // 2. Map Details (Crucial for UI display)
            CreateMap<TransferVerifyInDetail, StoreTransferVerifyInDetailReadDto>();

            // 3. Map Write DTO to Entity (For Create/Update)
            CreateMap<StoreTransferVerifyInWriteDto, TransferVerifyInHeader>();
            CreateMap<StoreTransferVerifyInWriteDetailDto, TransferVerifyInDetail>();

            // 4. Map Update DTO to Entity (For Create/Update)
            CreateMap<StoreTransferVerifyInUpdateDto, TransferVerifyInHeader>()
                .ForMember(x => x.TransferVerifyInDetails, opt => opt.Ignore());
            CreateMap<StoreTransferVerifyInUpdateDetailDto, TransferVerifyInDetail>();
        }
    }
}