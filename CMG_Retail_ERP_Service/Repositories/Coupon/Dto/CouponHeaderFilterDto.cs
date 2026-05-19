using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Coupon.Dto
{
    public class CouponHeaderFilterDto
    {
        public int? CompanyId { get; set; }

        public string? CouponId { get; set; } = null!;

        public string? CouponName { get; set; } = null!;

        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        /// <summary>
        /// &apos;Active&apos; or &apos;Inactive&apos;.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// DISCOUNT_AMOUNT, DISCOUNT_PERCENTAGE
        /// </summary>
        public string? CouponMethod { get; set; } = null!;

        public decimal? CouponValue { get; set; }

        public int? CreatedByUserId { get; set; }
    }
}
