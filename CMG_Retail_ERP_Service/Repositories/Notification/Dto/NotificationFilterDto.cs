using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Notification.Dto
{


    public class NotificationFilterDto
    {
        public string? Type { get; set; }

        public string? SubType { get; set; }

        [Required(ErrorMessage = "User ID is required.")]
        public int? UserId { get; set; }

        public int? ActorUserId { get; set; }

        public bool? IsRead { get; set; }

        public bool? IsCleared { get; set; }

    }

}
