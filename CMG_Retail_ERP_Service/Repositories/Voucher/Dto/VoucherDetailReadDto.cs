using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Models;

namespace CMG_Retail_ERP_Service.Repositories.Voucher.Dto
{
    public class VoucherDetailReadDto
    {
        public int Id { get; set; }

        public int VoucherId { get; set; }

        /// <summary>
        /// UNIQUE. The unique code used by the customer.
        /// </summary>
        public string VoucherNumber { get; set; } = null!;

        /// <summary>
        /// &apos;ISSUED&apos;, &apos;USED&apos;, &apos;EXPIRED&apos;.
        /// </summary>
        public string? UsageStatus { get; set; }

        public string? TransactionId { get; set; }

        public DateTime? DateUsed { get; set; }


    }
}
