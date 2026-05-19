using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Authentication.Dto
{
    public class ResetPasswordDto
    {
        public int UserId { get; set; } 

       
        public string NewPassword { get; set; } = null!;

    }
}
