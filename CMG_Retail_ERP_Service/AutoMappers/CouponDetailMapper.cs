using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Coupon.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class CouponDetailMapper : Profile
    {
        public CouponDetailMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.CouponDetail, CouponDetailReadDto>().ReverseMap();


        }
    }
}
