using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Hubs; // Reference to your Hub in the API project
using Microsoft.AspNetCore.SignalR;

namespace CMG_Retail_ERP_Service.Services
{
    public interface ISignalRService
    {
        Task BroadcastUpdateAsync(string channel, string title, string message);
    }

    // This service is registered as Scoped or Singleton in Program.cs
    public class SignalRService : ISignalRService
    {
        // 1. Inject the IHubContext (This is where the magic happens)
        private readonly IHubContext<NotificationsServiceHub> _hubContext;

        public SignalRService(IHubContext<NotificationsServiceHub> hubContext)
        {
            _hubContext = hubContext;
        }

        /// <summary>
        /// Broadcasts a real-time notification to all connected SignalR clients.
        /// </summary>
        public async Task BroadcastUpdateAsync(string channel,string title, string message)
        {
            // The method name "ReceiveNotification" MUST match the Vue client's 'on' handler.
            await _hubContext.Clients.All.SendAsync(channel+ "_notify", title, message);

        }
    }
}
