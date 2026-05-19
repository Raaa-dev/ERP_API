using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.WorkflowStep.Dto
{
    public class WorkflowStepRoleWriteDto
    {

        [Required(ErrorMessage = "Role ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Role ID must be positive.")]
        public int RoleId { get; set; }

        public bool? IsActive { get; set; } = true;


    }
}
