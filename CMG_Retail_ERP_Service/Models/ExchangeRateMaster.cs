using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ExchangeRateMaster
{
    public int Id { get; set; }

    public int FromCurrencyId { get; set; }

    public int ToCurrencyId { get; set; }

    public decimal ExchangeRateValue { get; set; }

    public DateOnly EffectiveDate { get; set; }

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

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual CurrencyMaster FromCurrency { get; set; } = null!;

    public virtual CurrencyMaster ToCurrency { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
