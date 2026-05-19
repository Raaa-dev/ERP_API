using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Coupon.Dto;
using CMG_Retail_ERP_Service.Repositories.Voucher.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class VoucherHeaderMapper : Profile
    {
        public VoucherHeaderMapper()
        {
            CreateMap<VoucherDetail, VoucherDetailReadDto>();


            CreateMap<VoucherHeader, VoucherHeaderReadDto>();

            CreateMap<VoucherHeaderWriteDto, VoucherHeader>()
                .ForMember(x => x.VoucherStoreMaps, opt => opt.Ignore())
                .ForMember(x => x.VoucherDetails, opt => opt.Ignore());

            CreateMap<VoucherHeaderUpdateDto, VoucherHeader>()
                .ForMember(x => x.VoucherStoreMaps, opt => opt.Ignore())
                .ForMember(x => x.VoucherDetails, opt => opt.Ignore());
        }
    }
}
