using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ConsignmentMarginMaster
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public int SupplierContractId { get; set; }

    public decimal MarginPercentage { get; set; }

    /// <summary>
    /// When the margin rate becomes effective.
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// When the margin rate expires.
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Optional: If the margin applies only to a specific subcategory/segment of items.
    /// </summary>
    public string? ItemHierarchyCode { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? CreatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public int? UpdatedByUserId { get; set; }

    /// <summary>
    /// Auto-populated from the JWT sub claim during API transaction.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;
}
