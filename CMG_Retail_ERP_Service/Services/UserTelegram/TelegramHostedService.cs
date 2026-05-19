using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using TL;

namespace CMG_Retail_ERP_Service.Services.UserTelegram
{
    public class TelegramHostedService : BackgroundService
    {
        private readonly UserTelegramService _telegram;

        public TelegramHostedService(UserTelegramService telegram)
        {
            _telegram = telegram;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                await _telegram.LoginAsync();
            }
            catch (RpcException ex) when (ex.Message.Contains("FLOOD_WAIT"))
            {
                Console.WriteLine("Telegram FLOOD_WAIT detected. Waiting before retry...");

                var seconds = ExtractWaitSeconds(ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(seconds), stoppingToken);

                await _telegram.LoginAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Telegram login failed: {ex.Message}");
                // DO NOT crash app
            }
        }

        private int ExtractWaitSeconds(string message)
        {
            var parts = message.Split('_');
            if (parts.Length > 2 && int.TryParse(parts[2], out int seconds))
                return seconds;

            return 60;
        }
    }
}
