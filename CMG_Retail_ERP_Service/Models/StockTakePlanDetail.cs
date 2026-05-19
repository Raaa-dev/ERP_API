using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class StockTakePlanDetail
{
    public int Id { get; set; }

    public int StockTakePlanId { get; set; }

    public int ItemId { get; set; }

    public int DivisionId { get; set; }

    /// <summary>
    /// To display unit cost of item. (Average cost).
    /// </summary>
    public decimal? UnitCost { get; set; }

    /// <summary>
    /// To display booked value qty from freezing stock take.
    /// </summary>
    public decimal? BookedValueQty { get; set; }

    /// <summary>
    /// To display actual count qty / adjustment qty of item.
    /// </summary>
    public decimal? ActualCountQty { get; set; }

    /// <summary>
    /// Auto generated
    /// </summary>
    public decimal? TotalVarianceQty { get; set; }

    public decimal? BookedValueCost { get; set; }

    public decimal? ActualCountCost { get; set; }

    public decimal? TotalVarianceCost { get; set; }

    /// <summary>
    /// Auto generated •	Loss: Actual Count &lt; Booked Value
    /// •	Gain: Actual Count &gt; Booked Value
    /// </summary>
    public string? ResultStatus { get; set; }

    public decimal? AdjustmentQty { get; set; }

    public virtual ItemDivision Division { get; set; } = null!;

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual StockTakePlanHeader StockTakePlan { get; set; } = null!;
}
