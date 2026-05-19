using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.ReasonCodeMaster.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class ReasonCodeMasterMapper : Profile
    {
        public ReasonCodeMasterMapper()
        {
            CreateMap<ReasonCodeMaster, ReasonCodeMasterReadDto>();
            CreateMap<ReasonCodeMasterWriteDto, ReasonCodeMaster>();
            CreateMap<ReasonCodeMasterUpdateDto, ReasonCodeMaster>();
        }
    }
}
