using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class RebateCodeMaster
{
    public int Id { get; set; }

    /// <summary>
    /// Mandatory Rebate Code.
    /// </summary>
    public string RebateCode { get; set; } = null!;

    /// <summary>
    /// Rebate code description in English (e.g., &apos;Listing Fee&apos;).
    /// </summary>
    public string RebateDescription { get; set; } = null!;

    /// <summary>
    /// Option to indicate if the rebate should be reallocated to the store. Options include &quot;Yes&quot; or &quot;No.&quot;
    /// </summary>
    public bool IsReallocateToStore { get; set; }

    /// <summary>
    /// SAP rebate GL amount for interface (e.g., &apos;40002005&apos;).
    /// </summary>
    public string GlCode { get; set; } = null!;

    /// <summary>
    /// &apos;Active&apos; or &apos;Inactive&apos;.
    /// </summary>
    public bool IsActive { get; set; }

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

    public int TaxId { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<SupplierRebate> SupplierRebates { get; set; } = new List<SupplierRebate>();

    public virtual TaxMaster Tax { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
