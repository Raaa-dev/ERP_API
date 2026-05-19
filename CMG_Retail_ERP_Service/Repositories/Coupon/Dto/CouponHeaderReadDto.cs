using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.CostChange.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;
using CMG_Retail_ERP_Service.Repositories.Voucher.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Coupon.Dto
{
    public class CouponHeaderReadDto
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }

        public string CouponId { get; set; } = null!;

        public string CouponName { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        /// <summary>
        /// DISCOUNT_AMOUNT, DISCOUNT_PERCENTAGE
        /// </summary>
        public string CouponMethod { get; set; } = null!;

        public decimal CouponValue { get; set; }

        public bool IsActive { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? CreatedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public int? UpdatedByUserId { get; set; }

        /// <summary>
        /// Auto-populated from the JWT sub claim during API transaction.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        public CostChangeCompanyReadDto Company { get; set; } = null!;

        public UserReadDto? CreatedByUser { get; set; }

        public UserReadDto? UpdatedByUser { get; set; }

        public List<CouponDetailReadDto>? CouponDetails { get; set; }

        public List<CouponStoreMapReadDto>? CouponStoreMaps { get; set; }

    }
}
