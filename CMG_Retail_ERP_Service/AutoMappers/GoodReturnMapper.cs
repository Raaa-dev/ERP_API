using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.DeliveryLocationMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.GoodReturn.Dto;
using CMG_Retail_ERP_Service.Repositories.PurchaseRequest.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class GoodReturnMapper : Profile
    {
        public GoodReturnMapper()
        {
            AllowNullDestinationValues = null;
            CreateMap<CompanyMaster, GoodReturnCompanyReadDto>().ReverseMap();
            CreateMap<StoreMaster, GoodReturnStoreReadDto>().ReverseMap();

            CreateMap<GoodsReturnHeader, GoodReturnReadDto>().ReverseMap();

            CreateMap<GoodsReturnHeader, GoodReturnWriteDto>().ReverseMap();

            CreateMap<GoodReturnUpdateDto, GoodsReturnHeader>()
              .ForMember(x => x.GoodsReturnDetails, opt => opt.Ignore());



        }
    }

}
