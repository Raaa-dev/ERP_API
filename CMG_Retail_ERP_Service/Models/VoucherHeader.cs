using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class VoucherHeader
{
    public int Id { get; set; }

    public string VoucherName { get; set; } = null!;

    /// <summary>
    /// Voucher discount value. dollar only no percentage allow
    /// </summary>
    public decimal VoucherValue { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    /// <summary>
    /// &apos;Active&apos; or &apos;Inactive&apos;.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Auto generate
    /// </summary>
    public string VoucherId { get; set; } = null!;

    public int CompanyId { get; set; }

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

    /// <summary>
    /// &apos;ISSUED&apos;, &apos;USED&apos;, &apos;EXPIRED&apos;.
    /// </summary>
    public string Status { get; set; } = null!;

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual UserMaster? UpdatedByUser { get; set; }

    public virtual ICollection<VoucherDetail> VoucherDetails { get; set; } = new List<VoucherDetail>();

    public virtual ICollection<VoucherStoreMap> VoucherStoreMaps { get; set; } = new List<VoucherStoreMap>();
}
