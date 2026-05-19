using System.Net.Http;
using System.Text;
using System.Text.Json;
using CMG_Retail_ERP_Service.Exceptions.Telegram;
using Microsoft.Extensions.Configuration;

public class TelegramErrorNotifier : IErrorNotifier
{
    private readonly HttpClient _http;
    private readonly string _token;
    private readonly string _chatId;

    public TelegramErrorNotifier(HttpClient http, IConfiguration config)
    {
        _http = http;
        _token = config["Telegram:BotToken"] ?? throw new Exception("Missing BotToken");
        _chatId = config["Telegram:ChatId"] ?? throw new Exception("Missing ChatId");
    }

    public async Task NotifyAsync(ErrorInfo info)
    {
        var message = $"🚨 *Error Alert*\n" +
                      $"*Message*: {info.Message}\n" +
                      $"*Path*: {info.Path}\n" +
                      $"*Method*: {info.Method}\n" +
                      $"*TraceId*: {info.CorrelationId}\n" +
                      $"*Time*: {info.Timestamp:O}";

        var url = $"https://api.telegram.org/bot{_token}/sendMessage";

        var payload = new
        {
            chat_id = _chatId,
            text = message,
            parse_mode = "Markdown"
        };

        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        await _http.PostAsync(url, content);
    }
}
