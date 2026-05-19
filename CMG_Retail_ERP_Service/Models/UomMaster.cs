using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class UomMaster
{
    public int Id { get; set; }

    public string UomCode { get; set; } = null!;

    public string UomDescription { get; set; } = null!;

    public decimal QtyPerCase { get; set; }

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

    public bool IsUsed { get; set; }

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<ItemMaster> ItemMasters { get; set; } = new List<ItemMaster>();

    public virtual ICollection<PurchaseOrderDetail> PurchaseOrderDetails { get; set; } = new List<PurchaseOrderDetail>();

    public virtual ICollection<PurchaseRequestDetail> PurchaseRequestDetails { get; set; } = new List<PurchaseRequestDetail>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
