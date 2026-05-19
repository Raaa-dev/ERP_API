using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;

namespace CMG_Retail_ERP_Service.Repositories.WorkflowStep.Dto
{
    public class WorkflowStepReadDto
    {
        public int Id { get; set; }

        /// <summary>
        /// PURCHASE_REQUEST, PURCHASE_ORDER, COST_CHANGE
        /// </summary>
        public string ModuleCode { get; set; } = null!;

        public int StepOrder { get; set; }

        public bool? IsFinal { get; set; }

        public List<WorkflowStepRoleReadDto>? WorkflowStepRoles { get; set; }


        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? CreatedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public DateTime? CreatedAt { get; set; }
    }
}
