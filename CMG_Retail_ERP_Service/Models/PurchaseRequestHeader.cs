using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PurchaseRequestHeader
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    /// <summary>
    /// Formula: PR+STORECODE+YY+000001
    /// </summary>
    public string PurchaseRequestNo { get; set; } = null!;

    public DateOnly? DeliveryDate { get; set; }

    /// <summary>
    /// PENDING, SUBMITTED, APPROVED, REJECTED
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

    public int? DeliveryLocationId { get; set; }

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual DeliveryLocationMaster? DeliveryLocation { get; set; }

    public virtual ICollection<PurchaseOrderHeader> PurchaseOrderHeaders { get; set; } = new List<PurchaseOrderHeader>();

    public virtual ICollection<PurchaseRequestDetail> PurchaseRequestDetails { get; set; } = new List<PurchaseRequestDetail>();

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
