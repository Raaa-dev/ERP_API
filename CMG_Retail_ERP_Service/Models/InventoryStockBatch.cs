using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InventoryStockBatch
{
    public int Id { get; set; }

    public int ItemStoreId { get; set; }

    public string? BatchNumber { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public decimal? QuantityOnHand { get; set; }

    public decimal? UnitCost { get; set; }
}
