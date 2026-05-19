using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Configurations
{
    public class ErrorLogDto
    {
        public string Source { get; set; }

        //public string Path { get; set; }

        public string Message { get; set; }
        public string StackTrace { get; set; }
        public string Method { get; set; }
        public string CorrelationId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

}
