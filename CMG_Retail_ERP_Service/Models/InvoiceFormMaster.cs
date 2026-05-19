using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class InvoiceFormMaster
{
    public int Id { get; set; }

    public int StoreId { get; set; }

    public DateOnly EffectiveDate { get; set; }

    public string TaxableCustomerPrefix { get; set; } = null!;

    public string NonTaxableCustomerPrefix { get; set; } = null!;

    public string CreditNotePrefix { get; set; } = null!;

    public string DebitNotePrefix { get; set; } = null!;

    public int CompanyId { get; set; }

    public string FormId { get; set; } = null!;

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

    public bool IsActive { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
