using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class VoucherCouponStoreMap
{
    public int Id { get; set; }

    public int VoucherId { get; set; }

    public int StoreGroupId { get; set; }

    public int StoreId { get; set; }

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual StoreGroup StoreGroup { get; set; } = null!;

    public virtual VoucherCouponHeader Voucher { get; set; } = null!;
}
