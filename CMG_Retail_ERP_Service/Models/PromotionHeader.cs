using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PromotionHeader
{
    public int Id { get; set; }

    /// <summary>
    /// &apos;Mix &amp; Match&apos; or &apos;Total Bill Offer&apos;.
    /// </summary>
    public string PromoType { get; set; } = null!;

    public string PromoName { get; set; } = null!;

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    /// <summary>
    /// &apos;Drafted&apos; or &apos;Effected&apos;.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Conditional. Input threshold to trigger for &apos;Total Bill Offer&apos;.
    /// </summary>
    public decimal? TotalBillThreshold { get; set; }

    public bool? Mon { get; set; }

    public bool? Tue { get; set; }

    public bool? Wed { get; set; }

    public bool? Thu { get; set; }

    public bool? Fri { get; set; }

    public bool? Sat { get; set; }

    public bool? Sun { get; set; }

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

    public virtual ICollection<PromotionBenefit> PromotionBenefits { get; set; } = new List<PromotionBenefit>();

    public virtual ICollection<PromotionCondition> PromotionConditions { get; set; } = new List<PromotionCondition>();
}
