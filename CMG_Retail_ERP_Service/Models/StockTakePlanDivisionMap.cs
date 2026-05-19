using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class StockTakePlanDivisionMap
{
    public int Id { get; set; }

    public int DivisionId { get; set; }

    public int StockTakePlanId { get; set; }

    public virtual ItemDivision Division { get; set; } = null!;

    public virtual StockTakePlanHeader StockTakePlan { get; set; } = null!;
}
