using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CouponHeader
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

    /// <summary>
    /// ISSUED, USED, &apos;EXPIRED&apos;
    /// </summary>
    public string Status { get; set; } = null!;

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual ICollection<CouponDetail> CouponDetails { get; set; } = new List<CouponDetail>();

    public virtual ICollection<CouponStoreMap> CouponStoreMaps { get; set; } = new List<CouponStoreMap>();

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual UserMaster? UpdatedByUser { get; set; }
}
