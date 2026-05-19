using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class VoucherStoreMap
{
    public int Id { get; set; }

    public int VoucherId { get; set; }

    public int StoreId { get; set; }

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual VoucherHeader Voucher { get; set; } = null!;
}
