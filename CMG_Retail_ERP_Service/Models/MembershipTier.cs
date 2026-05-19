using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MembershipTier
{
    public int Id { get; set; }

    public int MembershipId { get; set; }

    /// <summary>
    /// Allow user to create membership tier, default membership tier is available for membership
    /// </summary>
    public string TierDescription { get; set; } = null!;

    /// <summary>
    /// Allow user to input threshold amount required to reach the membership tier
    /// </summary>
    public decimal ThresholdAmount { get; set; }

    /// <summary>
    /// Allow user to input discount percentage for all item
    /// </summary>
    public decimal TierDiscountPercentage { get; set; }

    /// <summary>
    /// Allow user to click to enable additional discount for member over the current active temporary price change
    /// </summary>
    public bool IsAllowAdditionalDiscount { get; set; }

    public bool IsUsed { get; set; }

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

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual MembershipMaster Membership { get; set; } = null!;

    public virtual ICollection<MembershipAccount> MembershipAccounts { get; set; } = new List<MembershipAccount>();

    public virtual ICollection<MembershipTierItemMap> MembershipTierItemMaps { get; set; } = new List<MembershipTierItemMap>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
