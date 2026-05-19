using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MembershipAccount
{
    public int Id { get; set; }

    /// <summary>
    /// UNIQUE. Input membership account ID.
    /// </summary>
    public string MembershipAccountId { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int CurrentTierId { get; set; }

    public DateOnly? Birthday { get; set; }

    public string? Email { get; set; }

    public string? Size { get; set; }

    public int CreatedStoreId { get; set; }

    public string? Comments { get; set; }

    /// <summary>
    /// SELECT MEMBERSHIP CODE
    /// </summary>
    public int MembershipId { get; set; }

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

    public virtual StoreMaster CreatedStore { get; set; } = null!;

    public virtual MembershipTier CurrentTier { get; set; } = null!;

    public virtual MembershipMaster Membership { get; set; } = null!;
}
