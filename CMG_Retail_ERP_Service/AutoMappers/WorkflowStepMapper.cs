using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.WorkflowStep.Dto;

namespace CMG_Retail_ERP_Service.AutoMappers
{
    public class WorkflowStepMapper : Profile
    {
        public WorkflowStepMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<WorkflowStep, WorkflowStepReadDto>().ReverseMap();
            CreateMap<WorkflowStep, WorkflowStepWriteDto>().ReverseMap();
            CreateMap<WorkflowStepUpdateDto, WorkflowStep>()
                .ForMember(
                    dest => dest.WorkflowStepRoles,
                    opt => opt.Ignore()
                );


        }
    }
}
