using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Rebate.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class RebateMapper : Profile
    {
        public RebateMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<Models.SupplierRebate, RebateReadDto>();
        }
    }
}