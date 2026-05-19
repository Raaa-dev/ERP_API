using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Voucher.Dto
{
    public class UploadVoucherDto
    {
        public string? VoucherNumber { get; set; }
       

    }

    public class ImportVoucherErrorRow
    {
        public int RowNumber { get; set; }
        public string VoucherNumber { get; set; }
        public string ErrorMessage { get; set; }
    }
}
