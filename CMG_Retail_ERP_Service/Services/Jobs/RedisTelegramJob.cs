using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Services.Jobs
{
    public class RedisTelegramJob
    {
        public string PhoneNumber { get; set; } = "";
        public string Message { get; set; } = "";
        public string PdfPath { get; set; } = ""; // optional
        public string Caption { get; set; } = ""; // optional
        public int RetryCount { get; set; } = 0;
    }
}
