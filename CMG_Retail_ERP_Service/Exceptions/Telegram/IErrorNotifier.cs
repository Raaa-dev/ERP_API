using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Exceptions.Telegram
{
    public interface IErrorNotifier
    {
        Task NotifyAsync(ErrorInfo info);
    }

}
