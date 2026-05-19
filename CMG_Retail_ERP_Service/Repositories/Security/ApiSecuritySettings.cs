using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Security
{
    public class ApiSecuritySettings
    {
        public bool EnableRateLimiting { get; set; }
        public int RequestsPerMinute { get; set; }

        public bool EnableLoginProtection { get; set; }
        public int LoginMaxAttempts { get; set; }
        public int LoginBlockMinutes { get; set; }

        public bool EnableUserAgentValidation { get; set; }
        public List<string> RequiredUserAgents { get; set; }

        public List<string> IpAllowList { get; set; }
        public List<string> IpBlockList { get; set; }

        public int MaxRequestBodySizeKB { get; set; }
        public bool EnableDdosGuard { get; set; }
    }

}
