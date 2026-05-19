using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMG_Retail_ERP_Service.Repositories.Voucher.Dto
{
    public class VoucherHeaderFilterDto
    {
        public string? VoucherName { get; set; } = null!;

        /// <summary>
        /// Voucher discount value. dollar only no percentage allow
        /// </summary>
        public decimal? VoucherValue { get; set; }

        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        /// <summary>
        /// &apos;Active&apos; or &apos;Inactive&apos;.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Auto generate
        /// </summary>
        public string? VoucherId { get; set; } = null!;

        public int? CompanyId { get; set; }

        public int? CreatedByUserId { get; set; }

    }
}
