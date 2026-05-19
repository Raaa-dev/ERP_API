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
    public class StockTakeSubmissionDetailMapper : Profile
    {
        public StockTakeSubmissionDetailMapper()
        {
            AllowNullDestinationValues = null;


            CreateMap<Models.StockTakeSubmissionDetail, StockTakeSubmissionDetailReadDto>().ReverseMap();

            CreateMap<Models.StockTakeSubmissionDetail, StockTakeSubmissionDetailWriteDto>().ReverseMap();

        }
    }
}
