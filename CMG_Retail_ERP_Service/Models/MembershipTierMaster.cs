using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MembershipTierMaster
{
    public int Id { get; set; }

    public string TierCode { get; set; } = null!;

    /// <summary>
    /// Input membership tier name (e.g., &apos;Silver&apos;, &apos;Gold&apos;, &apos;Platinum&apos;).
    /// </summary>
    public string TierName { get; set; } = null!;

    /// <summary>
    /// e.g., &apos;Total Sales&apos;.
    /// </summary>
    public string? CriteriaType { get; set; }

    /// <summary>
    /// Input membership tier criteria (e.g., $&gt;=500$ total sales).
    /// </summary>
    public decimal? CriteriaValue { get; set; }

    public string? BenefitDescription { get; set; }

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

    public virtual ICollection<MembershipAccount> MembershipAccounts { get; set; } = new List<MembershipAccount>();

    public virtual ICollection<MembershipDiscountItem> MembershipDiscountItems { get; set; } = new List<MembershipDiscountItem>();
}
