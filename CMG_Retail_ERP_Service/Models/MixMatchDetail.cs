using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MixMatchDetail
{
    public int Id { get; set; }

    public int MixMatchId { get; set; }

    public int? ItemId { get; set; }

    public int? ItemGroupId { get; set; }

    /// <summary>
    /// NO_EFFECT, FIXED_PRICE
    /// </summary>
    public string EffectType { get; set; } = null!;

    public decimal FixedPrice { get; set; }

    /// <summary>
    /// NO_TOTAL_EFFECT, TOTAL_QUANTITY, TOTAL_AMOUNT
    /// </summary>
    public string TransactionCondition { get; set; } = null!;

    public decimal TotalQty { get; set; }

    public decimal TotalAmount { get; set; }

    public virtual ItemMaster? Item { get; set; }

    public virtual ItemGroupHeader? ItemGroup { get; set; }

    public virtual MixMatchHeader MixMatch { get; set; } = null!;
}
