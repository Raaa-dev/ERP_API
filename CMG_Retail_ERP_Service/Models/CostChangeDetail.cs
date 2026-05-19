using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CostChangeDetail
{
    public int Id { get; set; }

    public int CostChangeId { get; set; }

    /// <summary>
    /// Allow user to input new item unit cost
    /// </summary>
    public decimal NewCost { get; set; }

    /// <summary>
    /// System displaying current effective item unit cost
    /// </summary>
    public decimal CurrentCost { get; set; }

    public int ItemId { get; set; }

    public virtual CostChangeHeader CostChange { get; set; } = null!;

    public virtual ItemMaster Item { get; set; } = null!;
}
