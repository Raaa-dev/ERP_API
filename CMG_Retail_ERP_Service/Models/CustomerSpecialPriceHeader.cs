using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CustomerSpecialPriceHeader
{
    public int Id { get; set; }

    /// <summary>
    /// e.g., &quot;Promotion Customer 100010 - Chipmong Group&quot;
    /// </summary>
    public string RuleDescription { get; set; } = null!;

    /// <summary>
    /// PERMANENT, PROMOTION
    /// </summary>
    public string PriceType { get; set; } = null!;

    public DateTime EffectiveStartDate { get; set; }

    public DateTime? EffectiveEndDate { get; set; }

    /// <summary>
    /// Choose the customer to set a Special Price
    /// </summary>
    public int CustomerId { get; set; }

    public bool IsActive { get; set; }

    public string RuleId { get; set; } = null!;

    /// <summary>
    /// Select from 1-10
    /// </summary>
    public short PriorityRule { get; set; }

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

    public virtual CustomerMaster Customer { get; set; } = null!;

    public virtual ICollection<CustomerSpecialPriceDetail> CustomerSpecialPriceDetails { get; set; } = new List<CustomerSpecialPriceDetail>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
