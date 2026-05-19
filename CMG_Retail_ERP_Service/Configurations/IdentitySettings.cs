using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Configurations
{
    public class IdentitySettings
    {
        public string? ClientId { get; set; }
        public string? ClientSecret { get; set; }
        public string? Tenant { get; set; }
        public Urls? Urls { get; set; }
    }

    public class Urls
    {
        public string EmailLogin { get; set; }
        public string UserIdLogin { get; set; }
    }


}
