using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.InvoiceMatching.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class InvoiceMatchingHeaderMapper : Profile
    {
        public InvoiceMatchingHeaderMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<InvoiceMatchingHeader, InvoiceMatchingHeaderReadDto>().ReverseMap();


            CreateMap<InvoiceMatchingHeader, InvoiceMatchingHeaderWriteDto>().ReverseMap();

            CreateMap<InvoiceMatchingHeaderUpdateDto, InvoiceMatchingHeader>()
              .ForMember(x => x.InvoiceMatchingInvoices, opt => opt.Ignore())
              .ForMember(x => x.InvoiceMatchingProformaInvoices, opt => opt.Ignore());



        }
    }
}
