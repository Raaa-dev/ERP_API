using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemGroupHeader
{
    public int Id { get; set; }

    public string ItemGroupId { get; set; } = null!;

    public bool IsActive { get; set; }

    public string ItemGroupName { get; set; } = null!;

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

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<ItemGroupDetail> ItemGroupDetails { get; set; } = new List<ItemGroupDetail>();

    public virtual ICollection<MixMatchDetail> MixMatchDetails { get; set; } = new List<MixMatchDetail>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
