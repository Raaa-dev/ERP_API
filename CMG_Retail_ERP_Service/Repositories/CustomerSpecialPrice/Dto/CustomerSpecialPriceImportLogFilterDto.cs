using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    public class CustomerSpecialPriceImportLogFilterDto
    {
        public string? FileName { get; set; }       // FILE NAME search
        public DateOnly? Date { get; set; }         // DATE filter
        public string? PriceType { get; set; }      // PRICE TYPE dropdown
        public string? Status { get; set; }         // optional status filter
    }
}
