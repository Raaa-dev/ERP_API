using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class StockTakeAdjustmentDetail
{
    public int Id { get; set; }

    public int? StockTakeAdjustmentId { get; set; }

    public decimal AdjustmentQty { get; set; }

    public int StockTakePlanId { get; set; }

    public int ItemId { get; set; }

    public int DivisionId { get; set; }

    public virtual ItemDivision Division { get; set; } = null!;

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual StockTakeAdjustmentHeader? StockTakeAdjustment { get; set; }

    public virtual StockTakePlanHeader StockTakePlan { get; set; } = null!;
}
