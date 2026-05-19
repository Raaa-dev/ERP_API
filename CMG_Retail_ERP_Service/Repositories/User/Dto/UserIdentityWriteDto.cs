using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.User.Dto
{
    public class UserIdentityWriteDto
    {

        //[Required(ErrorMessage = "EmployeeId is required.")]
        public string EmployeeId { get; set; } = null!;

        public int? RoleId { get; set; }

    }
}
