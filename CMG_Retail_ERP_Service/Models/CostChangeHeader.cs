using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class CostChangeHeader
{
    public int Id { get; set; }

    public string CostChangeName { get; set; } = null!;

    public int CompanyId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    /// <summary>
    /// DRAFTED,EFFECTED
    /// </summary>
    public string Status { get; set; } = null!;

    /// <summary>
    /// PERMANENT, TEMPORARY
    /// •	Permanent: Effective date start from start date
    /// •	Temporary: Effective date start from start date and end on end date
    /// </summary>
    public string TransactionType { get; set; } = null!;

    public int SupplierId { get; set; }

    public int SupplierContractId { get; set; }

    /// <summary>
    /// System auto-generate priority of the price change, the priority will allow user to change later. System will prioritize the lower priority number to be effective over the larger priority number cost change
    /// </summary>
    public short? Priority { get; set; }

    public string CostChangeCode { get; set; } = null!;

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

    public string? Remarks { get; set; }

    public bool IsSync { get; set; }

    public bool IsActive { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual ICollection<CostChangeDetail> CostChangeDetails { get; set; } = new List<CostChangeDetail>();

    public virtual ICollection<CostChangeStoreMap> CostChangeStoreMaps { get; set; } = new List<CostChangeStoreMap>();

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<ItemSupplierMap> ItemSupplierMaps { get; set; } = new List<ItemSupplierMap>();

    public virtual SupplierMaster Supplier { get; set; } = null!;

    public virtual SupplierContractMaster SupplierContract { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
