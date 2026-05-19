using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CMG_Retail_ERP_Service.Helpers
{

    public static class NotificationHelper
    {
        public static async Task AddAsync(
            DbContext context,
            IHttpContextAccessor httpContextAccessor,
            string notificationType,
            string notificationSubType,
            int referenceId,
            string title,
            string body,
            int userId)
        {
           

            var notification = new Notification
            {
               ReferenceId = referenceId,
               Title = title,
               Body = body,
               NotificationType = notificationType,
               NotificationSubType = notificationSubType,
               UserId = userId
            };

            await context.Set<Notification>().AddAsync(notification);
        }
    }
}
