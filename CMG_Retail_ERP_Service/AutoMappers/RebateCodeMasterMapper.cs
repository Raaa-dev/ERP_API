using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.RebateCodeMaster.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class RebateCodeMasterMapper : Profile
    {
        public RebateCodeMasterMapper() {

            CreateMap<RebateCodeMasterWriteDto, Models.RebateCodeMaster>();
            CreateMap<RebateCodeMasterUpdateDto, Models.RebateCodeMaster>();
            CreateMap<Models.RebateCodeMaster, RebateCodeMasterReadDto>();
        }
    }
}
