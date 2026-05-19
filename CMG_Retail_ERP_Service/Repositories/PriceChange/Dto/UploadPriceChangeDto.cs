using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.PriceChange.Dto
{
    public class UploadPriceChangeDto
    {
        public string? ItemCode { get; set; }
        public decimal? NewPrice { get; set; }
        public decimal? NewWholeSalePrice { get; set; }
        public decimal? NewDeliveryMartPrice { get; set; }
    }

    public class ImportPriceChangeErrorRow
    {
        public int? RowNumber { get; set; }
        public string? ItemCode { get; set; }
        public decimal? NewPrice { get; set; }
        public decimal? NewWholeSalePrice { get; set; }
        public decimal? NewDeliveryMartPrice { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
