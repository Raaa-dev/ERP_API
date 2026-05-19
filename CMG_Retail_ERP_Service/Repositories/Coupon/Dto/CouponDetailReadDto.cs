using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Coupon.Dto
{
    public class CouponDetailReadDto
    {
        public int Id { get; set; }

        public int CouponId { get; set; }

        public string CouponNumber { get; set; } = null!;

        /// <summary>
        /// ISSUED, USED, &apos;EXPIRED&apos;     
        /// •	Issued: Coupon is ready to use
        /// •	Used: Coupon has been used
        /// </summary>
        public string UsageStatus { get; set; } = null!;

        public DateTime? UsedDate { get; set; }

        public string? TransactionId { get; set; }
    }
}
