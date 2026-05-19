using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using TL;
using WTelegram;

namespace CMG_Retail_ERP_Service.Services.UserTelegram
{
    public class UserTelegramService : IDisposable
    {
        private readonly IConfiguration _config;
        private readonly Client _client;

        public UserTelegramService(IConfiguration config)
        {
            _config = config;

            var environment = _config["AppSettings:Environment"];

            if (string.Equals(environment, "UAT", StringComparison.OrdinalIgnoreCase))
            {
                var sessionDir = "/var/telegram";

                if (!Directory.Exists(sessionDir))
                    Directory.CreateDirectory(sessionDir);

                Directory.SetCurrentDirectory(sessionDir);

                Console.WriteLine("Telegram session running in UAT mode → /var/telegram");
            }
            else
            {
                Console.WriteLine("Telegram session running in DEV mode → default folder");
            }

            _client = new Client(Config);
        }

        private string Config(string what)
        {
            return what switch
            {
                "api_id" => _config["UserTelegram:ApiId"],
                "api_hash" => _config["UserTelegram:ApiHash"],
                "phone_number" => _config["UserTelegram:PhoneNumber"],
                _ => null
            };
        }

        // --------------------------------------------------
        // LOGIN (called by HostedService)
        // --------------------------------------------------
        public async Task LoginAsync()
        {
            await _client.LoginUserIfNeeded();
            Console.WriteLine("Telegram login successful.");
        }

        // --------------------------------------------------
        // Resolve Telegram user by phone
        // --------------------------------------------------
        private async Task<User> ResolveUserByPhone(string phoneNumber)
        {
            var imported = await _client.Contacts_ImportContacts(new[]
            {
                new InputPhoneContact
                {
                    phone = phoneNumber,
                    first_name = "User",
                    last_name = ""
                }
            });

            if (imported.imported.Length == 0)
                throw new Exception("User not found or blocked by privacy.");

            long userId = imported.imported[0].user_id;

            if (!imported.users.TryGetValue(userId, out User user))
                throw new Exception("User lookup failed.");

            return user;
        }

        // --------------------------------------------------
        // Send TEXT message
        // --------------------------------------------------
        public async Task SendMessageAsync(string phoneNumber, string message)
        {
            var user = await ResolveUserByPhone(phoneNumber);
            await _client.SendMessageAsync(user, message ?? "");
        }

        // --------------------------------------------------
        // Send PDF document
        // --------------------------------------------------
        public async Task SendPdfAsync(string phoneNumber, string pdfPath, string caption = null)
        {
            if (!File.Exists(pdfPath))
                throw new FileNotFoundException("PDF file not found", pdfPath);

            var user = await ResolveUserByPhone(phoneNumber);
            string fileName = Path.GetFileName(pdfPath);

            InputFile inputFile;

            using (var fs = File.OpenRead(pdfPath))
            {
                inputFile = (InputFile)await _client.UploadFileAsync(fs, fileName);
            }

            await _client.SendMediaAsync(user, caption ?? "", inputFile);
        }

        public void Dispose()
        {
            _client?.Dispose();
        }
    }
}
