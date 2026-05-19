using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Coupon.Dto
{
    
    public class UploadCouponDto
    {
        public string? CouponNumber { get; set; }


    }

    public class ImportCouponErrorRow
    {
        public int RowNumber { get; set; }
        public string CouponNumber { get; set; }
        public string ErrorMessage { get; set; }
    }

}
