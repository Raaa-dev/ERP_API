using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.MembershipAccount.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class MembershipAccountMapper : Profile
    {
        public MembershipAccountMapper()
        {
            CreateMap<MembershipAccount, MembershipAccountReadDto>();
            CreateMap<MembershipAccountWriteDto, MembershipAccount>();
            CreateMap<MembershipAccountUpdateDto, MembershipAccount>();
        }
    }
}
