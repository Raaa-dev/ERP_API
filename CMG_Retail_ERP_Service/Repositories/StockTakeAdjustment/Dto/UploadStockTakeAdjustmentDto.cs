using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StockTakeAdjustment.Dto
{
    public class UploadStockTakeAdjustmentDto
    {
        public string? ItemCode { get; set; }
        public decimal? ActualQty { get; set; }
        public int? ItemId { get; set; }

    }

   

}
