using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class PromotionGroup
{
    public int Id { get; set; }

    public string PromotionGroupId { get; set; } = null!;

    public string PromotionGroupDescription { get; set; } = null!;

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

    public virtual UserMaster? CreatedByUser { get; set; }

    public virtual ICollection<ItemMaster> ItemMasters { get; set; } = new List<ItemMaster>();

    public virtual UserMaster? UpdatedByUser { get; set; }
}
