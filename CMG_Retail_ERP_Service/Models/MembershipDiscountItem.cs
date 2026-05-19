using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class MembershipDiscountItem
{
    public int Id { get; set; }

    public int TierId { get; set; }

    public int? ItemDivisionId { get; set; }

    public int? ItemDepartmentId { get; set; }

    public int? ItemStoreId { get; set; }

    public decimal DiscountPercentage { get; set; }

    public bool? IsExcludeNonPromoItem { get; set; }

    public virtual MembershipTierMaster Tier { get; set; } = null!;
}
