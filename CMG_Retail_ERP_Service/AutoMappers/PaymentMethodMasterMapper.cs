using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.PaymentMethod.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class PaymentMethodMasterMapper : Profile
    {
        public PaymentMethodMasterMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.PaymentMethodMaster, PaymentMethodReadDto>().ReverseMap();

            CreateMap<PaymentMethodWriteDto, Models.PaymentMethodMaster>().ReverseMap();
            CreateMap<Models.PaymentMethodMaster, PaymentMethodUpdateDto>().ReverseMap();
        }
    }
}
