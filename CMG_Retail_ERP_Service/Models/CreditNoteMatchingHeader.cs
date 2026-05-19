using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CreditNoteMatchingHeader
{
    public int Id { get; set; }

    /// <summary>
    /// Date Finance performed CN matching.
    /// </summary>
    public DateOnly DocumentDate { get; set; }

    /// <summary>
    /// &apos;DRAFTED&apos;, &apos;UPDATED&apos;.
    /// </summary>
    public string Status { get; set; } = null!;

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    public int GoodReturnId { get; set; }

    public string DocumentNumber { get; set; } = null!;

    public DateOnly? DocumentReceivedDate { get; set; }

    /// <summary>
    /// Input total amount exclude tax based on supplier document.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Input tax amount based on supplier document.
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// Auto generated amount_incl_tax = amount + tax_amount
    /// </summary>
    public decimal? AmountInclTax { get; set; }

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

    public DateTime? ApprovedDate { get; set; }

    public int? ApprovedByUserId { get; set; }

    public string? Remark { get; set; }

    public int GoodReturnCollectionId { get; set; }

    public virtual UserMaster? ApprovedByUser { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual GoodsReturnHeader GoodReturn { get; set; } = null!;

    public virtual GoodsReturnCollectionHeader GoodReturnCollection { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
