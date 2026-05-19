using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Notification.Dto
{
    public class NotificationWriteDto
    {

        public int? ReferenceId { get; set; }

        public string? Title { get; set; }

        public string? Body { get; set; }

        public string? NotificationType { get; set; }

        public string? NotificationSubType { get; set; }

        public string? NotificationApp { get; set; }

        public int? ApprovalLogId { get; set; }

        public int? TruckRegisterId { get; set; }

        public int? UserId { get; set; }

    }
}
