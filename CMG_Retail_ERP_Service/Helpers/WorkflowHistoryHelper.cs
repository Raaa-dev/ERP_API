using System;
using System.Security.Claims;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CMG_Retail_ERP_Service.Helpers
{
    public static class WorkflowHistoryHelper
    {
        public static async Task AddAsync(
            DbContext context,
            IHttpContextAccessor httpContextAccessor,
            string entityType,
            int entityId,
            string status,
            string action,
            string? remark = null)
        {
            int? userId = null;

            var httpContext = httpContextAccessor.HttpContext;

            if (httpContext?.User?.Identity?.IsAuthenticated == true)
            {
                var userIdClaim =
                    httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                    ?? httpContext.User.FindFirst("sub");

                if (userIdClaim != null &&
                    int.TryParse(userIdClaim.Value, out var parsed))
                {
                    userId = parsed;
                }
            }

            var history = new WorkflowStatusHistory
            {
                EntityType = entityType,
                EntityId = entityId,
                Status = status,
                Action = action,
                Remark = remark
            };

            await context.Set<WorkflowStatusHistory>().AddAsync(history);


        }
    }
}
