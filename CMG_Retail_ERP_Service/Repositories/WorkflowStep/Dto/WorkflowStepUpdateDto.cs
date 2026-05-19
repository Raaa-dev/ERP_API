using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.WorkflowStep.Dto
{
    public class WorkflowStepUpdateDto
    {
        //[RegularExpression(
        //    "^(PURCHASE_REQUEST|PURCHASE_ORDER)$",
        //    ErrorMessage = "Module Code must be one of: PURCHASE_REQUEST, PURCHASE_ORDER."
        //)]
        //[Required(ErrorMessage = "Module Code is required.")]
        //public string ModuleCode { get; set; } = null!;

        [Range(1, 10, ErrorMessage = "Step Order must be between 1 and 10.")]
        public int StepOrder { get; set; }


        public bool? IsFinal { get; set; }

        [Required(ErrorMessage = "Workflow Step Roles is required.")]
        public List<WorkflowStepRoleWriteDto>? WorkflowStepRoles { get; set; }
    }
}
