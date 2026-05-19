using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Permission.Dto;
using System.Text.Json.Serialization;
using CMG_Retail_ERP_Service.Repositories.WorkflowStep.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Authentication.Dto
{
    public class AuthResponseDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? Email { get; set; }
        public string? DisplayName { get; set; }
        public string? PhoneNumber { get; set; }

        public string? Position { get; set; }

        public bool Success { get; set; }
        public string? Token { get; set; }
        public string? Message { get; set; }

        public bool? IsActive { get; set; }

        public int? DefaultCompanyId { get; set; }

        public List<PermissionReadDto>? UserPermissionList { get; set; }

        public List<WorkflowStepReadDto>? WorkflowStepList { get; set; }

        public List<string> UserRoleNames { get; set; }

        // 💡 NEW PROPERTY: Add a status code field
        [JsonIgnore] // Exclude from JSON response body
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK; // Default to 200



    }

}
