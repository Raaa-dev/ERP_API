using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Services.Workers
{
    public class WorkerSettings
    {
        public int UserDeviceLogDelaySeconds { get; set; }
        public int AuditLogDelaySeconds { get; set; }

        public int EmailLogDelaySeconds { get; set; }

        public int UserTelegramDelaySeconds { get; set; }

        public int CostChangeDelaySeconds { get; set; }


    }
}
