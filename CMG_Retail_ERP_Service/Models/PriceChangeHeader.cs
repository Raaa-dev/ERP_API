using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PriceChangeHeader
{
    public int Id { get; set; }

    public string PriceChangeName { get; set; } = null!;

    public int CompanyId { get; set; }

    /// <summary>
    /// &apos;PERMANENT&apos; or &apos;TEMPORARY&apos;.
    /// 
    /// •	Permanent: Effective date start from start date
    /// •	Temporary: Effective date start from start date and end on end date
    /// </summary>
    public string TransactionType { get; set; } = null!;

    /// <summary>
    /// &apos;PERCENTAGE&apos;, &apos;AMOUNT&apos;
    /// 
    /// •	Percentage (Available only for Temporary transaction type)
    /// •	Amount
    /// </summary>
    public string DiscountType { get; set; } = null!;

    /// <summary>
    /// Effective start date and time.
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Effective end date and time (for &apos;Temporary&apos; types).
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// &apos;DRAFTED&apos;, &apos;EFFECTED&apos;
    /// </summary>
    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public short? Priority { get; set; }

    public string PriceChangeId { get; set; } = null!;

    /// <summary>
    /// Allow user to choose to allow/disallow additional the price change with membership tier discount
    /// </summary>
    public bool IsBlockMembershipTierDiscount { get; set; }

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

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<PriceChangeDetail> PriceChangeDetails { get; set; } = new List<PriceChangeDetail>();

    public virtual ICollection<PriceChangeStoreMap> PriceChangeStoreMaps { get; set; } = new List<PriceChangeStoreMap>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
