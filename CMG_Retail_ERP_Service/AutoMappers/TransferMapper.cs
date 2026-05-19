using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StoreTransfer.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class TransferMapper : Profile
    {
        public TransferMapper()
        {
            AllowNullDestinationValues = null;
            // 1. Map Header
            CreateMap<TransferHeader, StoreTransferReadDto>()
                .ForMember(dest => dest.WorkflowStatusHistories, opt => opt.Ignore()); // Usually handled manually in Repository

            // 2. Map Company
            CreateMap<CompanyMaster, TransferCompanyReadDto>();

            // 3. Map Store
            CreateMap<StoreMaster, TransferStoreReadDto>();

            // 4. Map Details (Crucial for UI display)
            CreateMap<TransferDetail, StoreTransferDetailReadDto>();

            // 5. Map Write DTO to Entity (For Create/Update)
            CreateMap<StoreTransferWriteDto, TransferHeader>();
            CreateMap<StoreTransferWriteDetailDto, TransferDetail>();

            // 6. Map Update DTO to Entity (For Create/Update)
            CreateMap<StoreTransferUpdateDto, TransferHeader>()
                .ForMember(x => x.TransferDetails, opt => opt.Ignore());
            CreateMap<TransferUpdateDetailDto, TransferDetail>();
        }
    }
}