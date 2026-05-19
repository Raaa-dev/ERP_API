using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CreditNoteMatching.Dto;
using CMG_Retail_ERP_Service.Repositories.GoodReturnCollection.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class CreditNoteMatchingMapper : Profile
    {
        public CreditNoteMatchingMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<CreditNoteMatchingHeader, CreditNoteMatchingReadDto>().ReverseMap();

            CreateMap<CreditNoteMatchingHeader, CreditNoteMatchingWriteDto>().ReverseMap();

            CreateMap<CreditNoteMatchingUpdateDto, CreditNoteMatchingHeader>().ReverseMap();



        }
    }
}
