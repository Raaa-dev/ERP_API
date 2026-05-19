using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;

namespace CMG_Retail_ERP_Service.Repositories.WorkflowStep.Dto
{
    public class WorkflowStepRoleReadDto
    {
        public int Id { get; set; }

        public int WorkflowStepId { get; set; }

        public int RoleId { get; set; }

        public bool IsActive { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? CreatedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        public RoleReadDto Role { get; set; } = null!;
    }
}
