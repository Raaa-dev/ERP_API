using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.ItemDepartment.Dto
{
    public class ItemDepartmentWriteDto
    {
        [Required(ErrorMessage = "Division ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Division ID must be positive.")]
        public int ItemDivisionId { get; set; }

        [Required(ErrorMessage = "Department Code is required.")]
        [RegularExpression(@"^\S{2}$", ErrorMessage = "Code must be exactly 2 non-space characters.")]

        public string DepartmentCode { get; set; } = null!;

        [Required(ErrorMessage = "Department Description is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Description cannot start or end with a space.")]
        public string DepartmentDescription { get; set; } = null!;

        public bool? IsActive { get; set; } = true;
    }
}
