using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PriceChangeDetail
{
    public int Id { get; set; }

    public int PriceChangeId { get; set; }

    public int ItemId { get; set; }

    /// <summary>
    /// System displaying current effective permanent item unit store price
    /// </summary>
    public decimal CurrentPrice { get; set; }

    public decimal NewPrice { get; set; }

    /// <summary>
    /// System displaying current effective wholesale price
    /// </summary>
    public decimal CurrentWholesalePrice { get; set; }

    public decimal NewWholesalePrice { get; set; }

    /// <summary>
    /// System displaying current effective delivery mart price
    /// </summary>
    public decimal CurrentDeliveryMartPrice { get; set; }

    public decimal NewDeliveryMartPrice { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual PriceChangeHeader PriceChange { get; set; } = null!;
}
