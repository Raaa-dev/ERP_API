using CMG_Retail_ERP_Service.Configurations;
using CMG_Retail_ERP_Service.Repositories.FileLocation.Dto;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

public interface ITelegramService
{
    Task SendMessageAsync(string message);
}

public class TelegramService : ITelegramService
{
    private readonly HttpClient _httpClient;
    private readonly AppSettingTelegram _appSettings;

    public TelegramService(HttpClient httpClient, IOptions<AppSettingTelegram> options)
    {
        _httpClient = httpClient;
        _appSettings = options.Value;
    }

    public async Task SendMessageAsync(string message)
    {
        if (string.IsNullOrEmpty(_appSettings.BotToken) || string.IsNullOrEmpty(_appSettings.ChatId))
            return;

        var url = $"https://api.telegram.org/bot{_appSettings.BotToken}/sendMessage";
        var payload = new
        {
            chat_id = _appSettings.ChatId,
            text = message
        };

        await _httpClient.PostAsJsonAsync(url, payload);
    }

}
