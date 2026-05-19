using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SupplierRebate
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public int SupplierId { get; set; }

    public int SupplierContractId { get; set; }

    public int RebateCodeId { get; set; }

    /// <summary>
    /// &apos;Y&apos; for Yearly, &apos;M&apos; for Monthly.
    /// </summary>
    public string PeriodType { get; set; } = null!;

    /// <summary>
    /// Define the rebate period (e.g., &apos;2025002&apos;, &apos;2023001&apos;).
    /// </summary>
    public string RebatePeriod { get; set; } = null!;

    /// <summary>
    /// Item hierarchy/Division (e.g., &apos;1&apos;, &apos;PHARMACY&apos;).
    /// </summary>
    public int DivisionId { get; set; }

    /// <summary>
    /// Net purchase amount eligible for the manual rebate input (for reference only).
    /// </summary>
    public decimal? NetPurchaseAmount { get; set; }

    /// <summary>
    /// Rebate amount calculated without tax (can be positive for invoice or negative for credit note).
    /// </summary>
    public decimal RebateAmountWithoutTax { get; set; }

    /// <summary>
    /// Reference Invoice Number (mandatory if rebate amount is minus, for Credit Note).
    /// </summary>
    public string? RefInvoiceNumber { get; set; }

    /// <summary>
    /// UPLOAD or &apos;Auto&apos; (Future).
    /// </summary>
    public string CreationMethod { get; set; } = null!;

    /// <summary>
    /// PENDING, UPDATED, DELETED
    /// </summary>
    public string Status { get; set; } = null!;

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

    public string? InvoiceNumber { get; set; }

    public int ImportLogId { get; set; }

    public int CustomerId { get; set; }

    public DateTime? ConfirmedAt { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual CustomerMaster Customer { get; set; } = null!;

    public virtual ItemDivision Division { get; set; } = null!;

    public virtual ImportLog ImportLog { get; set; } = null!;

    public virtual RebateCodeMaster RebateCode { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
