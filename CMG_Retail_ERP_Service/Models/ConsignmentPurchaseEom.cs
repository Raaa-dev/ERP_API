using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ConsignmentPurchaseEom
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public int SupplierContractId { get; set; }

    /// <summary>
    /// Month and Year for the consolidation (e.g., &apos;202509&apos;).
    /// </summary>
    public string? EomPeriod { get; set; }

    /// <summary>
    /// Date the Merchandise team reviewed and confirmed the sales.
    /// </summary>
    public DateOnly? ReviewDate { get; set; }

    /// <summary>
    /// &apos;Pending Review&apos;, &apos;Confirmed&apos;, &apos;PO Created&apos;, &apos;Cancelled&apos;.
    /// </summary>
    public string? Status { get; set; }

    public decimal? TotalNetSales { get; set; }

    public decimal? TotalCommission { get; set; }

    public decimal? TotalAmountToBePay { get; set; }

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;
}
