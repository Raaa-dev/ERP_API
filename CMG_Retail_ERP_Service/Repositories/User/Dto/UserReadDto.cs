using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using CMG_Retail_ERP_Service.Repositories.WorkflowStep.Dto;

namespace CMG_Retail_ERP_Service.Repositories.User.Dto
{
    public class UserReadDto
    {
        public int Id { get; set; }

        //public UserTypeReadDto? UserType { get; set; }

        public string? Username { get; set; }

        public string? EmployeeId { get; set; }

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Position { get; set; }


        public bool? IsActive { get; set; }

        public string? UserType { get; set; }


        public int? SignatureFileId { get; set; }

        public string? SignatureUrl { get; set; } 
        public List<RoleReadDto>? Roles { get; set; }

        public List<PermissionReadDto>? UserPermissionList { get; set; }

        public List<WorkflowStepReadDto>? WorkflowStepList { get; set; }

    }
}
