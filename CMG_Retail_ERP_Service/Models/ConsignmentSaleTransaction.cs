using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ConsignmentSaleTransaction
{
    public int Id { get; set; }

    public int ReceiptDetailId { get; set; }

    public int ItemStoreId { get; set; }

    public DateTime SalesDate { get; set; }

    public decimal SoldQty { get; set; }

    public decimal NetSalesAmount { get; set; }

    public decimal MarginPercentage { get; set; }

    public decimal CommissionAmount { get; set; }

    public decimal AmountToBePay { get; set; }

    public decimal UnitPrice { get; set; }

    public virtual ItemStoreMap ItemStore { get; set; } = null!;

    public virtual SalesReceiptDetail ReceiptDetail { get; set; } = null!;
}
