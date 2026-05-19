using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;

namespace CMG_Retail_ERP_Service.Services.Jobs
{
    public class SyncCostChangeJob
    {
        public ItemSupplierMap Job { get; set; } = null!;
        public int Attempts { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
