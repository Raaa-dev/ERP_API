using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Coupon.Dto;
using CMG_Retail_ERP_Service.Repositories.StockTakeSubmission.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class CouponHeaderMapper : Profile
    {
        public CouponHeaderMapper()
        {
            CreateMap<CouponDetail, CouponDetailReadDto>();


            CreateMap<CouponHeader, CouponHeaderReadDto>();

            CreateMap<CouponHeaderWriteDto, CouponHeader>()
                .ForMember(x => x.CouponStoreMaps, opt => opt.Ignore())
                .ForMember(x => x.CouponDetails, opt => opt.Ignore());

            CreateMap<CouponHeaderUpdateDto, CouponHeader>()
                .ForMember(x => x.CouponStoreMaps, opt => opt.Ignore())
                .ForMember(x => x.CouponDetails, opt => opt.Ignore());
        }
    }
}
