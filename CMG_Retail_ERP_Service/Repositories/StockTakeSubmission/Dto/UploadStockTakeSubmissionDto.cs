using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.StockTakeSubmission.Dto
{
    public class UploadStockTakeSubmissionDto
    {
        public string? ItemCode { get; set; }
        public decimal? ActualQty { get; set; }
        public int? ItemId { get; set; }

    }

    public class ImportErrorRow
    {
        public int RowNumber { get; set; }
        public string ItemCode { get; set; }
        public decimal Qty { get; set; }
        public string ErrorMessage { get; set; }
    }


}
