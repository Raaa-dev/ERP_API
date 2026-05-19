using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Authentication.Dto
{
    public class LoginIdentityDto
    {
        public string EmployeeId { get; set; } = null!;
        public string Password { get; set; } = null!;

    }
}
