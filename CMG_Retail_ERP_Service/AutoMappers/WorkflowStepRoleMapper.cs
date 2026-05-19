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
    public class WorkflowStepRoleMapper : Profile
    {
        public WorkflowStepRoleMapper()
        {
            AllowNullDestinationValues = null;

            CreateMap<WorkflowStepRole, WorkflowStepRoleReadDto>().ReverseMap();
            CreateMap<WorkflowStepRole, WorkflowStepRoleWriteDto>().ReverseMap();
        }
    }
}
