using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Hubs
{
    public class NotificationsServiceHub : Hub
    {
        // This method can be called by the Vue client using: 
        // invoke('SendMessage', 'VueUser', 'Hello Hub!');
        public async Task SendMessage(string user, string message)
        {
            // Echo the message back to the caller only
            await Clients.Caller.SendAsync("ReceiveNotification", "Hub Echo", $"You said: {message}");

            // Or send it to all others
            await Clients.Others.SendAsync("ReceiveNotification", user, message);
        }

        // Optional: override the connection event handlers
        public override Task OnConnectedAsync()
        {
            Console.WriteLine($"Client connected: {Context.ConnectionId}");
            return base.OnConnectedAsync();
        }
    }
}