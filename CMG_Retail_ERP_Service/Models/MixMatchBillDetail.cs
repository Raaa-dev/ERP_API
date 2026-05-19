using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MixMatchBillDetail
{
    public int Id { get; set; }

    public int MixMatchBillId { get; set; }

    public int ItemId { get; set; }

    /// <summary>
    /// Input offer unit price value or free quantity.
    /// </summary>
    public decimal OfferValue { get; set; }

    /// <summary>
    /// Maximum offer triggers for item (limit for the transaction).
    /// </summary>
    public decimal MaxOfferQty { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual MixMatchBillHeader MixMatchBill { get; set; } = null!;
}
