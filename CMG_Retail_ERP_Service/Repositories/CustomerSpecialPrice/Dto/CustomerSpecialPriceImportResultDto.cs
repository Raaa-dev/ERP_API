using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    public class CustomerSpecialPriceImportResultDto
    {
        public int ImportLogId { get; set; }
        public string FileName { get; set; }
        public string PriceType { get; set; }
        public int TotalRows { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public string Status { get; set; }
        public List<ImportSuccessItemDto> SuccessList { get; set; } = new();
        public List<ImportFailedItemDto> FailedList { get; set; } = new();
    }

    public class ImportSuccessItemDto
    {
        public int RowNumber { get; set; }
        public string ItemCode { get; set; }
        public decimal NewPrice { get; set; }
    }

    public class ImportFailedItemDto
    {
        public int RowNumber { get; set; }
        public string? ItemCode { get; set; }
        public decimal? NewPrice { get; set; }
        public string ErrorMessage { get; set; }
    }
}
