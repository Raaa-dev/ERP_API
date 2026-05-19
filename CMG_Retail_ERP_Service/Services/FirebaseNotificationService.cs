using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;

public class FirebaseNotificationService
{
    private readonly IConfiguration _configuration;

    private static bool _isInitialized = false;

    public FirebaseNotificationService(IConfiguration configuration)
    {
        _configuration = configuration;

        if (!_isInitialized)
        {
            //var basePath = AppContext.BaseDirectory;
            //var fullPath = Path.Combine(basePath, _configuration["Firebase:CredentialsPath"]);


            //FirebaseApp.Create(new AppOptions
            //{
            //    Credential = GoogleCredential.FromFile(fullPath)
            //});

            //_isInitialized = true;
        }
    }

    public async Task SendNotificationAsync(string title, string body, string deviceToken)
    {
        var message = new Message()
        {
            Token = deviceToken,
            Notification = new Notification()
            {
                Title = title,
                Body = body
            }
        };

        string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
        Console.WriteLine("Successfully sent message: " + response);
    }
}
