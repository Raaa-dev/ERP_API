using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MembershipTierItemMap
{
    public int Id { get; set; }

    /// <summary>
    /// Allow user to exclude item that they don’t prefer to apply Tier Special Offer
    /// </summary>
    public int ItemId { get; set; }

    public int MembershipTierId { get; set; }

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

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual MembershipTier MembershipTier { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
