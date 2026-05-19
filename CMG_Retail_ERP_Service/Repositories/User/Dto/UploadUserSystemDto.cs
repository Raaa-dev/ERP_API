using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.User.Dto
{
    public class UploadUserSystemDto
    {
        public string EmployeeId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string RoleName { get; set; } // We use Name, not ID
        public string PhoneNumber { get; set; }
        public string Position { get; set; }
    }

 
}
