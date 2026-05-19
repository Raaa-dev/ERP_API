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

    public class InvoiceMatchingProformaMapper : Profile
    {
        public InvoiceMatchingProformaMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<InvoiceMatchingProformaInvoice, InvoiceMatchingProformaInvoiceReadDto>().ReverseMap();


            CreateMap<InvoiceMatchingProformaInvoice, InvoiceMatchingProformaInvoiceWriteDto>().ReverseMap();


        }
    }
}
