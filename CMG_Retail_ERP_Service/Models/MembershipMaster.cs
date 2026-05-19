using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MembershipMaster
{
    public int Id { get; set; }

    public string MembershipCode { get; set; } = null!;

    public string MembershipName { get; set; } = null!;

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

    public bool IsUsed { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<MembershipAccount> MembershipAccounts { get; set; } = new List<MembershipAccount>();

    public virtual ICollection<MembershipTier> MembershipTiers { get; set; } = new List<MembershipTier>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
