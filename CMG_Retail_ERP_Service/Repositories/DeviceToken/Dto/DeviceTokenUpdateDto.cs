using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto
{
    public class DeviceTokenUpdateDto
    {
        public string FcmToken { get; set; } = null!;

        public bool? IsActive { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string Token { get; set; } = null!;
    }
}
