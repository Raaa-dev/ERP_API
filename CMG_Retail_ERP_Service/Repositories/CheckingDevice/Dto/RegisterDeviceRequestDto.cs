using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.CheckingDevice.Dto
{
    public class RegisterDeviceRequestDto
    {
        [Required]
        public string FcmToken { get; set; }

        [Required]
        public string EmployeeId { get; set; }

        [Required]
        public string DeviceId { get; set; }
    }
}