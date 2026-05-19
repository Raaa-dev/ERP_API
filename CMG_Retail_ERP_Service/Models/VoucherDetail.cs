using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class VoucherDetail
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
    public string UsageStatus { get; set; } = null!;

    public string? TransactionId { get; set; }

    public DateTime? DateUsed { get; set; }

    public virtual VoucherHeader Voucher { get; set; } = null!;
}
