using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CouponStoreMap
{
    public int Id { get; set; }

    public int CouponId { get; set; }

    public int StoreId { get; set; }

    public virtual CouponHeader Coupon { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;
}
