using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.StockTakeSubmission.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{

    public class StockTakeSubmissionHeaderMapper : Profile
    {
        public StockTakeSubmissionHeaderMapper()
        {
            CreateMap<StockTakeSubmissionDetail, StockTakeSubmissionDetailReadDto>();


            CreateMap<StockTakeSubmissionHeader, StockTakeSubmissionReadDto>();

            CreateMap<StockTakeSubmissionHeader, StockTakeSubmissionWriteDto>().ReverseMap();

            CreateMap<StockTakeSubmissionUpdateDto, StockTakeSubmissionHeader>()
                .ForMember(x => x.StockTakeSubmissionDetails, opt => opt.Ignore());
        }
    }


}
