using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.WorkflowStatusHistory.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class WorkflowStatusHistoryMapper : Profile
    {
        public WorkflowStatusHistoryMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<Models.WorkflowStatusHistory, WorkflowStatusHistoryReadDto>().ReverseMap();


        }
    }
}
