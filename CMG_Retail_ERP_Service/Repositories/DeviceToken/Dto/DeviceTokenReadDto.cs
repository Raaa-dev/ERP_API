using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.DeviceToken.Dto
{
    public class DeviceTokenReadDto
    {
        public int Id { get; set; }

        public string? FcmToken { get; set; }

        public bool? IsActive { get; set; }

        public string? DeviceId { get; set; }


        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

    }
}
