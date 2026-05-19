using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PromotionCondition
{
    public int Id { get; set; }

    public int PromoId { get; set; }

    public int ItemStoreId { get; set; }

    /// <summary>
    /// &apos;Quantity&apos; or &apos;Amount&apos;.
    /// </summary>
    public string ConditionType { get; set; } = null!;

    public decimal ConditionValue { get; set; }

    //public virtual ItemStoreMaster ItemStore { get; set; } = null!;

    public virtual PromotionHeader Promo { get; set; } = null!;
}
