using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class TranferVarianceDetail
{
    public int Id { get; set; }

    public int TransferDetailId { get; set; }

    public int VarianceQty { get; set; }

    public int ToTransferStoreQty { get; set; }

    public int ToReciecverStoreQty { get; set; }

    public virtual TransferDetail TransferDetail { get; set; } = null!;
}
