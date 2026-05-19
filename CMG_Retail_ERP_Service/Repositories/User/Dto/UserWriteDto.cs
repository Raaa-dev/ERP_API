using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.User.Dto
{
    public class UserWriteDto
    {

        public string EmployeeId { get; set; } = null!;


        public string? Password { get; set; }

        public string? Username { get; set; }

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Position { get; set; }

        public int? RoleId { get; set; }


       

    }
}
