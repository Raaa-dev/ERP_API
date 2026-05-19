using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Coupon.Dto
{
    public class CouponHeaderUpdateDto
    {
        [Required(ErrorMessage = "Coupon Name is required.")]
        [RegularExpression(@"^[^\s]$|^[^\s].*[^\s]$", ErrorMessage = "Coupon Name cannot start or end with a space.")]
        [MaxLength(200, ErrorMessage = "Coupon Name cannot exceed 200 characters.")]
        public string CouponName { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        /// <summary>
        /// DISCOUNT_AMOUNT, DISCOUNT_PERCENTAGE
        /// </summary>
        [RegularExpression(
           "^(DISCOUNT_AMOUNT|DISCOUNT_PERCENTAGE)$",
           ErrorMessage = "Coupon Method must be one of: DISCOUNT_AMOUNT, DISCOUNT_PERCENTAGE."
        )]
        [Required(ErrorMessage = "Coupon Method is required.")]
        public string CouponMethod { get; set; } = null!;

        [Required(ErrorMessage = "Coupon Value is required.")]
        public decimal CouponValue { get; set; }

        public bool? IsActive { get; set; }

        [Required(ErrorMessage = "Store Code is required.")]
        public List<CouponStoreMapWriteDto>? CouponStoreMaps { get; set; }
    }
}
