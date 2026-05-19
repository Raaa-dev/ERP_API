using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SupplierRebateTransaction
{
    public int Id { get; set; }

    /// <summary>
    /// Displays rebate document transaction (System-generated number, e.g., &apos;2025011600001&apos;).
    /// </summary>
    public string? DocumentNo { get; set; }

    public int CompanyId { get; set; }

    public int StoreGroupId { get; set; }

    public int StoreId { get; set; }

    public int? SupplierId { get; set; }

    public int SupplierContractId { get; set; }

    public int RebateCodeId { get; set; }

    /// <summary>
    /// &apos;Y&apos; for Yearly, &apos;M&apos; for Monthly.
    /// </summary>
    public string? PeriodType { get; set; }

    /// <summary>
    /// Define the rebate period (e.g., &apos;2025002&apos;, &apos;2023001&apos;).
    /// </summary>
    public string? RebatePeriod { get; set; }

    /// <summary>
    /// Item hierarchy/Division (e.g., &apos;1&apos;, &apos;PHARMACY&apos;).
    /// </summary>
    public string? ItemGroupCode { get; set; }

    /// <summary>
    /// Net purchase amount eligible for the manual rebate input (for reference only).
    /// </summary>
    public decimal? NetPurchaseRef { get; set; }

    /// <summary>
    /// Rebate amount calculated without tax (can be positive for invoice or negative for credit note).
    /// </summary>
    public decimal? RebateAmountWotax { get; set; }

    /// <summary>
    /// Reference Invoice Number (mandatory if rebate amount is minus, for Credit Note).
    /// </summary>
    public string? RefInvoiceNumber { get; set; }

    /// <summary>
    /// &apos;Upload&apos; or &apos;Auto&apos; (Future).
    /// </summary>
    public string? CreationMethod { get; set; }

    /// <summary>
    /// &apos;Pending&apos;, &apos;Cancelled&apos;, &apos;Completed&apos;.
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

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual RebateCodeMaster RebateCode { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual StoreGroup StoreGroup { get; set; } = null!;

    public virtual SupplierMaster? Supplier { get; set; }

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;
}
