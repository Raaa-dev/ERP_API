using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Disposal.Dto;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class DisposalMapper : Profile
    {
        public DisposalMapper()
        {
            AllowNullDestinationValues = null;
            // 1. Map Header
            CreateMap<DisposalHeader, DisposalReadDto>()
                .ForMember(dest => dest.WorkflowStatusHistories, opt => opt.Ignore()); // Usually handled manually in Repository

            // 2. Map Company
            CreateMap<CompanyMaster, DisposalCompanyReadDto>();

            // 3. Map Store
            CreateMap<StoreMaster, DisposalStoreReadDto>();
            // 4. Map Supplier
            CreateMap<SupplierMaster, DisposalSupplierReadDto>();
            // 5. Map SupplierContract
            CreateMap<SupplierContractMaster, DisposalSupplierContractReadDto>();

            // 6. Map Details (Crucial for UI display)
            CreateMap<DisposalDetail, DisposalDetailReadDto>();

            // 7. Map Write DTO to Entity (For Create/Update)
            CreateMap<DisposalWriteDto, DisposalHeader>();
            CreateMap<DisposalDetailWriteDto, DisposalDetail>();

            // 8. Map Update DTO to Entity (For Create/Update)
            CreateMap<DisposalUpdateDto, DisposalHeader>()
                .ForMember(x => x.DisposalDetails, opt => opt.Ignore());
            CreateMap<DisposalDetailUpdateDto, DisposalDetail>();
        }
    }
}
