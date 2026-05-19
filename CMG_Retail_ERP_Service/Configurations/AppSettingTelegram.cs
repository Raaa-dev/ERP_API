using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Configurations
{
    public class AppSettingTelegram
    {
         public string BotToken { get; set; }
        public string ChatId { get; set; }
        public string ErrorLogEndpoint { get; set; }
    }
}
