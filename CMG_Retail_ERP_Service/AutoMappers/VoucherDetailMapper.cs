using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Repositories.Voucher.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class VoucherDetailMapper : Profile
    {
        public VoucherDetailMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.VoucherDetail, VoucherDetailReadDto>().ReverseMap();


        }
    }
}
