using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Voucher.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class VoucherStoreMapMapper : Profile
    {
        public VoucherStoreMapMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.VoucherStoreMap, VoucherStoreMapReadDto>().ReverseMap();

            CreateMap<Models.VoucherStoreMap, VoucherStoreMapWriteDto>().ReverseMap();


        }
    }
}
