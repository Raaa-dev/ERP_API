using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PurchaseRequestDetail
{
    public int Id { get; set; }

    public int PrId { get; set; }

    public int ItemStoreId { get; set; }

    public int OrderUomId { get; set; }

    public decimal OrderQty { get; set; }

    /// <summary>
    /// Formulation: Order UOM * Order quantity
    /// </summary>
    public decimal TotalOrder { get; set; }

    public decimal UomQtyPerCase { get; set; }

    public int ItemId { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual ItemStoreMap ItemStore { get; set; } = null!;

    public virtual UomMaster OrderUom { get; set; } = null!;

    public virtual PurchaseRequestHeader Pr { get; set; } = null!;
}
