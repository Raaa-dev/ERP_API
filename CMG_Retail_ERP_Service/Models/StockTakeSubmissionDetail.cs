using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class StockTakeSubmissionDetail
{
    public int Id { get; set; }

    public int? StockTakeSubmissionId { get; set; }

    public int ItemId { get; set; }

    public decimal Qty { get; set; }

    public int StockTakePlanId { get; set; }

    public int DivisionId { get; set; }

    public virtual ItemDivision Division { get; set; } = null!;

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual StockTakePlanHeader StockTakePlan { get; set; } = null!;

    public virtual StockTakeSubmissionHeader? StockTakeSubmission { get; set; }
}
