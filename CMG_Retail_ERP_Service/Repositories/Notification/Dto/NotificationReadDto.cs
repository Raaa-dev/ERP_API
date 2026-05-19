using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Notification.Dto
{
    public class NotificationReadDto
    {
        public int Id { get; set; }

        public int? ReferenceId { get; set; }

        public string? Title { get; set; }

        public string? Body { get; set; }

        public bool? IsRead { get; set; }

        public string? NotificationType { get; set; }

        public string? NotificationSubType { get; set; }

        public string? NotificationApp { get; set; }

        public bool IsCleared { get; set; }

        public DateTime? ReadOn { get; set; }

        public DateTime? ClearOn { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public UserReadDto? User { get; set; }

        public UserReadDto? ActorUser { get; set; }

        public string? DeepLink { get; set; }


    }
}
