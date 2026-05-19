using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ItemComponentMap
{
    public int Id { get; set; }

    /// <summary>
    /// -- parent (the master item)
    /// </summary>
    public int ItemId { get; set; }

    /// <summary>
    /// -- child (general item)
    /// </summary>
    public int ComponentItemId { get; set; }

    public decimal RequiredQty { get; set; }

    /// <summary>
    /// POSTPACK, BUNDLE, BOM
    /// </summary>
    public string ComponentType { get; set; } = null!;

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

    public virtual ItemMaster ComponentItem { get; set; } = null!;

    public virtual ItemMaster Item { get; set; } = null!;
}
