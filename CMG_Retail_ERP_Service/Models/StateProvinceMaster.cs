using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class StateProvinceMaster
{
    public int Id { get; set; }

    public string? StateCode { get; set; }

    public string? StateName { get; set; }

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

    public int CountryId { get; set; }

    public virtual ICollection<CompanyMaster> CompanyMasters { get; set; } = new List<CompanyMaster>();

    public virtual CountryMaster Country { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<CustomerMaster> CustomerMasters { get; set; } = new List<CustomerMaster>();

    public virtual ICollection<StoreMaster> StoreMasters { get; set; } = new List<StoreMaster>();

    public virtual ICollection<SupplierMaster> SupplierMasters { get; set; } = new List<SupplierMaster>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
