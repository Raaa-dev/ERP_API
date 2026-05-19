using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.MembershipMaster.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class MembershipMasterMapper : Profile
    {
        public MembershipMasterMapper()
        {
            CreateMap<MembershipMaster, MembershipMasterReadDto>();
            CreateMap<MembershipMasterWriteDto, MembershipMaster>();
            CreateMap<MembershipMasterUpdateDto, MembershipMaster>();
        }
    }
}
