using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.CustomerSpecialPrice.Dto
{
    public class CustomerSpecialPriceImportLogWriteDto
    {
        public string FileName { get; set; }
        public string PriceType { get; set; }       // "Wholesale", "Retail"
        public int ImportedByUserId { get; set; }
    }
}
