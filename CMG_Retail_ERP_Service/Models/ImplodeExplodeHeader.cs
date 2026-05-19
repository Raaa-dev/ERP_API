using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ImplodeExplodeHeader
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int StoreId { get; set; }

    /// <summary>
    /// Auto populate
    /// </summary>
    public string DocumentNumber { get; set; } = null!;

    public int BomItemStoreId { get; set; }

    public decimal BomQty { get; set; }

    public int ReasonCodeId { get; set; }

    public string? Remark { get; set; }

    /// <summary>
    /// DRAFTED, IMPLODED, EXPLODED
    /// </summary>
    public string? Status { get; set; }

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

    public string? BatchNo { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public int BomItemId { get; set; }

    public virtual ItemMaster BomItem { get; set; } = null!;

    public virtual ItemStoreMap BomItemStore { get; set; } = null!;

    public virtual CompanyMaster Company { get; set; } = null!;

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<ImplodeExplodeDetail> ImplodeExplodeDetails { get; set; } = new List<ImplodeExplodeDetail>();

    public virtual ReasonCodeMaster ReasonCode { get; set; } = null!;

    public virtual StoreMaster Store { get; set; } = null!;

    public virtual UserMaster? UpdatedByUser { get; set; }
}
