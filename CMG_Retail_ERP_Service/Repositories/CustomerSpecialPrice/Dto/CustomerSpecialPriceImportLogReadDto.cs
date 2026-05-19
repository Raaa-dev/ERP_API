using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    // Main list view (maps to the table UI)
    public class CustomerSpecialPriceImportLogReadDto
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public DateOnly Date { get; set; }          // imported_at date part
        public string Time { get; set; }            // imported_at time part e.g. "14:30"
        public string PriceType { get; set; }       // "Wholesale", "Retail"
        public string Status { get; set; }          // "SUCCESS", "PARTIAL_SUCCESS", "FAILED"
        public int SuccessCount { get; set; }       // SUCCESS LIST column
        public int FailedCount { get; set; }        // ERROR LIST column
        public int TotalRows { get; set; }
        public string UploadBy { get; set; }        // username of importer
    }

    // Detail view (when user clicks on a row to see each item result)
    public class CustomerSpecialPriceImportLogDetailReadDto
    {
        public int Id { get; set; }
        public int RowNumber { get; set; }
        public string? ItemCode { get; set; }
        public decimal? NewPrice { get; set; }
        public string Status { get; set; }          // "SUCCESS", "FAILED", "SKIPPED"
        public string? ErrorMessage { get; set; }
        public int? CustomerSpecialPriceDetailId { get; set; }
    }

    // Full detail (import log + all its rows)
    public class CustomerSpecialPriceImportLogFullReadDto
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public DateOnly Date { get; set; }
        public string Time { get; set; }
        public string PriceType { get; set; }
        public string Status { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public int TotalRows { get; set; }
        public string UploadBy { get; set; }
        public List<CustomerSpecialPriceImportLogDetailReadDto> SuccessList { get; set; }
        public List<CustomerSpecialPriceImportLogDetailReadDto> FailedList { get; set; }
    }
}
