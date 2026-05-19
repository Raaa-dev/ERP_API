using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using CMG_Retail_ERP_Service.Services.Email;
using CMG_Retail_ERP_Service.Services.Jobs;

namespace CMG_Retail_ERP_Service.Services.Email
{
    public class EmailSettings
    {
        public string Host { get; set; } = "";
        public int Port { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string From { get; set; } = "";
    }

    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string bodyHtml, List<EmailAttachment>? attachments = null);
    }


    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendEmailAsync(
            string to,
            string subject,
            string bodyHtml,
            List<EmailAttachment>? attachments = null)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("CMG ERP", _settings.From));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;

            var builder = new BodyBuilder
            {
                HtmlBody = bodyHtml
            };

            if (attachments != null)
            {
                foreach (var att in attachments)
                {
                    builder.Attachments.Add(att.FileName, att.FileBytes, ContentType.Parse(att.ContentType));
                }
            }

            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();

            await client.ConnectAsync(
                _settings.Host,
                _settings.Port,
                MailKit.Security.SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(_settings.Username, _settings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }




    }
}
