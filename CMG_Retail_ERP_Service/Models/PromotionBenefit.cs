using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PromotionBenefit
{
    public int Id { get; set; }

    public int PromoId { get; set; }

    public int ItemStoreId { get; set; }

    /// <summary>
    /// &apos;Offer Price&apos; or &apos;Offer Quantity&apos;.
    /// </summary>
    public string? OfferType { get; set; }

    /// <summary>
    /// Input offer unit price value or free quantity.
    /// </summary>
    public decimal? OfferValue { get; set; }

    /// <summary>
    /// Maximum offer triggers for item (limit for the transaction).
    /// </summary>
    public int? MaxOfferQty { get; set; }

    //public virtual ItemStoreMaster ItemStore { get; set; } = null!;

    public virtual PromotionHeader Promo { get; set; } = null!;
}
