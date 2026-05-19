using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Services.Jobs
{

    public class RedisEmailJob
    {
        public string To { get; set; } = "";
        public string Subject { get; set; } = "";
        public string BodyHtml { get; set; } = "";
        public List<EmailAttachment> Attachments { get; set; } = new();
        public int RetryCount { get; set; } = 0;
    }

    public class EmailAttachment
    {
        public string FileName { get; set; } = "";
        public byte[] FileBytes { get; set; } = Array.Empty<byte>();
        public string ContentType { get; set; } = "application/pdf"; // default
    }


}
